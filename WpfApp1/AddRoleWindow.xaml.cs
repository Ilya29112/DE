using System.Windows;
using WpfApp1.Models;

namespace WpfApp1
{
    public partial class AddRoleWindow : Window
    {
        private int? id = null;

        public AddRoleWindow(RoleEmployee role)
        {
            InitializeComponent();

            nameTextBox.Text = role.RoleEmployeeName;
            id = role.IdroleEmployee;
            Title = "Редактирование роли";
            saveButton.Content = "Сохранить";
        }

        public AddRoleWindow()
        {
            InitializeComponent();

            Title = "Добавление роли";
            saveButton.Content = "Добавить";
        }

        private void saveButton_Click(object sender, RoutedEventArgs e)
        {
            string name = nameTextBox.Text.Trim();

            if (name.Length == 0)
            {
                MessageBox.Show("Введите название роли");
                return;
            }

            try
            {
                using var db = new sshopContext();

                if (db.RoleEmployees.Any(x => x.RoleEmployeeName == name && x.IdroleEmployee != (id ?? 0)))
                {
                    MessageBox.Show("Такая роль уже существует");
                    return;
                }

                RoleEmployee? role;

                if (id == null)
                {
                    role = new RoleEmployee { IdroleEmployee = DbHelper.NextId(db, "role") };
                    db.RoleEmployees.Add(role);
                }
                else
                {
                    role = db.RoleEmployees.FirstOrDefault(x => x.IdroleEmployee == id.Value);

                    if (role == null)
                    {
                        MessageBox.Show("Роль не найдена!");
                        return;
                    }
                }

                role.RoleEmployeeName = name;
                db.SaveChanges();

                MessageBox.Show(id == null ? "Роль успешно добавлена!" : "Роль успешно обновлена!");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить:\n" + DbHelper.Describe(ex));
            }
        }
    }
}
