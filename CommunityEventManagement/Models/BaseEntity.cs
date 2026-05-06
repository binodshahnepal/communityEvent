using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagement.Models;

public abstract class BaseEntity
{
    public int Id { get; set; }

    [Required, StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual string GetDisplayName()
    {
        return Name;
    }
}
