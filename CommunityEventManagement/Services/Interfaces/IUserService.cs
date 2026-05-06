using CommunityEventManagement.Models;

namespace CommunityEventManagement.Services.Interfaces;

public interface IUserService
{
    Task<AppUser> SignUpCustomerAsync(string name, string email, string phoneNumber, string password);

    Task<AppUser?> LoginAsync(string email, string password);
}
