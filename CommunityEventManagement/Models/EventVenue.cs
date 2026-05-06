namespace CommunityEventManagement.Models;

public class EventVenue
{
    public int CommunityEventId { get; set; }

    public CommunityEvent? CommunityEvent { get; set; }

    public int VenueId { get; set; }

    public Venue? Venue { get; set; }
}
