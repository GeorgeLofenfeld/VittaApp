using AutoMapper;
using NLog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using VittaApp.Repository.DTO;
using VittaApp.Repository.Entities;
using VittaApp.Repository.IRepository;
using VittaApp.Repository.Services;
using VittaApp.Services;

namespace VittaApp.Client
{
    /// <summary>
    /// Логика взаимодействия MainWindow
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Типы для отображения данных в таблицах интерфейса
        /// </summary>
        public BulkObservableCollection<ArrivalMoneyDTO> ArrivalMoneyTable { get; set; } = new BulkObservableCollection<ArrivalMoneyDTO>();
        public BulkObservableCollection<PaymentDTO> PaymentsTable { get; set; } = new BulkObservableCollection<PaymentDTO>();
        public BulkObservableCollection<OrderDTO> OrdersTable { get; set; } = new BulkObservableCollection<OrderDTO>();

        /// <summary>
        /// Шаблон регулярного выражения для валидации ввода при оплате
        /// </summary>
        private readonly string _regex = @"^[1-9][0-9]*(\.[0-9]{0,2})?$";

        /// <summary>
        /// Сохранение номера выбранной строки прихода на уровне окна
        /// </summary>
        private string _selectedArrivalMoneyNumber = null;

        /// <summary>
        /// Сохранение номера выбранной строки заказа на уровне окна
        /// </summary>
        private string _selectedOrderNumber = null;

        /// <summary>
        /// Зависимости
        /// </summary>
        private readonly ILogger _log;
        private readonly IMapper _mapper;
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IArrivalMoneyRepository _arrivalMoneyRepository;
        private readonly ITableDependencyService _tableDependencyService;

        public MainWindow(ILogger log, IMapper mapper, IOrderRepository orderRepository, IPaymentRepository paymentsRepository, IArrivalMoneyRepository arrivalMoneyRepository, ITableDependencyService tableDependencyService)
        {
            InitializeComponent();

            _log = log;
            _mapper = mapper;
            _orderRepository = orderRepository;
            _paymentRepository = paymentsRepository;
            _arrivalMoneyRepository = arrivalMoneyRepository;
            _tableDependencyService = tableDependencyService;

            // Подписываемся на событие
            _tableDependencyService.OnDataChanged += OnDatabaseDataChanged;

            DataContext = this;

            Loaded += MainWindow_Loaded;
        }

        protected override void OnClosed(EventArgs e)
        {
            _tableDependencyService.OnDataChanged -= OnDatabaseDataChanged;
            base.OnClosed(e);
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Loaded -= MainWindow_Loaded;

            ArrivalMoney.Visibility = Visibility.Collapsed;
            Payments.Visibility = Visibility.Collapsed;
            Orders.Visibility = Visibility.Collapsed;

            await LoadDataFromDatabaseAsync();

            ArrivalMoney.Visibility = Visibility.Visible;
            Payments.Visibility = Visibility.Visible;
            Orders.Visibility = Visibility.Visible;
        }

        #region "MoneyTextBox"

        /// <summary>
        /// Обработка события PriviewTextInput у MoneyText
        /// </summary>
        private void MoneyTextBoxPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;

            // Формируем строку, которая получится, если пользователь введет символ
            // Учитываем текущее выделение (если пользователь что-то выделил и заменяет новой цифрой)
            string currentText = textBox.Text;
            int selectionStart = textBox.SelectionStart;
            int selectionLength = textBox.SelectionLength;

            string proposedText = currentText.Remove(selectionStart, selectionLength)
                                             .Insert(selectionStart, e.Text);

            string regexPattern = _regex;

