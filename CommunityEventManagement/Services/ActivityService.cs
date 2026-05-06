using CommunityEventManagement.Data;
using CommunityEventManagement.Models;
using CommunityEventManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagement.Services;

public class ActivityService(IDbContextFactory<ApplicationDbContext> contextFactory)
    : BaseEntityService<ActivityItem>(contextFactory), IActivityService
{
    protected override IQueryable<ActivityItem> IncludeRelated(IQueryable<ActivityItem> query)
    {
        return query.Include(activity => activity.EventActivities);
    }
}
