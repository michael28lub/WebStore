using WebStore.API.Models;

namespace WebStore.API.Repositories.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
    Task<IEnumerable<Product>> GetProductsWithLowStockAsync(int threshold);
    Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm);
}
