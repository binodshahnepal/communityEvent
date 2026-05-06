using CommunityEventManagement.Models;

namespace CommunityEventManagement.Services;

public class DemoSessionService
{
    public AppUser? CurrentUser { get; private set; }

    public bool IsLoggedIn => CurrentUser is not null;

    public bool IsAdmin => CurrentUser?.Role == UserRole.Admin;

    public bool IsCustomer => CurrentUser?.Role == UserRole.Customer;

    public void SignIn(AppUser user)
    {
        CurrentUser = user;
    }

    public void SignOut()
    {
        CurrentUser = null;
    }
}
