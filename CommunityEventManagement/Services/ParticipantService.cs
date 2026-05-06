using CommunityEventManagement.Data;
using CommunityEventManagement.Models;
using CommunityEventManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagement.Services;

public class ParticipantService(IDbContextFactory<ApplicationDbContext> contextFactory)
    : BaseEntityService<Participant>(contextFactory), IParticipantService
{
    public async Task<Participant?> GetByEmailAsync(string email)
    {
        await using var context = await ContextFactory.CreateDbContextAsync();
        return await context.Participants
            .FirstOrDefaultAsync(participant => participant.Email == email);
    }

    protected override IQueryable<Participant> IncludeRelated(IQueryable<Participant> query)
    {
        return query
            .Include(participant => participant.Registrations)
            .ThenInclude(registration => registration.CommunityEvent);
    }

    protected override void Validate(Participant entity)
    {
        base.Validate(entity);

        if (!entity.Email.Contains('@'))
        {
            throw new ArgumentException("A valid email address is required.");
        }
    }
}
