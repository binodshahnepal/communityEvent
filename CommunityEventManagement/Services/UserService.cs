using System.Security.Cryptography;
using System.Text;
using CommunityEventManagement.Data;
using CommunityEventManagement.Models;
using CommunityEventManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagement.Services;

public class UserService(IDbContextFactory<ApplicationDbContext> contextFactory) : IUserService
{
    public async Task<AppUser> SignUpCustomerAsync(string name, string email, string phoneNumber, string password)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Name, email, and password are required.");
        }

        await using var context = await contextFactory.CreateDbContextAsync();
        var existingUser = await context.AppUsers.AnyAsync(user => user.Email == email);
        if (existingUser)
        {
            throw new InvalidOperationException("An account already exists for this email address.");
        }

        var participant = new Participant
        {
            Name = name.Trim(),
            Email = email.Trim(),
            PhoneNumber = phoneNumber.Trim()
        };

        var user = new AppUser
        {
            Name = name.Trim(),
            Email = email.Trim(),
            PasswordHash = HashPassword(password),
            Role = UserRole.Customer,
            Participant = participant
        };

        context.AppUsers.Add(user);
        await context.SaveChangesAsync();
        return user;
    }

    public async Task<AppUser?> LoginAsync(string email, string password)
    {
        var hash = HashPassword(password);
        await using var context = await contextFactory.CreateDbContextAsync();
        return await context.AppUsers
            .Include(user => user.Participant)
            .FirstOrDefaultAsync(user => user.Email == email.Trim() && user.PasswordHash == hash);
    }

    private static string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return string.Concat(bytes.Select(item => item.ToString("x2")));
    }
}
