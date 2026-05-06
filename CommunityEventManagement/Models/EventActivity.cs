namespace CommunityEventManagement.Models;

public class EventActivity
{
    public int CommunityEventId { get; set; }

    public CommunityEvent? CommunityEvent { get; set; }

    public int ActivityItemId { get; set; }

    public ActivityItem? ActivityItem { get; set; }
}
