using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using VittaApp.Repository.IRepository;

namespace VittaApp.Client
{
    /// <summary>
    /// Логика взаимодействия MainWindow
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Шаблон регулярного выражения для валидации ввода при оплате
        /// </summary>
        private readonly string _regex = @"^[1-9][0-9]*(\.[0-9]{0,2})?$";

        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IArrivalMoneyRepository _arrivalMoneyRepository;

        public MainWindow(IOrderRepository orderRepository, IPaymentRepository paymentsRepository, IArrivalMoneyRepository arrivalMoneyRepository)
        {
            _orderRepository = orderRepository;
            _paymentRepository = paymentsRepository;
            _arrivalMoneyRepository = arrivalMoneyRepository;

            InitializeComponent();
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
    }
}
