using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagement.Models;

public class AppUser : BaseEntity
{
    [Required, EmailAddress, StringLength(160)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Customer;

    public int? ParticipantId { get; set; }

    public Participant? Participant { get; set; }
}
