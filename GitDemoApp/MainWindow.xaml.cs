using System.Windows;

namespace GitDemoApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            OutputText.Text = "Привет! Я готов к работе!";
        }

        private void ShowButton_Click(object sender, RoutedEventArgs e)
        {
            string text = InputBox.Text;

            if (string.IsNullOrWhiteSpace(text))
            {
                OutputText.Text = "Пожалуйста, введите какой-нибудь текст!";
            }
            else
            {
                OutputText.Text = $"Вы написали: {text}\n\nДлина текста: {text.Length} символов";
            }
        }
    }
}