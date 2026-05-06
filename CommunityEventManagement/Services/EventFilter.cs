using CommunityEventManagement.Models;

namespace CommunityEventManagement.Services;

public class EventFilter
{
    public DateTime? FromDate { get; set; }

    public int? VenueId { get; set; }

    public EventCategory? Category { get; set; }

    public string? SearchText { get; set; }
}
