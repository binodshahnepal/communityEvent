namespace CommunityEventManagement.Models;

public enum EventCategory
{
    Workshop,
    Talk,
    Game,
    Cleanup,
    Fundraiser,
    Social
}

public enum RegistrationStatus
{
    Pending,
    Confirmed,
    Cancelled
}

public enum UserRole
{
    Customer,
    Admin
}
