using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagement.Models;

public class ActivityItem : BaseEntity
{
    [Required, StringLength(600, MinimumLength = 5)]
    public string Description { get; set; } = string.Empty;

    public EventCategory Category { get; set; } = EventCategory.Workshop;

    public ICollection<EventActivity> EventActivities { get; set; } = new List<EventActivity>();
}
