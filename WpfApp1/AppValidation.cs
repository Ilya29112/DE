namespace WpfApp1;

public static class AppValidation
{
    public static bool HasCredentials(string? login, string? password) =>
        !string.IsNullOrWhiteSpace(login) && !string.IsNullOrWhiteSpace(password);

    public static bool PasswordMatches(string password, string storedHash) =>
        PasswordHasher.Hash(password) == storedHash;

    public static bool HasRequiredProductFields(string? article, string? name) =>
        !string.IsNullOrWhiteSpace(article) && !string.IsNullOrWhiteSpace(name);

    public static bool IsValidPrice(int price) => price >= 0;
    public static bool IsValidDiscount(int discount) => discount >= 0 && discount <= 100;
    public static bool IsValidQuantity(int quantity) => quantity >= 0;

    public static bool HasRequiredUserFields(string? fio, string? login) =>
        !string.IsNullOrWhiteSpace(fio) && !string.IsNullOrWhiteSpace(login);

    public static bool IsPasswordProvidedForNewUser(string? password) =>
        !string.IsNullOrEmpty(password);

    public static bool IsDuplicateLogin(bool loginAlreadyExists) => loginAlreadyExists;
    public static bool CanDeleteRole(int assignedUsersCount) => assignedUsersCount == 0;
}
