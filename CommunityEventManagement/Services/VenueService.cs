using CommunityEventManagement.Data;
using CommunityEventManagement.Models;
using CommunityEventManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagement.Services;

public class VenueService(IDbContextFactory<ApplicationDbContext> contextFactory)
    : BaseEntityService<Venue>(contextFactory), IVenueService
{
    protected override IQueryable<Venue> IncludeRelated(IQueryable<Venue> query)
    {
        return query.Include(venue => venue.EventVenues);
    }

    protected override void Validate(Venue entity)
    {
        base.Validate(entity);

        if (entity.Capacity < 1)
        {
            throw new ArgumentException("Venue capacity must be at least 1.");
        }
    }
}
