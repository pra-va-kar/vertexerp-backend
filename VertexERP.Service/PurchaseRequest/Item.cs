namespace VertexERP.Service.PurchaseRequest
{
    public class Item
    {
        public string Description { get; set; }
        public int Quantity { get; set; }
        public string UnitType { get; set; }
    }
    public class PurchaseRequest
    {
        public List<Item> Item { get; set; }
        public string Deadline { get; set; }
    }
}
