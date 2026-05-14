namespace JAGPROSync.Contracts.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public int Type { get; set; }
        public string Unit { get; set; } = default!;
        public int PriceId { get; set; }
        public int CostType { get; set; }
        public int WarehouseId { get; set; }
        public int KGO { get; set; }
        public int BuyVatType { get; set; }
        public int SellVatType { get; set; }
        public decimal SellVat { get; set; }
        public decimal BuyVat { get; set; }
        public char BuyVatGroup { get; set; }
        public char SellVatGroup { get; set; }
        public decimal InitSellVat { get; set; }
        public decimal InitBuyVat { get; set; }
        public bool Concesion { get; set; }
        public bool Scrap { get; set; }
        public bool Deposit { get; set; }
        public int SKNId { get; set; }
        public bool SellUnit { get; set; }
        public string? SWW { get; set; }
        public string Ean { get; set; } = default!;
        public decimal MinMargin { get; set; }
        public decimal ServiceCost { get; set; }
        public decimal Excise { get; set; }
        public decimal Duty { get; set; }
        public string? Description { get; set; }
        public string? FPP { get; set; }
        public string? PCN { get; set; }
        public bool MPP { get; set; }
        public string? Catalogue { get; set; }
        public decimal NetWeight { get; set; }
        public decimal GrossWeight { get; set; }
        public string NetWeightUnit { get; set; } = default!;
        public string GrossWeightUnit { get; set; } = default!;
        public decimal VolumeL { get; set; }
        public decimal VolumeM { get; set; }
        public string? Certificate { get; set; }
        public bool Archived { get; set; }
    }
}
