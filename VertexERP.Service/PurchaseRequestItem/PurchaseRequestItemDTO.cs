using VertexERP.Domain.Entities;

namespace VertexERP.Service.PurchaseRequestItem
{
    public class AddPurchasRequestItemDTO : UserInputAddPurhcaseRequestItemDTO
    {
        public int PurchaseRquestId { get; set; }
    }

    public class GetPurchaseRequestItemDTO : AddPurchasRequestItemDTO
    {
        public int Id { get; set; }
        public string CreatedOn { get; set; }

    }

    public class UserInputAddPurhcaseRequestItemDTO
    {
        public required string Description { get; set; }
        public required string UnitType { get; set; }
        public int Quantity { get; set; }
        public decimal EstimatedUnitCost { get; set; }
        public decimal? TotalCost { get; set; }
    }

    public class UpdatePurchaseRequestItemDTO :AddPurchasRequestItemDTO
    {
        public int Id { get; set; }
    }

    public class BidComparisonExcelDTO
    {
        public int PurchaseRequestItemId { get; set; }
        public string Item { get; set; }
        public int Quantity { get; set; }
        public TaxPayerStatus? TaxPayerStatus { get; set; }

        public decimal? Tax { get; set; }
        public decimal? Price { get; set; }

        public string? Unit { get; set; }

        public decimal? Total { get; set; }

        public int? VendorId { get; set; }

        public string? VendorName { get; set;}
        public DateOnly? DateOfSubmission { get; set; }
        public int? PurchaseRequestId { get; set; }

        public string? Remarks { get; set; }
    }
}