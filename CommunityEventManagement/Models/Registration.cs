using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagement.Models;

public class Registration
{
    public int Id { get; set; }

    [Required]
    public int CommunityEventId { get; set; }

    public CommunityEvent? CommunityEvent { get; set; }

    [Required]
    public int ParticipantId { get; set; }

    public Participant? Participant { get; set; }

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public RegistrationStatus Status { get; set; } = RegistrationStatus.Confirmed;
}
