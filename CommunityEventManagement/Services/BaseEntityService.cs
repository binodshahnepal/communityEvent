using CommunityEventManagement.Data;
using CommunityEventManagement.Models;
using CommunityEventManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagement.Services;

public abstract class BaseEntityService<T>(IDbContextFactory<ApplicationDbContext> contextFactory) : IEntityService<T>
    where T : BaseEntity
{
    protected IDbContextFactory<ApplicationDbContext> ContextFactory { get; } = contextFactory;

    public virtual async Task<List<T>> GetAllAsync()
    {
        await using var context = await ContextFactory.CreateDbContextAsync();
        return await IncludeRelated(context.Set<T>())
            .OrderBy(entity => entity.Name)
            .ToListAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        await using var context = await ContextFactory.CreateDbContextAsync();
        return await IncludeRelated(context.Set<T>())
            .FirstOrDefaultAsync(entity => entity.Id == id);
    }

    public virtual async Task<T> SaveAsync(T entity)
    {
        Validate(entity);

        try
        {
            await using var context = await ContextFactory.CreateDbContextAsync();
            if (entity.Id == 0)
            {
                context.Set<T>().Add(entity);
            }
            else
            {
                context.Set<T>().Update(entity);
            }

            await context.SaveChangesAsync();
            return entity;
        }
        catch (DbUpdateException exception)
        {
            throw new CommunityEventDataException($"The {typeof(T).Name} record could not be saved.", exception);
        }
    }

    public virtual async Task DeleteAsync(int id)
    {
        try
        {
            await using var context = await ContextFactory.CreateDbContextAsync();
            var entity = await context.Set<T>().FindAsync(id);
            if (entity is null)
            {
                return;
            }

            context.Set<T>().Remove(entity);
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException exception)
        {
            throw new CommunityEventDataException($"The {typeof(T).Name} record could not be deleted because it is still in use.", exception);
        }
    }

    protected virtual IQueryable<T> IncludeRelated(IQueryable<T> query)
    {
        return query;
    }

    protected virtual void Validate(T entity)
    {
        if (string.IsNullOrWhiteSpace(entity.Name))
        {
            throw new ArgumentException("A name is required.");
        }
    }
}
