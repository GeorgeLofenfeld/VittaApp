using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NLog;
using AutoMapper;
using VittaApp.Services;
using VittaApp.Repository.DTO;
using VittaApp.Repository.Entities;
using VittaApp.Repository.IRepository;
using System.ComponentModel;

namespace VittaApp.Client
{
    /// <summary>
    /// Логика взаимодействия MainWindow
    /// </summary>
    public partial class MainWindow : Window
    {
        public BulkObservableCollection<ArrivalMoneyDTO> ArrivalMoneyTable { get; set; } = new BulkObservableCollection<ArrivalMoneyDTO>();
        public BulkObservableCollection<PaymentDTO> PaymentsTable { get; set; } = new BulkObservableCollection<PaymentDTO>();
        public BulkObservableCollection<OrderDTO> OrdersTable { get; set; } = new BulkObservableCollection<OrderDTO>();

        /// <summary>
        /// Шаблон регулярного выражения для валидации ввода при оплате
        /// </summary>
        private readonly string _regex = @"^[1-9][0-9]*(\.[0-9]{0,2})?$";

        private readonly ILogger _log;
        private readonly IMapper _mapper;
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IArrivalMoneyRepository _arrivalMoneyRepository;

        public MainWindow(ILogger log, IMapper mapper, IOrderRepository orderRepository, IPaymentRepository paymentsRepository, IArrivalMoneyRepository arrivalMoneyRepository)
        {
            InitializeComponent();

            _log = log;
            _mapper = mapper;
            _orderRepository = orderRepository;
            _paymentRepository = paymentsRepository;
            _arrivalMoneyRepository = arrivalMoneyRepository;

            DataContext = this;

            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Loaded -= MainWindow_Loaded;

            LoadingBar.Visibility = Visibility.Visible;

            ArrivalMoney.Visibility = Visibility.Collapsed;
            Payments.Visibility = Visibility.Collapsed;
            Orders.Visibility = Visibility.Collapsed;

            try
            {
                List<ArrivalMoney> arrivalMoneysFromDb = await _arrivalMoneyRepository.GetAllArrivalMoneysAsync();
                List<Payment> paymentsFromDb = await _paymentRepository.GetAllPaymentsAsync();
                List<Order> ordersFromDb = await _orderRepository.GetAllOrdersAsync();

                List<ArrivalMoneyDTO> arrivalMoneys = _mapper.Map<List<ArrivalMoneyDTO>>(arrivalMoneysFromDb);
                List<PaymentDTO> payments = _mapper.Map<List<PaymentDTO>>(paymentsFromDb);
                List<OrderDTO> orders = _mapper.Map<List<OrderDTO>>(ordersFromDb);

                ArrivalMoneyTable.Clear();
                PaymentsTable.Clear();
                OrdersTable.Clear();

                ArrivalMoneyTable.AddRange(arrivalMoneys);
                PaymentsTable.AddRange(payments);
                OrdersTable.AddRange(orders);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");

                _log.Error(ex);
            }
            finally
            {
                LoadingBar.Visibility = Visibility.Collapsed;

                ArrivalMoney.Visibility = Visibility.Visible;
                Payments.Visibility = Visibility.Visible;
                Orders.Visibility = Visibility.Visible;
            }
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

            if (!string.IsNullOrWhiteSpace(MoneyInput.Text))
            {
                SuccessMessage.Text = "Платеж внесен";

                successStoryboard.Begin();

                MoneyInput.Clear();

                return;
            }
            // todo
            ErrorMessage.Text = "Платеж не внесен: (поднять от ответа репозитория)";

            errorStoryboard.Begin();

            MoneyInput.Clear();
        }
        #endregion

        #region "DataGrid"
        /// <summary>
        /// Обработчик генерации колонок таблиц
        /// </summary>
        private void DataGrid_AutoGeneratingColumn(object sender,DataGridAutoGeneratingColumnEventArgs e)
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
    }
}
