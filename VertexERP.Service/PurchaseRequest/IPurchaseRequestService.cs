using VertexERP.Domain.Response;

namespace VertexERP.Service.PurchaseRequest
{
    public interface IPurchaseRequestService
    {
        Task<PagedList<PurchaseRequestResponseDto>> GetPurchaseRequest(BaseFilter filter, bool forBID);
        Task<PurchaseRequestResponseDto> GetPurchaseRequestById(int id);
        Task DeletePurchaseRequest(int id);
        Task<PurchaseRequestResponseDto> EditPurchaseRequest(CreatePurchaseRequestDto purchase, string s3BucketFilePath, bool isDraft);
        Task<PurchaseRequestResponseDto> AddPurchaseRequest(CreatePurchaseRequestDto purchaseRequest, string s3BucketFilePath, bool isDraft, bool isSent);
        Task<PurchaseRequestResponseDto> SavePurchaseRequest(CreatePurchaseRequestDto purchaseRequest, string s3BucketFilePath);
        Task<PurchaseRequestResponseDto> DraftPurchaseRequest(CreatePurchaseRequestDto purchaseRequest, string s3BucketFilePath);
    }
}
