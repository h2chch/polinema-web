using System.Data;

namespace EbookApi;

public enum UserRole
{
    Student,
    Teacher,
    Admin,
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Student;
    public string PasswordHash { get; set; } = "";
    public string? ResetToken { get; set; }
    public DateTime? ResetTokenExpiry { get; set; }
}


public static class AdminDemoUser
{
    public const string Name = "Demo Student";
    public const string Email = "student@polinema.edu";
    public const string Password = "polinema123";
    public const UserRole role = UserRole.Admin;
}
