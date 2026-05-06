using CommunityEventManagement.Data;
using CommunityEventManagement.Models;
using CommunityEventManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagement.Services;

public class EventService(IDbContextFactory<ApplicationDbContext> contextFactory)
    : BaseEntityService<CommunityEvent>(contextFactory), IEventService
{
    public async Task<CommunityEvent> SaveWithDetailsAsync(CommunityEvent entity, int venueId, int activityId)
    {
        Validate(entity);
        await using var context = await ContextFactory.CreateDbContextAsync();

        if (entity.Id == 0)
        {
            context.Events.Add(entity);
        }
        else
        {
            context.Events.Update(entity);
            context.EventVenues.RemoveRange(context.EventVenues.Where(item => item.CommunityEventId == entity.Id));
            context.EventActivities.RemoveRange(context.EventActivities.Where(item => item.CommunityEventId == entity.Id));
        }

        await context.SaveChangesAsync();

        if (venueId > 0)
        {
            context.EventVenues.Add(new EventVenue { CommunityEventId = entity.Id, VenueId = venueId });
        }

        if (activityId > 0)
        {
            context.EventActivities.Add(new EventActivity { CommunityEventId = entity.Id, ActivityItemId = activityId });
        }

        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<List<CommunityEvent>> GetUpcomingAsync(EventFilter filter)
    {
        await using var context = await ContextFactory.CreateDbContextAsync();
        var query = IncludeRelated(context.Events)
            .Where(communityEvent => communityEvent.StartsAt >= DateTime.Today);

        if (filter.FromDate.HasValue)
        {
            query = query.Where(communityEvent => communityEvent.StartsAt.Date >= filter.FromDate.Value.Date);
        }

        if (filter.VenueId.HasValue)
        {
            query = query.Where(communityEvent => communityEvent.EventVenues.Any(eventVenue => eventVenue.VenueId == filter.VenueId.Value));
        }

        if (filter.Category.HasValue)
        {
            query = query.Where(communityEvent => communityEvent.Category == filter.Category.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var searchText = filter.SearchText.Trim();
            query = query.Where(communityEvent =>
                communityEvent.Name.Contains(searchText) ||
                communityEvent.Description.Contains(searchText));
        }

        return await query
            .OrderBy(communityEvent => communityEvent.StartsAt)
            .ThenBy(communityEvent => communityEvent.Name)
            .ToListAsync();
    }

    protected override IQueryable<CommunityEvent> IncludeRelated(IQueryable<CommunityEvent> query)
    {
        return query
            .Include(communityEvent => communityEvent.Registrations)
            .ThenInclude(registration => registration.Participant)
            .Include(communityEvent => communityEvent.Ratings)
            .Include(communityEvent => communityEvent.EventVenues)
            .ThenInclude(eventVenue => eventVenue.Venue)
            .Include(communityEvent => communityEvent.EventActivities)
            .ThenInclude(eventActivity => eventActivity.ActivityItem);
    }

    protected override void Validate(CommunityEvent entity)
    {
        base.Validate(entity);

        if (entity.StartsAt < DateTime.Today)
        {
            throw new ArgumentException("Events cannot be scheduled in the past.");
        }

        if (entity.Capacity < 1)
        {
            throw new ArgumentException("Event capacity must be at least 1.");
        }
    }
}
