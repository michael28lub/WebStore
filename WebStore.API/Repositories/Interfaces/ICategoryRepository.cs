using WebStore.API.Models;

namespace WebStore.API.Repositories.Interfaces;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<Category?> GetCategoryWithProductsAsync(int categoryId);
    Task<IEnumerable<Category>> GetCategoriesWithProductCountAsync();
}
