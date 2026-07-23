using VertexERP.Domain.Entities;

namespace VertexERP.Service.VenderProposal
{
    public interface IVenderProposalService
    {
        Task<VendorProposalRequest> Save(VendorProposalRequest request);
        Task<AddGoodReceiptNoteDto> AddGoodReceiptNote(AddGoodReceiptNoteDto request, string s3BucketFilepath);
        Task<string> AddVendorSentAttachmnet(UploadVendorSendAttachmentDto request);
        Task<VendorProposalResponseDto> GetByPurchaseRequestId(int purchseRequestId);
        Task<VendorProposalRequestEditDto> UpdateVendorProposalRequest(VendorProposalRequestEditDto request);
    }
}