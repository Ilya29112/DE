using Microsoft.VisualStudio.TestTools.UnitTesting;
using WpfApp1;
using WpfApp1.Models;

namespace WpfApp1.Tests;

[TestClass]
public class FunctionalRuleTests
{
    [TestMethod]
    public void TC_P01_ValidCredentialsAndPasswordHash_AreAccepted()
    {
        const string password = "TestPass123";
        Assert.IsTrue(AppValidation.HasCredentials("manager", password));
        Assert.IsTrue(AppValidation.PasswordMatches(password, PasswordHasher.Hash(password)));
    }

    [TestMethod]
    public void TC_P02_AdminRole_HasAdminPermissions()
    {
        AppState.CurrentUser = new User { Fio = "Тестовый администратор", RoleEmployee = new RoleEmployee { RoleEmployeeName = AppState.AdminRole } };
        try { Assert.IsTrue(AppState.IsAdmin); Assert.IsTrue(AppState.CanSearch); }
        finally { AppState.CurrentUser = null; }
    }

    [TestMethod]
    public void TC_P03_ManagerRole_CanSearchButIsNotAdmin()
    {
        AppState.CurrentUser = new User { Fio = "Тестовый менеджер", RoleEmployee = new RoleEmployee { RoleEmployeeName = AppState.ManagerRole } };
        try { Assert.IsTrue(AppState.CanSearch); Assert.IsFalse(AppState.IsAdmin); }
        finally { AppState.CurrentUser = null; }
    }

    [TestMethod]
    public void TC_P04_ValidProductFields_AreAccepted()
    {
        Assert.IsTrue(AppValidation.HasRequiredProductFields("ART-001", "Тестовый товар"));
        Assert.IsTrue(AppValidation.IsValidPrice(1500));
        Assert.IsTrue(AppValidation.IsValidDiscount(15));
        Assert.IsTrue(AppValidation.IsValidQuantity(10));
    }

    [TestMethod]
    public void TC_P05_ValidNewUserFields_AreAccepted()
    {
        Assert.IsTrue(AppValidation.HasRequiredUserFields("Иванов Иван", "ivan"));
        Assert.IsTrue(AppValidation.IsPasswordProvidedForNewUser("StrongPass1"));
        Assert.IsFalse(AppValidation.IsDuplicateLogin(false));
    }

    [TestMethod]
    public void TC_N01_WrongPassword_IsRejected()
    {
        Assert.IsFalse(AppValidation.PasswordMatches("WrongPass", PasswordHasher.Hash("CorrectPass")));
    }

    [TestMethod]
    public void TC_N02_EmptyCredentials_AreRejected()
    {
        Assert.IsFalse(AppValidation.HasCredentials("", "password"));
        Assert.IsFalse(AppValidation.HasCredentials("login", " "));
    }

    [TestMethod]
    public void TC_N03_InvalidProductNumbers_AreRejected()
    {
        Assert.IsFalse(AppValidation.IsValidPrice(-1));
        Assert.IsFalse(AppValidation.IsValidDiscount(101));
        Assert.IsFalse(AppValidation.IsValidQuantity(-5));
    }

    [TestMethod]
    public void TC_N04_DuplicateLogin_IsDetected()
    {
        Assert.IsTrue(AppValidation.IsDuplicateLogin(true));
    }

    [TestMethod]
    public void TC_N05_RoleAssignedToUsers_CannotBeDeleted()
    {
        Assert.IsFalse(AppValidation.CanDeleteRole(1));
        Assert.IsTrue(AppValidation.CanDeleteRole(0));
    }
}
