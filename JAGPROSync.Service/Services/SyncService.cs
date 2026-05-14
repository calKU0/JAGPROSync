using JAGPROSync.Contracts.Repositories;
using JAGPROSync.Contracts.Services;

namespace JAGPROSync.Service.Services
{
    public class SyncService
    {
        private readonly IProductRepository _productRepo;
        private readonly IXlApiService _xlApiService;
        private readonly ILogger<SyncService> _logger;

        public SyncService(IProductRepository productRepo, ILogger<SyncService> logger, IXlApiService xlApiService)
        {
            _productRepo = productRepo;
            _logger = logger;
            _xlApiService = xlApiService;
        }

        public async Task SyncProducts(CancellationToken ct = default!)
        {
            _logger.LogInformation("Starting product synchronization...");

            int productCreatedCount = 0;
            int productUpdatedCount = 0;

            try
            {
                var productsToUpdate = await _productRepo.GetProductsToUpdate(ct);
                var productsToCreate = await _productRepo.GetProductsToCreate(ct);

                int productsToCreateCount = productsToCreate.Count();
                int productsToUpdateCount = productsToUpdate.Count();

                _logger.LogInformation("Products to update: {Count}", productsToUpdateCount);
                _logger.LogInformation("Products to create: {Count}", productsToCreateCount);

                foreach (var product in productsToUpdate)
                {
                    try
                    {
                        await _productRepo.UpdateProduct(product, ct);
                        _logger.LogInformation("Updated product with code {Code}", product.Code);
                        productUpdatedCount++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to update product with code {Code}", product.Code);
                    }
                }

                foreach (var product in productsToCreate)
                {
                    try
                    {
                        _xlApiService.CreateProduct(product);
                        _logger.LogInformation("Created product with code {Code}", product.Code);
                        productCreatedCount++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to create product with code {Code}", product.Code);
                    }
                }

                _logger.LogInformation(
                    """
                    Product synchronization completed.
                    Products created: {CreatedCount}/{ProductsToCreateCount}
                    Products updated: {UpdatedCount}/{ProductsToUpdateCount}
                    """,
                    productCreatedCount,
                    productsToCreateCount,
                    productUpdatedCount,
                    productsToUpdateCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during product synchronization.");
            }
        }
    }
}