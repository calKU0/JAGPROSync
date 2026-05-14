using Dapper;
using JAGPROSync.Contracts.Models;
using JAGPROSync.Contracts.Repositories;
using JAGPROSync.Infrastructure.Data;
using JAGPROSync.Infrastructure.Mapping;
using System.Data;

namespace JAGPROSync.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        public readonly IDbExecutor _db;
        public ProductRepository(IDbExecutor db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Product>> GetProductsToCreate(CancellationToken ct = default)
        {
            const string sql = "dbo.GetProductsToCreateInJAGPRO";

            return await _db.QueryAsync<Product>(
                sql,
                commandType: CommandType.StoredProcedure,
                ct: ct);
        }

        public async Task<IEnumerable<Product>> GetProductsToUpdate(CancellationToken ct = default)
        {
            const string sql = "dbo.GetProductsToUpdateInJAGPRO";

            return await _db.QueryAsync<Product>(
                sql,
                commandType: CommandType.StoredProcedure,
                ct: ct);
        }

        public async Task UpdateProduct(Product product, CancellationToken ct = default)
        {
            const string sql = "dbo.UpdateProductInJAGPRO";

            var parameters = new DynamicParameters();

            parameters.Add("@Id", product.Id);
            parameters.Add("@Code", product.Code);
            parameters.Add("@Name", product.Name);
            parameters.Add("@Type", product.Type);
            parameters.Add("@Unit", product.Unit);
            parameters.Add("@PriceId", product.PriceId);
            parameters.Add("@CostType", product.CostType);
            parameters.Add("@WarehouseId", product.WarehouseId);
            parameters.Add("@KGO", product.KGO);
            parameters.Add("@BuyVatType", product.BuyVatType);
            parameters.Add("@SellVatType", product.SellVatType);
            parameters.Add("@SellVat", product.SellVat);
            parameters.Add("@BuyVat", product.BuyVat);
            parameters.Add("@BuyVatGroup", VatGroupMapper.MapInitGroupToJAGPROVat(product.BuyVatGroup));
            parameters.Add("@SellVatGroup", VatGroupMapper.MapInitGroupToJAGPROVat(product.SellVatGroup));
            parameters.Add("@InitSellVat", product.InitSellVat);
            parameters.Add("@InitBuyVat", product.InitBuyVat);
            parameters.Add("@Concesion", product.Concesion);
            parameters.Add("@Scrap", product.Scrap);
            parameters.Add("@Deposit", product.Deposit);
            parameters.Add("@SKNId", product.SKNId);
            parameters.Add("@SellUnit", product.SellUnit);
            parameters.Add("@SWW", product.SWW);
            parameters.Add("@Ean", product.Ean);
            parameters.Add("@MinMargin", product.MinMargin);
            parameters.Add("@ServiceCost", product.ServiceCost);
            parameters.Add("@Excise", product.Excise);
            parameters.Add("@Duty", product.Duty);
            parameters.Add("@Description", product.Description);
            parameters.Add("@FPP", product.FPP);
            parameters.Add("@PCN", product.PCN);
            parameters.Add("@MPP", product.MPP);
            parameters.Add("@Catalogue", product.Catalogue);
            parameters.Add("@NetWeight", product.NetWeight);
            parameters.Add("@GrossWeight", product.GrossWeight);
            parameters.Add("@NetWeightUnit", product.NetWeightUnit);
            parameters.Add("@GrossWeightUnit", product.GrossWeightUnit);
            parameters.Add("@VolumeL", product.VolumeL);
            parameters.Add("@VolumeM", product.VolumeM);
            parameters.Add("@Certificate", product.Certificate);
            parameters.Add("@Archived", product.Archived);

            await _db.ExecuteAsync(
                sql,
                parameters,
                commandType: CommandType.StoredProcedure,
                ct: ct);
        }
    }
}
