using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.EmailService;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.PurchaseRequestApproval
{
    public class PurchaseRequestApproverService : IPurchaseRequestApproverService
    {
        private readonly IPurchaseRequestRepository _purchaseRequestRepository;
        private readonly IPurchaseRequestApprovalRepository _purchaseRequestApprovalRepository;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IUserRepository _userRepository;
        private readonly IEmailSender _emailSender;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        public PurchaseRequestApproverService(IPurchaseRequestRepository purchaseReqeuestRepository, 
            IPurchaseRequestApprovalRepository purchaseRequestApprovalRepository, 
            IHttpContextProvider httpContextProvider, 
            IUserRepository userRepository, IEmailSender emailSender, UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            _purchaseRequestRepository = purchaseReqeuestRepository;
            _purchaseRequestApprovalRepository = purchaseRequestApprovalRepository;
            _httpContextProvider = httpContextProvider;
            _userRepository = userRepository;
            _emailSender = emailSender;
            _userManager = userManager;
            _configuration = configuration;
        }

        public async Task<PagedList<PurchaseRequestApproverDto>> FilterMyRequest(BaseFilter filter)
        {
            var userId = _httpContextProvider.GetCurrentUserId();

            var approver = await _purchaseRequestApprovalRepository.FindByCondition(x => x.Approver == userId);

            var responseList = new List<PurchaseRequestApproverDto>();
            int recordsTotal = approver?.Count() ?? 0;
            var filteredData = approver?.OrderByDescending(x => x.Id)?.Skip((filter.PageNumber - 1) * filter.PageSize)?.Take(filter.PageSize)?.ToList() ?? new List<Domain.Entities.PurchaseRequestApproval>();

            foreach (var approverItem in filteredData)
            {
                var purchaseRequest = await _purchaseRequestRepository.GetById(approverItem.PurchaseRequestId);
                var createdBy = (await _userRepository.FindByCondition(x => x.Id == purchaseRequest.CreatedBy)).FirstOrDefault();
                var approvers = await _purchaseRequestApprovalRepository.FindByCondition(x => x.PurchaseRequestId == approverItem.PurchaseRequestId);
                var approverIds = approvers.Select(a => a.Approver).ToList();

                var data = (await _userRepository.FindByCondition(u => approverIds.Contains(u.Id)))
                                               .ToDictionary(u => u.Id, u => u.UserName);
                var approverdetail = approvers.Select(a => new ApproverStatusDto
                {
                    ApproverId = a.Approver,
                    ApproverName = data.TryGetValue(a.Approver, out var userName) ? userName : null,
                    Status = a.Status.ToString(),
                    Remarks = a.Remarks
                }).ToList();
                var response = new PurchaseRequestApproverDto
                {
                    Id = approverItem.Id,
                    PurchaseRequestId = approverItem.PurchaseRequestId,
                    CreatedBy = createdBy.FullName ?? "N/A",
                    CreatedOn = purchaseRequest?.CreatedOn.ToString() ?? "N/A",
                    PurchaseRequestName = purchaseRequest.Name,
                    Approvers = approverdetail,
                };

                responseList.Add(response);
            }
            return new PagedList<PurchaseRequestApproverDto>(responseList, recordsTotal, filter.PageNumber, filter.PageSize);
        }
        public async Task ApprovePurchaseRequest(int purchaseRequestApprovalId, string? remarks)
        {
            var purchaseRequestApprover = await _purchaseRequestApprovalRepository.GetById(purchaseRequestApprovalId);
            if (purchaseRequestApprover == null)
            {
                throw new ValidationException("Purchase Request not found.");
            }
            if (purchaseRequestApprover.Status == Domain.Enum.PurchaseRequestApproverStatus.Declined)
            {
                throw new ValidationException("Purchase request already cancelled.");
            }

            if (purchaseRequestApprover.Status == Domain.Enum.PurchaseRequestApproverStatus.Approved)
            {
                throw new ValidationException("Purchase request already approved, You can't approve the request.");
            }
            purchaseRequestApprover.Status = Domain.Enum.PurchaseRequestApproverStatus.Approved;
            purchaseRequestApprover.Remarks = string.IsNullOrWhiteSpace(remarks) ? purchaseRequestApprover.Remarks : remarks;
            await _purchaseRequestApprovalRepository.Update(purchaseRequestApprover);
            await _purchaseRequestApprovalRepository.SaveChanges();

            // Check if all approvers have approved the request
            var allApprovers = await _purchaseRequestApprovalRepository.GetAllByPurchaseRequestId(purchaseRequestApprover.PurchaseRequestId);
            if (allApprovers.All(x=> x.Status == Domain.Enum.PurchaseRequestApproverStatus.Approved || x.Status == Domain.Enum.PurchaseRequestApproverStatus.ApprovedAndForwarded))
            {
                var purchaseRequest = await _purchaseRequestRepository.GetById(purchaseRequestApprover.PurchaseRequestId);
                purchaseRequest.Status = Domain.Enum.PurchaseRequestStatus.PurchaseRequestApproved;
                await _purchaseRequestRepository.Update(purchaseRequest);
                await _purchaseRequestRepository.SaveChanges();
                var purchaserequestApproval = await _purchaseRequestApprovalRepository.GetById(purchaseRequestApprovalId);
                var requester = await _purchaseRequestRepository.GetById(purchaserequestApproval.PurchaseRequestId);
                var user = await _userManager.FindByIdAsync(requester.CreatedBy);
                var purchaseRequestName = await _purchaseRequestRepository.GetById(purchaserequestApproval.PurchaseRequestId);
                _ = Task.Run(() => SendPurchaseRequestApprovedEmail(user.FullName ?? "User", user.Email, purchaseRequestName.Name));
            }
        }

        public async Task ForwardPurchaseRequest(int purchaseRequestApprovalId, string? remarks, string newApprover)
        {
            var purchaseRequestApprover = await _purchaseRequestApprovalRepository.GetById(purchaseRequestApprovalId);
            if (purchaseRequestApprover == null)
            {
                throw new ValidationException("Purchase Request Approver not found.");
            }
            if (purchaseRequestApprover.Approver != _httpContextProvider.GetCurrentUserId())
            {
                throw new ValidationException("Only Approver can forward requests.");
            }
            var purchaserequestId = purchaseRequestApprover.PurchaseRequestId;
            if (newApprover == _purchaseRequestRepository.GetById(purchaserequestId).Result.CreatedBy)
            {
                throw new ValidationException("Requester cannot be set as approver!");
            }
            var purchaseRequestApprovers = await _purchaseRequestApprovalRepository.GetAllByPurchaseRequestId(purchaserequestId);

            foreach (var data in purchaseRequestApprovers)
            {
                if (data.Approver == newApprover)
                {
                    throw new ValidationException("Target Approver can't be same.");
                }   
            }
            purchaseRequestApprover.Status = Domain.Enum.PurchaseRequestApproverStatus.ApprovedAndForwarded;
            purchaseRequestApprover.Remarks = string.IsNullOrWhiteSpace(remarks) ? purchaseRequestApprover.Remarks : remarks;
            await _purchaseRequestApprovalRepository.Update(purchaseRequestApprover);

            var newPurchaseRequestApprover = new Domain.Entities.PurchaseRequestApproval
            {
                PurchaseRequestId = purchaserequestId,
                Approver = newApprover,
                Status = Domain.Enum.PurchaseRequestApproverStatus.SendForApproval,
                Remarks = null 
            };
            await _purchaseRequestApprovalRepository.Create(newPurchaseRequestApprover);
            await _purchaseRequestApprovalRepository.SaveChanges();
        }

        public async Task RejectPurchaseRequest(int purchaseRequestApprovalId, string? remarks)
        {
            var purchaseRequestApprover = await _purchaseRequestApprovalRepository.GetById(purchaseRequestApprovalId);
            var purchaseRequest = await _purchaseRequestRepository.GetById(purchaseRequestApprover.PurchaseRequestId);
            if (purchaseRequestApprover == null)
            {
                throw new ValidationException("Purchase Request not found.");
            }

            if (purchaseRequestApprover.Approver != _httpContextProvider.GetCurrentUserId())
            {
                throw new ValidationException("User Approver can reject requests.");
            }

            purchaseRequestApprover.Status = Domain.Enum.PurchaseRequestApproverStatus.Declined;
            purchaseRequestApprover.Remarks = string.IsNullOrWhiteSpace(remarks) ? purchaseRequestApprover.Remarks : remarks;
            await _purchaseRequestApprovalRepository.Update(purchaseRequestApprover);
            await _purchaseRequestApprovalRepository.SaveChanges();

            // Check if any approver has rejected the request
            var allApprovers = await _purchaseRequestApprovalRepository.GetAllByPurchaseRequestId(purchaseRequestApprover.PurchaseRequestId);
            if (allApprovers.Any(x => x.Status == Domain.Enum.PurchaseRequestApproverStatus.Declined))
            {
                purchaseRequest.Status = Domain.Enum.PurchaseRequestStatus.PurchaseRequestDeclined;
                await _purchaseRequestRepository.Update(purchaseRequest);
                await _purchaseRequestRepository.SaveChanges();
                var purchaserequestApproval = await _purchaseRequestApprovalRepository.GetById(purchaseRequestApprovalId);
                var requester = await _purchaseRequestRepository.GetById(purchaserequestApproval.PurchaseRequestId);
                var user = await _userManager.FindByIdAsync(requester.CreatedBy);
                var purchaseRequestName = await _purchaseRequestRepository.GetById(purchaserequestApproval.PurchaseRequestId);
                _ = Task.Run(() => SendPurchaseRequestRejectEmail(user.FullName ?? "User", user.Email, purchaseRequestName.Name));
            }
        }

        private async Task SendPurchaseRequestRejectEmail(string user, string email, string purchaseRequestName)
        {
            var subject = "RFQ Rejected Notification";
            var body = $@"
            <html>
            <body>
                <p>Dear {user},</p>
                <p>This is to inform you that your Request for Quotation (RFQ), {purchaseRequestName}, has been rejected.</p>
                <p><a href='{_configuration["EmailSettings:FrontEndApplicationUrl"]}'>Click here to login</a></p>
                <p>Thank you</p>
                <p></p>
            </body>
            </html>";
            var message = new Message(new List<string> { email }, subject, body, null);

            await _emailSender.SendEmailAsync(message);
        }
        private async Task SendPurchaseRequestApprovedEmail(string user, string email, string purchaseRequestName)
        {
            var subject = "RFQ Approval Notification";
            var body = $@"
            <html>
            <body>
                <p>Dear {user},</p>
                <p>This is to inform you that your Request for Quotation (RFQ),{purchaseRequestName}, has been approved.</p>
                <p><a href='{_configuration["EmailSettings:FrontEndApplicationUrl"]}'>Click here to login</a></p>
                <p>Thank you</p>
                <p></p>
            </body>
            </html>";
            var message = new Message(new List<string> { email }, subject, body, null);

            await _emailSender.SendEmailAsync(message);
        }
    }
}
