namespace VertexERP.Service.PurchaseRequestItem
{
    public interface IPurchaseRequestItemService
    {
        Task Add(AddPurchasRequestItemDTO newItem);
        Task<List<GetPurchaseRequestItemDTO>> GetAll();
        Task<GetPurchaseRequestItemDTO> GetById(int id);
        Task BulkAdd(List<AddPurchasRequestItemDTO> items);
        Task Delete (int id);
        Task Update(UpdatePurchaseRequestItemDTO item);
        Task DeletePurchaseRequestItems(int purchaseRequestId);
        Task<List<GetPurchaseRequestItemDTO>> GetPurchaseRequestItems(int purchaseRequestId);
    }
}