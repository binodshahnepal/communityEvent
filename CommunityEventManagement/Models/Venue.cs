using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagement.Models;

public class Venue : BaseEntity
{
    [Required, StringLength(240)]
    public string Address { get; set; } = string.Empty;

    [Range(1, 5000)]
    public int Capacity { get; set; } = 100;

    public ICollection<EventVenue> EventVenues { get; set; } = new List<EventVenue>();

    public override string GetDisplayName()
    {
        return $"{Name} ({Capacity} capacity)";
    }
}
