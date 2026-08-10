using NLog;
using System.Windows;

namespace VittaApp.Client
{
    /// <summary>
    /// Логика взаимодействия MainWindow
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ILogger _log;

        public MainWindow(ILogger log)
        {
            InitializeComponent();

            _log = log;
        }

        private void MyCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Опция включена!");
        }

        private void MyCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Опция выключена!");
        }
    }
}
