using VertexERP.Service.PurchaseRequestApproval;
using VertexERP.Service.PurchaseRequestItem;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.PurchaseRequest
{
    public class PurchaseRequestDto
    {
        [Required]
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(500, ErrorMessage = "Name must be maximum 500 character long.")]
        public string PurchaseRequestName { get; set; }
        public string Deadline { get; set; }
        public List<int>? Vendors { get; set; }
        public List<UserInputAddPurhcaseRequestItemDTO> Items { get; set; }
        public List<PurchaseRequestApprovalDto> Approvers { get; set; }
    }
}
