using System.Windows;
using Microsoft.EntityFrameworkCore;
using WpfApp1.Models;

namespace WpfApp1
{
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();
            loginTextBox.Focus();
        }

        private void authButton_Click(object sender, RoutedEventArgs e)
        {
            string login = loginTextBox.Text.Trim();
            string password = passwordBox.Password.Trim();

            if (!AppValidation.HasCredentials(login, password))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            try
            {
                string hash = PasswordHasher.Hash(password);

                using var db = new sshopContext();
                var user = db.Users
                    .Include(x => x.RoleEmployee)
                    .FirstOrDefault(x => x.Login == login);

                if (user == null)
                {
                    MessageBox.Show("Неверный логин");
                    return;
                }

                if (!AppValidation.PasswordMatches(password, user.Password))
                {
                    MessageBox.Show("Неверный пароль");
                    return;
                }

                AppState.CurrentUser = user;
                OpenProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных:\n" + DbHelper.Describe(ex));
            }
        }

        private void OpenProducts()
        {
            var window = new ProductsWindow();
            window.Show();
            Close();
        }
    }
}
