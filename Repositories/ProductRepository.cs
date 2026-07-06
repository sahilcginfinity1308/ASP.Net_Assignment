using Sahil.Catalog.Api.Models;
namespace Sahil.Catalog.Api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly Dictionary<int, Product> products = new();
    private int nextId = 1;
    public Task<Product> CreateAsync(CreateProductDto dto)
    {
        var product =new Product(nextId++, dto.Name, dto.Price, dto.Category);
        products.Add(product.Id, product);
        return Task.FromResult(product);
    }

    public Task<bool> DeleteAsync(int id)
    {
        return Task.FromResult(products.Remove(id));
    }

    public Task<IEnumerable<Product>> GetAllAsync()
    {
        return Task.FromResult(products.Values.AsEnumerable());
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        products.TryGetValue(id, out var product);
        return Task.FromResult(product);
    }

    public Task<bool> UpdateAsync(int id, CreateProductDto dto)
    {
        if(!products.ContainsKey(id))
        {
            return Task.FromResult(false);
        }
        products[id] = new Product(id, dto.Name, dto.Price, dto.Category);
        return Task.FromResult(true);
    }
}