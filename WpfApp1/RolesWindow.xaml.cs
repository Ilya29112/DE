using System.Windows;
using WpfApp1.Models;

namespace WpfApp1
{
    public partial class RolesWindow : Window
    {
        public RolesWindow()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void LoadRoles()
        {
            try
            {
                using var db = new sshopContext();
                rolesTable.ItemsSource = db.RoleEmployees.OrderBy(x => x.IdroleEmployee).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(DbHelper.Describe(ex));
            }
        }

        private void addButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddRoleWindow { Owner = this };
            window.ShowDialog();
            LoadRoles();
        }

        private void editButton_Click(object sender, RoutedEventArgs e)
        {
            if (rolesTable.SelectedItem is not RoleEmployee role)
            {
                MessageBox.Show("Выберите роль");
                return;
            }

            var window = new AddRoleWindow(role) { Owner = this };
            window.ShowDialog();
            LoadRoles();
        }

        private void deleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (rolesTable.SelectedItem is not RoleEmployee role)
            {
                MessageBox.Show("Выберите роль");
                return;
            }

            try
            {
                using var db = new sshopContext();

                int usersCount = db.Users.Count(x => x.RoleEmployeeId == role.IdroleEmployee);
                if (!AppValidation.CanDeleteRole(usersCount))
                {
                    MessageBox.Show($"Нельзя удалить роль: она назначена пользователям ({usersCount}).");
                    return;
                }

                var result = MessageBox.Show(
                    "Вы действительно хотите удалить запись?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes) return;

                var entity = db.RoleEmployees.FirstOrDefault(x => x.IdroleEmployee == role.IdroleEmployee);
                if (entity != null)
                {
                    db.RoleEmployees.Remove(entity);
                    db.SaveChanges();
                }

                LoadRoles();
                MessageBox.Show("Запись удалена!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить запись:\n" + DbHelper.Describe(ex));
            }
        }
    }
}
