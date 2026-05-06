using CommunityEventManagement.Models;

namespace CommunityEventManagement.Services.Interfaces;

public interface IParticipantService : IEntityService<Participant>
{
    Task<Participant?> GetByEmailAsync(string email);
}
