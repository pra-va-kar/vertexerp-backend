
using VertexERP.Domain.Repositories;

namespace VertexERP.Service.PurchaseRequestItem
{
    public class PurchaseRequestItemService : IPurchaseRequestItemService
    {
        private readonly IPurchaseRequestItemRepository _purchaseRequestItemRepository;
        private readonly IPurchaseRequestRepository _purchaseRequestRepository;
        public PurchaseRequestItemService(IPurchaseRequestItemRepository purchaseRequestItemRepository, IPurchaseRequestRepository purchaseRequestRepository)
        {
            _purchaseRequestItemRepository = purchaseRequestItemRepository;
            _purchaseRequestRepository = purchaseRequestRepository;
        }
        public async Task Add(AddPurchasRequestItemDTO newItem)
        {
            var purchaseRequest = await _purchaseRequestRepository.FindByCondition(p => p.Id == newItem.PurchaseRquestId && !p.IsDeleted);
            if (purchaseRequest != null)
            {
                await _purchaseRequestItemRepository.Create(new Domain.Entities.PurchaseRequestItem
                {
                    PurchaseRequestId = newItem.PurchaseRquestId,
                    Description = newItem.Description,
                    UnitType = newItem.UnitType,
                    Quantity = newItem.Quantity,
                    EstimatedUnitCost = newItem.EstimatedUnitCost
                });
                await _purchaseRequestItemRepository.SaveChanges();
            }
        }

        public async Task BulkAdd(List<AddPurchasRequestItemDTO> items)
        {
            await _purchaseRequestItemRepository.AddRange(items.Select(p => new Domain.Entities.PurchaseRequestItem
            {
                Description = p.Description,
                UnitType = p.UnitType,
                Quantity = p.Quantity,
                PurchaseRequestId = p.PurchaseRquestId,
                EstimatedUnitCost = p.EstimatedUnitCost
            }));
            await _purchaseRequestItemRepository.SaveChanges();
        }

        public async Task Delete(int id)
        {
            var item = await _purchaseRequestItemRepository.GetById(id);
            if(item != null)
            {
                await _purchaseRequestItemRepository.Delete(item);
                await _purchaseRequestItemRepository.SaveChanges();
                return;
            }
            throw new Exception("Item does not exist!");
        }

        public async Task DeletePurchaseRequestItems(int purchaseRequestId)
        {
            var items = await _purchaseRequestItemRepository.FindByCondition(p=>p.PurchaseRequestId == purchaseRequestId);
            if (items.Any())
            {
                _purchaseRequestItemRepository.DeleteRange(items);
                await _purchaseRequestItemRepository.SaveChanges();
                return;
            }
            throw new Exception("Items does not exist!");
        }

        public async Task<List<GetPurchaseRequestItemDTO>> GetAll()
        {
            return (await _purchaseRequestItemRepository.FindAll()).Select(p => new GetPurchaseRequestItemDTO
            {
                Id = p.Id,
                Description = p.Description,
                UnitType = p.UnitType,
                PurchaseRquestId = p.PurchaseRequestId,
                Quantity = p.Quantity,
                EstimatedUnitCost = p.EstimatedUnitCost
            }).ToList();
        }

        public async Task<GetPurchaseRequestItemDTO> GetById(int id)
        {
            var purchaseRequestItem = await _purchaseRequestItemRepository.GetById(id);
            return new GetPurchaseRequestItemDTO
            {
                Id = purchaseRequestItem.Id,
                Description = purchaseRequestItem.Description,
                UnitType = purchaseRequestItem.UnitType,
                PurchaseRquestId = purchaseRequestItem.PurchaseRequestId,
                Quantity = purchaseRequestItem.Quantity,
                EstimatedUnitCost = purchaseRequestItem.EstimatedUnitCost
            };
        }

        public async Task<List<GetPurchaseRequestItemDTO>> GetPurchaseRequestItems(int purchaseRequestId)
        {
            if(await _purchaseRequestRepository.GetById(purchaseRequestId) == null)
            {
                throw new Exception("Purchase request does not exist!");
            }
            var items = await _purchaseRequestItemRepository.FindByCondition(p => p.PurchaseRequestId == purchaseRequestId);
            return items.Select(p => new GetPurchaseRequestItemDTO
            {
                Id = p.Id,
                Description= p.Description,
                UnitType= p.UnitType,
                PurchaseRquestId= p.PurchaseRequestId,
                Quantity = p.Quantity, 
                CreatedOn = p.CreatedOn.Value.Date.ToString("yyyy-MM-dd") ?? null,
                EstimatedUnitCost = p.EstimatedUnitCost
            }).ToList();
        }

        public async Task Update(UpdatePurchaseRequestItemDTO item)
        {
            var purchaseItem = await _purchaseRequestItemRepository.GetById(item.Id);
            if(purchaseItem != null)
            {
                purchaseItem.Description = item.Description;
                purchaseItem.Quantity = item.Quantity;
                purchaseItem.UnitType = item.UnitType;
                purchaseItem.EstimatedUnitCost = item.EstimatedUnitCost;
                await _purchaseRequestItemRepository.Update(purchaseItem);
                await _purchaseRequestItemRepository.SaveChanges();
            }

            throw new Exception("Item does not exist!");
        }
    }
}
