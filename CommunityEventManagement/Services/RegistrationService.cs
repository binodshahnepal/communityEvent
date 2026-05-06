using CommunityEventManagement.Data;
using CommunityEventManagement.Models;
using CommunityEventManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagement.Services;

public class RegistrationService(IDbContextFactory<ApplicationDbContext> contextFactory) : IRegistrationService
{
    public async Task<List<Registration>> GetRegistrationsForParticipantAsync(int participantId)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        return await context.Registrations
            .Include(registration => registration.CommunityEvent)
            .ThenInclude(communityEvent => communityEvent!.EventVenues)
            .ThenInclude(eventVenue => eventVenue.Venue)
            .Where(registration => registration.ParticipantId == participantId)
            .OrderBy(registration => registration.CommunityEvent!.StartsAt)
            .ToListAsync();
    }

    public async Task<Registration> RegisterAsync(int eventId, Participant participant)
    {
        if (string.IsNullOrWhiteSpace(participant.Name) || string.IsNullOrWhiteSpace(participant.Email))
        {
            throw new ArgumentException("Participant name and email are required.");
        }

        await using var context = await contextFactory.CreateDbContextAsync();
        var communityEvent = await context.Events
            .Include(item => item.Registrations)
            .FirstOrDefaultAsync(item => item.Id == eventId);

        if (communityEvent is null)
        {
            throw new InvalidOperationException("The selected event could not be found.");
        }

        if (!communityEvent.HasCapacity())
        {
            throw new InvalidOperationException("This event is already full.");
        }

        var existingParticipant = await context.Participants
            .FirstOrDefaultAsync(item => item.Email == participant.Email);

        if (existingParticipant is null)
        {
            existingParticipant = participant;
            context.Participants.Add(existingParticipant);
            await context.SaveChangesAsync();
        }

        var existingRegistration = await context.Registrations
            .FirstOrDefaultAsync(item => item.CommunityEventId == eventId && item.ParticipantId == existingParticipant.Id);

        if (existingRegistration is not null)
        {
            existingRegistration.Status = RegistrationStatus.Confirmed;
            await context.SaveChangesAsync();
            return existingRegistration;
        }

        var registration = new Registration
        {
            CommunityEventId = eventId,
            ParticipantId = existingParticipant.Id,
            RegisteredAt = DateTime.UtcNow,
            Status = RegistrationStatus.Confirmed
        };

        try
        {
            context.Registrations.Add(registration);
            await context.SaveChangesAsync();
            return registration;
        }
        catch (DbUpdateException exception)
        {
            throw new CommunityEventDataException("The registration could not be saved.", exception);
        }
    }

    public async Task CancelAsync(int registrationId)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var registration = await context.Registrations.FindAsync(registrationId);
        if (registration is null)
        {
            return;
        }

        registration.Status = RegistrationStatus.Cancelled;
        await context.SaveChangesAsync();
    }

    public async Task<EventRating> RateEventAsync(int eventId, int participantId, int score, string comment)
    {
        if (score is < 1 or > 5)
        {
            throw new ArgumentException("Rating must be between 1 and 5.");
        }

        await using var context = await contextFactory.CreateDbContextAsync();
        var hasRegistration = await context.Registrations.AnyAsync(registration =>
            registration.CommunityEventId == eventId &&
            registration.ParticipantId == participantId &&
            registration.Status == RegistrationStatus.Confirmed);

        if (!hasRegistration)
        {
            throw new InvalidOperationException("Only registered customers can rate an event.");
        }

        var rating = await context.EventRatings.FirstOrDefaultAsync(item =>
            item.CommunityEventId == eventId && item.ParticipantId == participantId);

        if (rating is null)
        {
            rating = new EventRating
            {
                CommunityEventId = eventId,
                ParticipantId = participantId
            };
            context.EventRatings.Add(rating);
        }

        rating.Score = score;
        rating.Comment = comment.Trim();
        rating.RatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        return rating;
    }
}
