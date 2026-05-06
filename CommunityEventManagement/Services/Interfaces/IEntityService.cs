using CommunityEventManagement.Models;

namespace CommunityEventManagement.Services.Interfaces;

public interface IEntityService<T> where T : BaseEntity
{
    Task<List<T>> GetAllAsync();

    Task<T?> GetByIdAsync(int id);

    Task<T> SaveAsync(T entity);

    Task DeleteAsync(int id);
}
