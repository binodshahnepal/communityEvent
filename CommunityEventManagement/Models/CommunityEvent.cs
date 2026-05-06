using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagement.Models;

public class CommunityEvent : BaseEntity
{
    public CommunityEvent()
    {
    }

    public CommunityEvent(string name, DateTime startsAt, string description, EventCategory category)
    {
        Name = name;
        StartsAt = startsAt;
        Description = description;
        Category = category;
    }

    [Required]
    public DateTime StartsAt { get; set; } = DateTime.Today.AddDays(7).AddHours(10);

    [Required, StringLength(1000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    public EventCategory Category { get; set; } = EventCategory.Workshop;

    [Range(1, 5000)]
    public int Capacity { get; set; } = 50;

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

    public ICollection<EventRating> Ratings { get; set; } = new List<EventRating>();

    public ICollection<EventVenue> EventVenues { get; set; } = new List<EventVenue>();

    public ICollection<EventActivity> EventActivities { get; set; } = new List<EventActivity>();

    public bool IsUpcoming()
    {
        return StartsAt >= DateTime.Today;
    }

    public int ConfirmedRegistrationCount()
    {
        return Registrations.Count(registration => registration.Status == RegistrationStatus.Confirmed);
    }

    public bool HasCapacity()
    {
        return ConfirmedRegistrationCount() < Capacity;
    }

    public double AverageRating()
    {
        return Ratings.Count == 0 ? 0 : Ratings.Average(rating => rating.Score);
    }

    public override string GetDisplayName()
    {
        return $"{Name} ({StartsAt:dd MMM yyyy})";
    }
}
