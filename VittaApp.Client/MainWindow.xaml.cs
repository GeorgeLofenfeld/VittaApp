using System.Windows;

namespace VittaApp.Client
{
    /// <summary>
    /// Логика вз2аимодействия MainWindow, точка входа
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MyCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            // Код, который сработает при включении галочки
            MessageBox.Show("Опция включена!");
        }

        private void MyCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            // Код, который сработает при выключении галочки
            MessageBox.Show("Опция выключена!");
        }
    }
}
