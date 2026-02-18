using System.Windows;

namespace GitDemoApp
{
    public partial class NewWindow : Window
    {
        public NewWindow(string text)
        {
            InitializeComponent();
            DisplayText.Text = text;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}