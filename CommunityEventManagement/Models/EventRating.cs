using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagement.Models;

public class EventRating
{
    public int Id { get; set; }

    public int CommunityEventId { get; set; }

    public CommunityEvent? CommunityEvent { get; set; }

    public int ParticipantId { get; set; }

    public Participant? Participant { get; set; }

    [Range(1, 5)]
    public int Score { get; set; } = 5;

    [StringLength(400)]
    public string Comment { get; set; } = string.Empty;

    public DateTime RatedAt { get; set; } = DateTime.UtcNow;
}
