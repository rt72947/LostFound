using System.Security.Cryptography;
using LostFound.DomainApi.Models;
using LostFound.DomainApi.Ports;

namespace LostFound.Domain.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public User Register(string fullName, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Emri është i detyrueshëm.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Email-i nuk është i vlefshëm.");
        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            throw new ArgumentException("Fjalëkalimi duhet të ketë të paktën 6 shkronja.");

        email = email.Trim().ToLower();

        // email-i duhet të jetë unik
        if (_unitOfWork.Users.Find(u => u.Email == email).Any())
            throw new InvalidOperationException("Ky email është i regjistruar tashmë.");

        var user = new User
        {
            FullName = fullName.Trim(),
            Email = email,
            PasswordHash = HashPassword(password)
        };

        _unitOfWork.Users.Add(user);
        _unitOfWork.SaveChanges();
        return user;
    }

    public User? Login(string email, string password)
    {
        email = (email ?? "").Trim().ToLower();

        var user = _unitOfWork.Users.Find(u => u.Email == email).FirstOrDefault();
        if (user == null) return null;

        return VerifyPassword(password, user.PasswordHash) ? user : null;
    }

    public User? GetById(int id) => _unitOfWork.Users.GetById(id);

    // ---- Fjalëkalimi ruhet i enkriptuar, jo si tekst i lexueshëm ----

    private static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, 100_000, HashAlgorithmName.SHA256, 32);

        // ruajmë "salt:hash" së bashku
        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
    }

    private static bool VerifyPassword(string password, string stored)
    {
        var parts = stored.Split(':');
        if (parts.Length != 2) return false;

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expected = Convert.FromBase64String(parts[1]);
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, 100_000, HashAlgorithmName.SHA256, 32);

        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}