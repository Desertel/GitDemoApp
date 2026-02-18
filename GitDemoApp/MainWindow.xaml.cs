using System;
using System.Windows;

namespace GitDemoApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ShowButton_Click(object sender, RoutedEventArgs e)
        {
            string text = InputBox.Text;

            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Пожалуйста, введите текст!",
                              "Предупреждение",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                return;
            }

            // Считаем статистику
            int charCount = text.Length;
            int wordCount = text.Split(new[] { ' ', '\n', '\r' },
                                       StringSplitOptions.RemoveEmptyEntries).Length;
            int lineCount = text.Split('\n').Length;

            // Формируем сообщение
            string message = $"Введенный текст:\n\n{text}\n\n";
            message += $"Статистика:\n";
            message += $"📊 Символов: {charCount}\n";
            message += $"📝 Слов: {wordCount}\n";
            message += $"📏 Строк: {lineCount}";

            // Открываем новое окно
            NewWindow newWindow = new NewWindow(message);
            newWindow.Show();

            // Очищаем поле ввода
            InputBox.Clear();
        }
    }
}