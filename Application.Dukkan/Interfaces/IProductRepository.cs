using Domain.Dukkan.Models.ProductModule;

namespace Application.Dukkan.Interfaces;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    void Update(Product product);
    void Delete(Product product);
    Task<int> SaveChangesAsync();
}
