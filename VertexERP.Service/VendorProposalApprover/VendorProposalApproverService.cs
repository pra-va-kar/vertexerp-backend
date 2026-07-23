using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.VendorProposalApprover
{
    public class VendorProposalApproverService : IVendorProposalApproverService
    {
        private readonly IVendorProposalRepository _vendorProposalRepository;
        private readonly IPurchaseRequestRepository _purchaseRequestRepository;
        private readonly IVendorProposalApproverRepository _vendorProposalApprovalRepository;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IUserRepository _userRepository;
        public VendorProposalApproverService(IVendorProposalRepository vendorProposalRepository,
            IVendorProposalApproverRepository vendorProposalApprovalRepository,
            IHttpContextProvider httpContextProvider,
            IUserRepository userRepository,
            IPurchaseRequestRepository purchaseReqeuestRepository)
        {
            _vendorProposalRepository = vendorProposalRepository;
            _vendorProposalApprovalRepository = vendorProposalApprovalRepository;
            _httpContextProvider = httpContextProvider;
            _userRepository = userRepository;
            _purchaseRequestRepository = purchaseReqeuestRepository;
        }

        public async Task AddVendorProposalApprovers(int purchaseRequestId, List<string> approvers)
        {
            var purchaseRequest = await _purchaseRequestRepository.GetById(purchaseRequestId);
            if (purchaseRequest == null)
            {
                throw new ValidationException("Purchase Request not found.");
            }
            foreach(var data in approvers)
            {
                if (data == _httpContextProvider.GetCurrentUserId())
                {
                    throw new ValidationException("Requester cannot be set as approver!");
                }
            }
            
            foreach (var approver in approvers)
            {
                var vendorProposalApprovers = new Domain.Entities.VendorProposalApproval
                {
                    PurchaseRequestId = purchaseRequestId,
                    Approver = approver,
                    Remarks = null,
                    Date = null,
                    Status = VendorProposalApproverStatus.BIDSendForApproval
                };
                await _vendorProposalApprovalRepository.Create(vendorProposalApprovers);
            }
            await _vendorProposalApprovalRepository.SaveChanges();
        }

        public async Task ApproveVendorRequest(int vendorRequestApprovalId, string? remarks)
        {
            var vendorRequestApprover = await _vendorProposalApprovalRepository.GetById(vendorRequestApprovalId);
            if (vendorRequestApprover == null)
            {
                throw new ValidationException("Vendor Approval Request not found.");
            }
            if (vendorRequestApprover.Status == Domain.Enum.VendorProposalApproverStatus.Declined)
            {
                throw new ValidationException("Vendor Approval Request already cancelled.");
            }

            if (vendorRequestApprover.Status == Domain.Enum.VendorProposalApproverStatus.Approved)
            {
                throw new ValidationException("Vendor Approval Request already approved, You can't approve the request.");
            }
            vendorRequestApprover.Status = Domain.Enum.VendorProposalApproverStatus.Approved;
            vendorRequestApprover.Date = DateTime.Now;
            vendorRequestApprover.Remarks = string.IsNullOrWhiteSpace(remarks) ? vendorRequestApprover.Remarks : remarks;
            await _vendorProposalApprovalRepository.Update(vendorRequestApprover);
            await _vendorProposalApprovalRepository.SaveChanges();
            // Check if all approvers have approved the request
            var allApprovers = await _vendorProposalApprovalRepository.GetAllByPurchaseRequestId(vendorRequestApprover.PurchaseRequestId);
            if (allApprovers.All(x=> x.Status == Domain.Enum.VendorProposalApproverStatus.Approved))
            {
                var purchaseRequest = await _purchaseRequestRepository.GetById(vendorRequestApprover.PurchaseRequestId);
                purchaseRequest.Status = Domain.Enum.PurchaseRequestStatus.BIDApproved;
                await _purchaseRequestRepository.Update(purchaseRequest);
                await _purchaseRequestRepository.SaveChanges();
            }
        }

        public async Task<PagedList<VendorProposalApproverDto>> FilterMyRequest(BaseFilter filter)
        {
            var userId = _httpContextProvider.GetCurrentUserId();

            var approver = await _vendorProposalApprovalRepository.FindByCondition(x => x.Approver == _httpContextProvider.GetCurrentUserId());

            var responseList = new List<VendorProposalApproverDto>();
            int recordsTotal = approver?.Count() ?? 0;
            var filteredData = approver?.OrderByDescending(x => x.Id)?.Skip((filter.PageNumber - 1) * filter.PageSize)?.Take(filter.PageSize)?.ToList() ?? new List<Domain.Entities.VendorProposalApproval>();

            foreach (var approverItem in filteredData)
            {
                var purchaseRequest = await _purchaseRequestRepository.GetById(approverItem.PurchaseRequestId);
                var createdBy = (await _userRepository.FindByCondition(x => x.Id == purchaseRequest.CreatedBy)).FirstOrDefault();

                var approvers = await _vendorProposalApprovalRepository.FindByCondition(x => x.PurchaseRequestId == approverItem.PurchaseRequestId);
                var approverIds = approvers.Select(a => a.Approver).ToList();
                var approverUsernames = (await _userRepository
                                                .FindByCondition(u => approverIds.Contains(u.Id)))
                                                .Select(u => u.UserName).ToList();

                var response = new VendorProposalApproverDto
                {
                    Id = approverItem.Id,
                    PurchaseRequestId = approverItem.PurchaseRequestId,
                    CreatedBy = createdBy.FullName ?? "N/A",
                    CreatedOn = purchaseRequest?.CreatedOn.ToString() ?? "N/A",
                    Approvers = approverUsernames,
                    Status = approverItem.Status.ToString(),
                    PurchaseRequestName = _purchaseRequestRepository.GetById(approverItem.PurchaseRequestId).Result.Name,
                };

                responseList.Add(response);
            }
            return new PagedList<VendorProposalApproverDto>(responseList, recordsTotal, filter.PageNumber, filter.PageSize);
        }

        public async Task RejectVendorRequest(int vendorRequestApprovalId, string? remarks)
        {
            var vendorRequestApprover = await _vendorProposalApprovalRepository.GetById(vendorRequestApprovalId);
            if (vendorRequestApprover == null)
            {
                throw new ValidationException("Vendor Approval Request not found.");
            }
            vendorRequestApprover.Status = Domain.Enum.VendorProposalApproverStatus.Declined;
            vendorRequestApprover.Date = DateTime.Now;
            vendorRequestApprover.Remarks = string.IsNullOrWhiteSpace(remarks) ? vendorRequestApprover.Remarks : remarks;
            await _vendorProposalApprovalRepository.Update(vendorRequestApprover);
            await _vendorProposalApprovalRepository.SaveChanges();

            var allApprovers = await _vendorProposalApprovalRepository.GetAllByPurchaseRequestId(vendorRequestApprover.PurchaseRequestId);
            if (allApprovers.Any(x => x.Status == Domain.Enum.VendorProposalApproverStatus.Declined))
            {
                var purchaseRequest = await _purchaseRequestRepository.GetById(vendorRequestApprover.PurchaseRequestId);
                purchaseRequest.Status = Domain.Enum.PurchaseRequestStatus.BIDRejected;
                await _purchaseRequestRepository.Update(purchaseRequest);
                await _purchaseRequestRepository.SaveChanges();
            }
        }
    }
}
