using System.Security.Cryptography;
using System.Text;
using WpfApp1.Models;

namespace WpfApp1
{
    public static class AppState
    {
        public const string AdminRole = "Администратор";
        public const string ManagerRole = "Менеджер";

        public static User? CurrentUser { get; set; }

        public static string RoleName => CurrentUser?.RoleEmployee?.RoleEmployeeName ?? "Не авторизован";

        public static bool IsAdmin => RoleName == AdminRole;

        public static bool CanSearch => RoleName == AdminRole || RoleName == ManagerRole;

        public static string DisplayName =>
            CurrentUser == null ? "Не авторизован" : $"{CurrentUser.Fio} ({RoleName})";
    }

    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }
    }

    public static class DbHelper
    {
        public static int NextId(sshopContext db, string table)
        {
            return table switch
            {
                "user" => (db.Users.Max(x => (int?)x.Iduser) ?? 0) + 1,
                "role" => (db.RoleEmployees.Max(x => (int?)x.IdroleEmployee) ?? 0) + 1,
                "tovar" => (db.Tovars.Max(x => (int?)x.Idtovar) ?? 0) + 1,
                _ => throw new ArgumentException("Неизвестная таблица", nameof(table))
            };
        }

        public static string Describe(Exception ex)
        {
            var inner = ex;
            while (inner.InnerException != null) inner = inner.InnerException;
            return inner.Message;
        }
    }
}
