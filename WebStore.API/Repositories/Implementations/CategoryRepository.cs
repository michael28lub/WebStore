using Microsoft.EntityFrameworkCore;
using WebStore.API.Data;
using WebStore.API.Models;
using WebStore.API.Repositories.Interfaces;

namespace WebStore.API.Repositories.Implementations;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Category?> GetCategoryWithProductsAsync(int categoryId)
    {
        return await _dbSet
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == categoryId);
    }

    public async Task<IEnumerable<Category>> GetCategoriesWithProductCountAsync()
    {
        return await _dbSet
            .Include(c => c.Products)
            .Select(c => new Category
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Products = c.Products
            })
            .ToListAsync();
    }

    public override async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _dbSet
            .Include(c => c.Products)
            .ToListAsync();
    }
}
