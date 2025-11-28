using System.Windows;
using System.Windows.Controls;

namespace SimpleLoginApp
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;
            if (username == "student" && password == "pass123")
            {
                MessageBox.Show($"Добро пожаловать, {username}!", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);
                UsernameTextBox.Text = "";
                PasswordBox.Password = "";
                LoginButton.IsEnabled = false;
            }
            else
            {
                MessageBox.Show("Неверные данные", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            LoginButton.IsEnabled = !string.IsNullOrEmpty(UsernameTextBox.Text) &&
                                   !string.IsNullOrEmpty(PasswordBox.Password);
        }
    }
}
