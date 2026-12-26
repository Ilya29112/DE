using System.Windows;
using WpfApp1.Models;

namespace WpfApp1
{
    /// <summary>
    /// Окно добавления / редактирования пользователя.
    /// Если id == null — добавление, иначе — редактирование.
    /// </summary>
    public partial class AddUserWindow : Window
    {
        private int? id = null;

        // конструктор для редактирования
        public AddUserWindow(User user)
        {
            InitializeComponent();
            LoadRoles();

            fioTextBox.Text = user.Fio;
            loginTextBox.Text = user.Login;
            // пароль в БД хранится как хэш, поэтому поле оставляем пустым
            passwordHint.Visibility = Visibility.Visible;
            roleComboBox.SelectedValue = user.RoleEmployeeId;

            this.id = user.Iduser;
            Title = "Редактирование пользователя";
            saveButton.Content = "Сохранить";
        }

        // конструктор для добавления
        public AddUserWindow()
        {
            InitializeComponent();
            LoadRoles();

            Title = "Добавление пользователя";
            saveButton.Content = "Добавить";
        }

        private void LoadRoles()
        {
            try
            {
                using var db = new sshopContext();
                var roles = db.RoleEmployees.OrderBy(x => x.RoleEmployeeName).ToList();

                roleComboBox.ItemsSource = roles;
            }
            catch (Exception ex)
            {
                MessageBox.Show(DbHelper.Describe(ex));
            }
        }

        private void saveButton_Click(object sender, RoutedEventArgs e)
        {
            string fio = fioTextBox.Text.Trim();
            string login = loginTextBox.Text.Trim();
            string password = passwordBox.Password;

            if (!AppValidation.HasRequiredUserFields(fio, login))
            {
                MessageBox.Show("Заполните ФИО и логин");
                return;
            }

            if (id == null && !AppValidation.IsPasswordProvidedForNewUser(password))
            {
                MessageBox.Show("Введите пароль");
                return;
            }

            if (roleComboBox.SelectedValue is not int roleId)
            {
                MessageBox.Show("Выберите роль");
                return;
            }

            try
            {
                using var db = new sshopContext();

                // логин должен быть уникальным
                if (AppValidation.IsDuplicateLogin(db.Users.Any(x => x.Login == login && x.Iduser != (id ?? 0))))
                {
                    MessageBox.Show("Пользователь с таким логином уже существует");
                    return;
                }

                User? user;

                if (id == null)
                {
                    // добавление нового пользователя
                    user = new User { Iduser = DbHelper.NextId(db, "user") };
                    db.Users.Add(user);
                }
                else
                {
                    // ищем существующего пользователя
                    user = db.Users.FirstOrDefault(x => x.Iduser == id.Value);

                    if (user == null)
                    {
                        MessageBox.Show("Пользователь не найден!");
                        return;
                    }
                }

                // заполняем пользователя данными
                user.Fio = fio;
                user.Login = login;
                user.RoleEmployeeId = roleId;

                if (password.Length > 0)
                    user.Password = PasswordHasher.Hash(password); // в БД храним SHA-256

                db.SaveChanges();

                MessageBox.Show(
                    id == null
                    ? "Пользователь успешно добавлен!"
                    : "Пользователь успешно обновлён!");

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить:\n" + DbHelper.Describe(ex));
            }
        }
    }
}
