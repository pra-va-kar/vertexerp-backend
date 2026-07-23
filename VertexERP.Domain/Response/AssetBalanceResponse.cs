namespace VertexERP.Domain.Response
{
    public class AssetBalanceResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal? Balance { get; set; } = 0;
        public decimal? Quantity { get; set; } = 0;
    }

    public class AssetBalanceResponseDto : AssetBalanceResponse
    {
        public string? Description { get; set; } = null;
        public decimal? UnitPrice { get; set; } = null;
        public DateOnly? PurchaseDate { get; set; } = null;
        public string? Supplier { get; set; } = null;
    }
}
