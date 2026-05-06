using CommunityEventManagement.Models;

namespace CommunityEventManagement.Services.Interfaces;

public interface IRegistrationService
{
    Task<List<Registration>> GetRegistrationsForParticipantAsync(int participantId);

    Task<Registration> RegisterAsync(int eventId, Participant participant);

    Task CancelAsync(int registrationId);

    Task<EventRating> RateEventAsync(int eventId, int participantId, int score, string comment);
}
