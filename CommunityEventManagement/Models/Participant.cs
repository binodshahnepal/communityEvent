using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagement.Models;

public class Participant : BaseEntity
{
    [Required, EmailAddress, StringLength(160)]
    public string Email { get; set; } = string.Empty;

    [Required, Phone, StringLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

    public ICollection<EventRating> Ratings { get; set; } = new List<EventRating>();

    public override string GetDisplayName()
    {
        return $"{Name} <{Email}>";
    }
}
