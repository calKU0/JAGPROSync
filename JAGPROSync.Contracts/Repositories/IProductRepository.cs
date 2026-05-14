using JAGPROSync.Contracts.Models;

namespace JAGPROSync.Contracts.Repositories
{
    public interface IProductRepository
    {
        public Task<IEnumerable<Product>> GetProductsToCreate(CancellationToken ct = default);
        public Task<IEnumerable<Product>> GetProductsToUpdate(CancellationToken ct = default);
        public Task UpdateProduct(Product product, CancellationToken ct = default);
    }
}
