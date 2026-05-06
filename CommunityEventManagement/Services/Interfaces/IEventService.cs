using CommunityEventManagement.Models;

namespace CommunityEventManagement.Services.Interfaces;

public interface IEventService : IEntityService<CommunityEvent>
{
    Task<List<CommunityEvent>> GetUpcomingAsync(EventFilter filter);

    Task<CommunityEvent> SaveWithDetailsAsync(CommunityEvent entity, int venueId, int activityId);
}
