namespace VertexERP.API.GRNPdfExport
{
    public class GRNItemDto
    {
        public int PurchaseRequestItemId { get; set; }
        public string Remarks { get; set; }
    }

    public class GRNDto
    {
        public int PurchaseRequestId { get; set; }
        public string InvoiceNumber { get; set; }
        public string InvoiceDate { get; set; }
        public List<GRNItemDto> Items { get; set; }

        public GRNDto()
        {
            Items = new List<GRNItemDto>();
        }
    }

}
