using VertexERP.Service.PurchaseRequestItem;

namespace VertexERP.Service.PurchaseRequest
{
    public class PurchaseRequestResponseDto
    {
        private int _id;
        public int Id
        {
            get { return _id; }
            set
            {
                _id = value;
                UpdateCode();
            }
        }
        public string PurchaseRequestName { get; set; }
        public List<string> Attachment { get; set; }
        public string Status { get; set; }
        public string Deadline { get; set; }
        public IList<VenderData>? Venders { get; set; }
        public IList<GetPurchaseRequestItemDTO> Items { get; set; }
        public List<ApproverData> Approvers { get; set; }
        public List<ApproverData> Reviewers { get; set; }
        public string? Code { get; private set; }
        private void UpdateCode()
        {
             Code = "PR-" + Id.ToString();
        }
    }
}
