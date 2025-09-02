using System.Linq.Expressions;

namespace WebStore.API.Repositories.Interfaces;

public interface IGenericRepository<T> where T : class
{
    // Get all entities
    Task<IEnumerable<T>> GetAllAsync();
    
    // Get entity by id
    Task<T?> GetByIdAsync(int id);
    
    // Get entities with filtering
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    
    // Add new entity
    Task<T> AddAsync(T entity);
    
    // Update existing entity
    Task UpdateAsync(T entity);
    
    // Delete entity
    Task DeleteAsync(T entity);
    
    // Get entities with includes
    Task<IEnumerable<T>> GetAllWithIncludesAsync(params Expression<Func<T, object>>[] includes);
}
