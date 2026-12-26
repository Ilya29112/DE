using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using WpfApp1.Models;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private List<User> _users = new();

        public MainWindow()
        {
            InitializeComponent();

            authTextBlock.Text = AppState.DisplayName;

            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                using var db = new sshopContext();
                _users = db.Users
                    .Include(x => x.RoleEmployee)
                    .AsNoTracking()
                    .OrderBy(x => x.Fio)
                    .ToList();

                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show(DbHelper.Describe(ex));
            }
        }

        private void ApplySearch()
        {
            string text = searchBox.Text.Trim();

            userTable.ItemsSource = string.IsNullOrWhiteSpace(text)
                ? _users
                : _users.Where(x => (x.Fio ?? "").Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        private void searchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (userTable == null) return;
            ApplySearch();
        }

        private void addButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddUserWindow { Owner = this };
            window.ShowDialog();
            LoadUsers();
        }

        private void editButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedUser = userTable.SelectedItem as User;

            if (selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }

            var window = new AddUserWindow(selectedUser) { Owner = this };
            window.ShowDialog();
            LoadUsers();
        }

        private void deleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedUser = userTable.SelectedItem as User;

            if (selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя!");
                return;
            }

            if (AppState.CurrentUser != null && selectedUser.Iduser == AppState.CurrentUser.Iduser)
            {
                MessageBox.Show("Нельзя удалить пользователя, под которым вы вошли.");
                return;
            }

            var result = MessageBox.Show(
                "Вы действительно хотите удалить запись?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                using var db = new sshopContext();
                var user = db.Users.FirstOrDefault(x => x.Iduser == selectedUser.Iduser);
                if (user != null)
                {
                    db.Users.Remove(user);
                    db.SaveChanges();
                }

                LoadUsers();
                MessageBox.Show("Запись удалена!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить запись:\n" + DbHelper.Describe(ex));
            }
        }
    }
}