            // Если итоговый текст не соответствует шаблону, блокируем ввод
            e.Handled = !Regex.IsMatch(proposedText, regexPattern);
        }

        /// <summary>
        /// Обработка события PriviewKeyDown у MoneyText
        /// </summary>
        private void MoneyTextBoxPreviewKeyDown(object sender, KeyEventArgs e)
        {
            // Запрещаем пробелы
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Обработка события BoxPasting у MoneyText
        /// </summary>
        private void MoneyTextBoxPasting(object sender, DataObjectPastingEventArgs e)
        {
            var textBox = sender as TextBox;

            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string pastedText = (string)e.DataObject.GetData(typeof(string));

                // Формируем текст, который получится после вставки из буфера обмена
                string currentText = textBox.Text;
                int selectionStart = textBox.SelectionStart;
                int selectionLength = textBox.SelectionLength;

                string proposedText = currentText.Remove(selectionStart, selectionLength)
                                                 .Insert(selectionStart, pastedText);

                if (!Regex.IsMatch(proposedText, _regex))
                {
                    // Отменяем вставку
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        /// <summary>
        /// Обработка события LostFocus у MoneyText
        /// </summary>
        private void MoneyTextBoxLostFocus(object sender, RoutedEventArgs e)
        {
            var textBox = sender as TextBox;

            // Если поле пустое, ничего делать не нужно
            if (string.IsNullOrWhiteSpace(textBox.Text))
                return;

            // Парсим текст в число
            if (double.TryParse(textBox.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double amount))
            {
                // Форматируем число: "F2" принудительно оставляет ровно 2 знака после точки (добавляет нули в случае их отсутствия)
                // InvariantCulture гарантирует, что разделителем останется именно точка
                textBox.Text = amount.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
            }
        }
        #endregion

        #region "PayButton"
        /// <summary>
        /// Обработка события Click у PayButton
        /// </summary>
        private async void PayButtonClick(object sender, RoutedEventArgs e)
        {
            var successStoryboard = (System.Windows.Media.Animation.Storyboard)SuccessMessage.Resources["FadeInOutAnimation"];
            var errorStoryboard = (System.Windows.Media.Animation.Storyboard)ErrorMessage.Resources["FadeInOutAnimationError"];

            successStoryboard.Stop();
            errorStoryboard.Stop();

            // Проверяем сумму
            if (string.IsNullOrWhiteSpace(MoneyInput.Text))
            {
                ErrorMessage.Text = "Платеж не внесен: сумма не указана";

                errorStoryboard.Begin();

                MoneyInput.Clear();

                return;
            }

            // Проверяем выделенную строку в таблице Приход
            if (string.IsNullOrEmpty(_selectedArrivalMoneyNumber))
            {
                ErrorMessage.Text = "Платеж не внесен: выберите строку в таблице 'Приход'";

                errorStoryboard.Begin();

                return;
            }

            // Проверяем выделенную строку в таблице Заказы
            if (string.IsNullOrEmpty(_selectedOrderNumber))
            {
                ErrorMessage.Text = "Платеж не внесен: выберите строку в таблице 'Заказы'";

                errorStoryboard.Begin();

                return;
            }

            string arrivalNumber = _selectedArrivalMoneyNumber;
            string orderNumber = _selectedOrderNumber;
            string enteredMoney = MoneyInput.Text;

            // Отправляем данные 
            PaymentDTO paymentDTO = new PaymentDTO
            {
                Order = orderNumber,
                ArrivalMoney = arrivalNumber,
                PaymentSum = MoneyInput.Text
            };

            try
            {
                Payment payment = _mapper.Map<Payment>(paymentDTO);

                await _paymentRepository.InsertAsync(payment);

                await _paymentRepository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                while (ex.InnerException != null)
                {
                    ex = ex.InnerException;
                }

                _log.Error(ex);

                ErrorMessage.Text = $"Платеж не внесен: сумма платежа превышает остаток по приходу или стоимости заказа";

                errorStoryboard.Begin();

                return;
            }

            SuccessMessage.Text = "Платеж внесен";

            successStoryboard.Begin();

            // Очищаем форму и сбрасываем состояние для следующего ввода
            MoneyInput.Clear();

            _selectedArrivalMoneyNumber = null;
            _selectedOrderNumber = null;

            // Принудительно визуально снимаем выделение
            ArrivalMoney.SelectedItem = null;
            Orders.SelectedItem = null;

            // Обновляем таблицы из базы данных
            await LoadDataFromDatabaseAsync();

            return;
        }
        #endregion

        #region "DataGrid"

        /// <summary>
        /// Обработчик генерации колонок таблиц
        /// </summary>
        private void DataGridAutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            // Ищем атрибут DisplayName у свойства модели
            PropertyDescriptor descriptor = e.PropertyDescriptor as System.ComponentModel.PropertyDescriptor;

            if (descriptor != null)
            {
                DisplayNameAttribute displayName = descriptor.Attributes[typeof(System.ComponentModel.DisplayNameAttribute)] as System.ComponentModel.DisplayNameAttribute;

                if (displayName != null && !string.IsNullOrEmpty(displayName.DisplayName))
                {
                    // Устанавливаем имя заголовка из атрибута
                    e.Column.Header = displayName.DisplayName;
                }
            }

            // Проверяем, что создается текстовая колонка
            if (e.Column is DataGridTextColumn textColumn)
            {
                // Создаем стиль для текстового блока внутри ячейки
                Style style = new Style(typeof(TextBlock));

                // Включаем автоперенос текста на новые строки
                style.Setters.Add(new Setter(TextBlock.TextWrappingProperty, TextWrapping.Wrap));

                // Добавляем внутренние отступы
                style.Setters.Add(new Setter(MarginProperty, new Thickness(6, 4, 6, 4)));

                // Центрируем текст по вертикали
                style.Setters.Add(new Setter(VerticalAlignmentProperty, VerticalAlignment.Center));

                // Применяем стиль к текущей генерируемой колонке
                textColumn.ElementStyle = style;
            }
        }
        #endregion

        /// <summary>
        /// Обработка выбора строки таблицы ArrivalMoney
        /// </summary>
        private void ArrivalMoneySelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Если строка действительно выбрана 
            if (ArrivalMoney.SelectedItem != null)
            {
                var property = ArrivalMoney.SelectedItem.GetType().GetProperty("Number");

                if (property != null)
                {
                    _selectedArrivalMoneyNumber = property.GetValue(ArrivalMoney.SelectedItem)?.ToString();
                }

            }
            // Защита от ложного сброса при потере фокуса текстовым полем
            else if (!(e.AddedItems.Count == 0 && !string.IsNullOrEmpty(_selectedArrivalMoneyNumber)))
            {
                _selectedArrivalMoneyNumber = null;
            }
        }

        private void OrdersSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Orders.SelectedItem != null)
            {

                var property = Orders.SelectedItem.GetType().GetProperty("Number");

                if (property != null)
                {
                    _selectedOrderNumber = property.GetValue(Orders.SelectedItem)?.ToString();
                }

            }
            else if (!(e.AddedItems.Count == 0 && !string.IsNullOrEmpty(_selectedOrderNumber)))
            {
                _selectedOrderNumber = null;
            }
        }

        /// <summary>
        /// Выгрузка данных из БД
        /// </summary>
        private async Task LoadDataFromDatabaseAsync()
        {
            LoadingBar.Visibility = Visibility.Visible;

            try
            {
                var arrivalMoneysFromDb = await _arrivalMoneyRepository.GetAllArrivalMoneysAsync();
                var paymentsFromDb = await _paymentRepository.GetAllPaymentsAsync();
                var ordersFromDb = await _orderRepository.GetAllOrdersAsync();

                var arrivalMoneys = _mapper.Map<List<ArrivalMoneyDTO>>(arrivalMoneysFromDb);
                var payments = _mapper.Map<List<PaymentDTO>>(paymentsFromDb);
                var orders = _mapper.Map<List<OrderDTO>>(ordersFromDb);

                ArrivalMoneyTable.Clear();
                PaymentsTable.Clear();
                OrdersTable.Clear();

                ArrivalMoneyTable.AddRange(arrivalMoneys);
                PaymentsTable.AddRange(payments);
                OrdersTable.AddRange(orders);
            }
            catch (Exception ex)
            {
                while (ex.InnerException != null)
                {
                    ex = ex.InnerException;
                }

                _log.Error(ex);

                MessageBox.Show($"Ошибка при чтении базы данных, рекомендуется проверить файлы протоколирования");
            }
            finally
            {
                LoadingBar.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Подписка на событие изменения данных в БД
        /// </summary>
        private void OnDatabaseDataChanged()
        {
            // Перенаправляем выполнение в UI поток WPF
            _ = Dispatcher.Invoke(async () =>
            {
                await LoadDataFromDatabaseAsync();
            });
        }
    }
}
