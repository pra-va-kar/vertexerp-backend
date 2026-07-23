using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.AwsService;
using VertexERP.Service.EmailService;
using VertexERP.Service.PurchaseRequestItem;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Transactions;

namespace VertexERP.Service.PurchaseRequest
{
    public class PurchaseRequestService : IPurchaseRequestService
    {
        private readonly IPurchaseRequestRepository _purchaseRequestRepository;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IQuotationRepository _quotationRepository;
        private readonly IEmailSender _emailSender;
        private readonly EmailConfiguration _emailConfig;
        private readonly IAwsService _awsService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPurchaseRequestItemService _purchaseRequestItemService;
        private readonly IPurchaseRequestApprovalRepository _purchaseRequestApprovalRepository;
        private readonly IPurchaseRequestItemRepository _purchaseRequestItemRepository;
        private readonly IVenderRepository _venderRepository;
        private readonly IUserRepository _userRepository;
        public PurchaseRequestService(IPurchaseRequestRepository purchaseRequestRepository,
            IHttpContextProvider httpContextProvider,
            IQuotationRepository quotationRepository,
            IEmailSender emailSender,
            EmailConfiguration emailConfig,
            IAwsService awsService,
            UserManager<ApplicationUser> userManager,
            IPurchaseRequestItemService purchaseRequestItemService,
            IPurchaseRequestApprovalRepository purchaseRequestApprovalRepository,
            IPurchaseRequestItemRepository purchaseRequestItemRepository,
            IVenderRepository venderRepository,
            IUserRepository userRepository)
        {
            _purchaseRequestRepository = purchaseRequestRepository;
            _httpContextProvider = httpContextProvider;
            _quotationRepository = quotationRepository;
            _emailSender = emailSender;
            _emailConfig = emailConfig;
            _awsService = awsService;
            _userManager = userManager;
            _purchaseRequestItemService = purchaseRequestItemService;
            _purchaseRequestApprovalRepository = purchaseRequestApprovalRepository;
            _purchaseRequestItemRepository = purchaseRequestItemRepository;
            _venderRepository = venderRepository;
            _userRepository = userRepository;
        }
        public async Task<PagedList<PurchaseRequestResponseDto>> GetPurchaseRequest(BaseFilter filter, bool forBid)
        {
            var purchase = forBid ? await _purchaseRequestRepository.FindByCondition(x => x.IsDeleted == false && x.Status != PurchaseRequestStatus.CancelPurchaseRequest && x.Status != PurchaseRequestStatus.SavedToDraft && x.Status != PurchaseRequestStatus.SendForApproval && x.Status != PurchaseRequestStatus.PurchaseRequestApproved && x.Status != PurchaseRequestStatus.PurchaseRequestDeclined) :
                await _purchaseRequestRepository.FindByCondition(x => x.IsDeleted == false);
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                purchase = purchase.Where(x => x.Name.ToLower().Contains(filter.SearchTerm.ToLower()));
            }
            var pagination = purchase?.OrderByDescending(x => x.Id)?.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize).OrderByDescending(x => x.Id).ToList();
            var responseDtoList = new List<PurchaseRequestResponseDto>();
            foreach (var p in pagination)
            {
                var attachmentUrls = new List<string>();
                if (!string.IsNullOrWhiteSpace(p.Attachment))
                {
                    var attachmentPaths = p.Attachment.Split("||");
                    foreach (var attachmentPath in attachmentPaths)
                    {
                        var attachmentUrl = await _awsService.GetDocumentUrl(attachmentPath.Trim());
                        attachmentUrls.Add(attachmentUrl);
                    }
                }
                var items = await _purchaseRequestItemService.GetPurchaseRequestItems(p.Id);
                var quotations = await _quotationRepository.FindByCondition(x => x.PurchaseRequestId == p.Id);
                var vendors = await _venderRepository.FindByIds(quotations.Select(x => x.VendorId).ToList());
                var vendorList = new List<VenderData>();
                foreach (var quotation in quotations)
                {
                    var vendor = new VenderData()
                    {
                        Id = quotation.VendorId,
                        VenderName = vendors.FirstOrDefault(x => x.Id == quotation.VendorId).Name,
                        VenderEmail = vendors.FirstOrDefault(x => x.Id == quotation.VendorId).Email
                    };
                    vendorList.Add(vendor);
                }

                var purchaseRequestApprovers = (await _purchaseRequestApprovalRepository.FindByCondition(x => x.PurchaseRequestId == p.Id)).ToList();
                var approverList = new List<ApproverData>();
                var reviewerList = new List<ApproverData>();
                var users = await _userRepository.GetByIds(purchaseRequestApprovers.Select(x => x.Approver).ToList());
                foreach (var item in purchaseRequestApprovers)
                {
                    var user = users.FirstOrDefault(x => x.Id == item.Approver);
                    var approver = new ApproverData
                    {
                        Id = item.Approver,
                        Status = item.Status.DisplayString(),
                        ApproverName = user?.FullName,
                        ApproverEmail = user?.Email,
                        Designation = user?.Designation,
                        Role = (await _userManager.GetRolesAsync(user))?.FirstOrDefault(),
                        Remarks = item.Remarks
                    };
                    if (item.Status == Domain.Enum.PurchaseRequestApproverStatus.ApprovedAndForwarded)
                    {
                        reviewerList.Add(approver);
                    }
                    else
                    {
                        approverList.Add(approver);
                    }
                }

                responseDtoList.Add(new PurchaseRequestResponseDto
                {
                    Id = p.Id,
                    PurchaseRequestName = p.Name,
                    Attachment = attachmentUrls,
                    Deadline = p.Deadline.ToString(),
                    Status = p.Status.ToString(),
                    Items = items,
                    Venders = vendorList,
                    Approvers = approverList,
                    Reviewers = reviewerList
                });
            }
            var total = purchase?.Count() ?? 0;
            return new PagedList<PurchaseRequestResponseDto>(responseDtoList, total, filter.PageNumber, filter.PageSize);
        }

        public async Task<PurchaseRequestResponseDto> GetPurchaseRequestById([Required] int id)
        {
            var purchaseQuery = await _purchaseRequestRepository.FindByCondition(x => x.Id == id && x.IsDeleted == false);
            var purchase = purchaseQuery.FirstOrDefault();
            if (purchase == null)
            {
                throw new Exception("Purchase request not found.");
            }
            var attachmentUrls = new List<string>();
            if (!string.IsNullOrWhiteSpace(purchase.Attachment))
            {
                var attachmentPaths = purchase.Attachment.Split("||");
                foreach (var attachmentPath in attachmentPaths)
                {
                    var attachmentUrl = await _awsService.GetDocumentUrl(attachmentPath.Trim());
                    attachmentUrls.Add(attachmentUrl);
                }
            }
            var quotations = await _quotationRepository.FindByCondition(x => x.PurchaseRequestId == id);
            var vendorList = new List<VenderData>(); 
            var vendors = await _venderRepository.FindByIds(quotations.Select(x => x.VendorId).ToList());
            foreach (var quotation in quotations)
            {
                var vendor = new VenderData()
                {
                    Id = quotation.VendorId,
                    VenderName = vendors.FirstOrDefault(x => x.Id == quotation.VendorId).Name,
                    VenderEmail = vendors.FirstOrDefault(x => x.Id == quotation.VendorId).Email
                };
                vendorList.Add(vendor);
            }
            var items = await _purchaseRequestItemService.GetPurchaseRequestItems(id);

            var purchaseRequestApprovers = (await _purchaseRequestApprovalRepository.FindByCondition(x => x.PurchaseRequestId == id)).ToList();
            var approverList = new List<ApproverData>();
            var reviewerList = new List<ApproverData>();
            var users = await _userRepository.GetByIds(purchaseRequestApprovers.Select(x => x.Approver).ToList());
            foreach (var item in purchaseRequestApprovers)
            {
                var user = users.FirstOrDefault(x => x.Id == item.Approver);
                var approver = new ApproverData
                {
                    Id = item.Approver,
                    Status = item.Status.DisplayString(),
                    ApproverName = user?.FullName,
                    ApproverEmail = user?.Email,
                    Designation = user?.Designation,
                    Role = (await _userManager.GetRolesAsync(user))?.FirstOrDefault(),
                };
                if (item.Status == Domain.Enum.PurchaseRequestApproverStatus.ApprovedAndForwarded)
                {
                    reviewerList.Add(approver);
                }
                else
                {
                    approverList.Add(approver);
                }
            }
            var response = new PurchaseRequestResponseDto
            {
                Id = purchase.Id,
                PurchaseRequestName = purchase.Name,
                Attachment = attachmentUrls,
                Deadline = purchase.Deadline.ToString(),
                Status = purchase.Status.ToString(),
                Venders = vendorList,
                Items = items,
                Approvers = approverList,
                Reviewers = reviewerList
            };
            return response;
        }
        public async Task DeletePurchaseRequest(int id)
        {
            var purchase = await _purchaseRequestRepository.GetById(id);
            if (purchase == null)
            {
                throw new ValidationException("Purchase request not found.");
            }
            if (purchase.Status != PurchaseRequestStatus.SavedToDraft)
            {
                throw new Exception("Cannot delete as the status has been changed from draft!");
            }
            purchase.IsDeleted = true;
            await _purchaseRequestItemService.DeletePurchaseRequestItems(purchase.Id);
            await _purchaseRequestRepository.Update(purchase);
            await _purchaseRequestRepository.SaveChanges();
        }
        public async Task<PurchaseRequestResponseDto> EditPurchaseRequest(CreatePurchaseRequestDto purchase, string s3BucketFilePath, bool isDraft)
        {
            if (purchase.Id.HasValue)
            {
                if (purchase.Items.Any(x =>
                {
                    if (int.TryParse(x.UnitType, out int unitTypeValue))
                    {
                        // Check if the parsed integer is defined in the UnitType enum
                        return !Enum.IsDefined(typeof(UnitType), unitTypeValue);
                    }
                    else
                    {
                        return true;
                    }
                }))
                {
                    throw new Exception("Invalid Unit Type");
                }
                var result = await _purchaseRequestRepository.GetById(purchase.Id.Value);
                if (result == null)
                {
                    throw new Exception("Cannot edit purchase request for provided Id!");
                }
                if (result.IsDeleted == true)
                {
                    throw new Exception("This purchase request has been deleted!");
                }
                if (result.Status == PurchaseRequestStatus.SavedToDraft || result.Status == PurchaseRequestStatus.PurchaseRequestDeclined)
                {
                    result.Name = purchase.PurchaseRequestName;
                    result.IsDeleted = false;
                    result.UpdatedBy = _httpContextProvider.GetCurrentUserId();
                    result.UpdatedOn = DateTime.Now;
                    result.Status = isDraft == true ? PurchaseRequestStatus.SavedToDraft : isDraft == false ? PurchaseRequestStatus.SendForApproval : PurchaseRequestStatus.CancelPurchaseRequest;
                    result.Deadline = DateOnly.Parse(purchase.Deadline);
                    result.Attachment = s3BucketFilePath;
                    await _purchaseRequestRepository.Update(result);
                    await _purchaseRequestItemService.DeletePurchaseRequestItems(purchase.Id.Value);
                    await _purchaseRequestItemService.BulkAdd(purchase.Items.Select(p => new AddPurchasRequestItemDTO
                    {
                        Description = p.Description,
                        UnitType = p.UnitType,
                        PurchaseRquestId = purchase.Id.Value,
                        Quantity = p.Quantity,
                        EstimatedUnitCost = p.EstimatedUnitCost
                    }).ToList());
                    await _purchaseRequestRepository.SaveChanges();
                    var previousQuotations = await _quotationRepository.FindByCondition(x => x.PurchaseRequestId == result.Id);
                    foreach (var data in previousQuotations)
                    {
                        await _quotationRepository.Delete(data);
                    }
                    var quotations = new List<Domain.Entities.Quotation>();
                    foreach (var vendor in purchase?.Venders)
                    {
                        var quotation = new Domain.Entities.Quotation
                        {
                            VendorId = vendor,
                            PurchaseRequestId = purchase.Id.Value
                        };
                        quotations.Add(quotation);
                    }
                    await _quotationRepository.AddRange(quotations);
                    await _quotationRepository.SaveChanges();
                    var previousApprovers = await _purchaseRequestApprovalRepository.FindByCondition(x => x.PurchaseRequestId == result.Id);
                    foreach (var data in previousApprovers)
                    {
                        await _purchaseRequestApprovalRepository.Delete(data);
                    }
                    var purchaseRequestApprovers = new List<Domain.Entities.PurchaseRequestApproval>();
                    foreach (var approver in purchase?.Approvers)
                    {
                        var purchaseRequestApprover = new Domain.Entities.PurchaseRequestApproval
                        {
                            Approver = approver.ApproverId,
                            PurchaseRequestId = purchase.Id.Value,
                            Remarks = null,
                            Status = PurchaseRequestApproverStatus.SendForApproval
                        };
                        purchaseRequestApprovers.Add(purchaseRequestApprover);
                    }
                    await _purchaseRequestApprovalRepository.AddRange(purchaseRequestApprovers);
                    await _purchaseRequestApprovalRepository.SaveChanges();
                    var attachmentUrls = new List<string>();
                    if (!string.IsNullOrEmpty(result.Attachment))
                    {
                        var attachmentPaths = result.Attachment.Split("||");
                        foreach (var attachmentPath in attachmentPaths)
                        {
                            var url = await _awsService.GetDocumentUrl(attachmentPath.Trim());
                            attachmentUrls.Add(url);
                        }
                    }
                    var items = await _purchaseRequestItemService.GetPurchaseRequestItems(purchase.Id.Value);
                    var vendors = await _venderRepository.FindByIds(quotations.Select(x => x.VendorId).ToList());
                    var vendorList = new List<VenderData>();
                    foreach (var v in purchase.Venders)
                    {
                        var vendor = new VenderData()
                        {
                            Id = v,
                            VenderName = vendors.FirstOrDefault(x => x.Id == v).Name,
                            VenderEmail = vendors.FirstOrDefault(x => x.Id == v).Email
                        };
                        vendorList.Add(vendor);
                    }
                    return new PurchaseRequestResponseDto
                    {
                        Id = result.Id,
                        PurchaseRequestName = result.Name,
                        Deadline = result.Deadline.ToString(),
                        Status = result.Status.ToString(),
                        Venders = vendorList,
                        Items = items
                    };
                }
                else
                {
                    throw new Exception("Purchase request can only be edited if status is in draft.");
                }
            }
            else
            {
                throw new Exception("Id has no value!");
            }
            
        }
        public async Task<PurchaseRequestResponseDto> AddPurchaseRequest(CreatePurchaseRequestDto purchaseRequest, string s3BucketFilePath, bool isDraft, bool isSent)
        {
            if (purchaseRequest.Items.Any(x =>
            {
                if (int.TryParse(x.UnitType, out int unitTypeValue))
                {
                    // Check if the parsed integer is defined in the UnitType enum
                    return !Enum.IsDefined(typeof(UnitType), unitTypeValue);
                }
                else
                {
                    return true;
                }
            }))
            {
                throw new Exception("Invalid Unit Type");
            }
            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var purchase = new Domain.Entities.PurchaseRequest
                {
                    Name = purchaseRequest.PurchaseRequestName,
                    Attachment = s3BucketFilePath,
                    IsDeleted = false,
                    CreatedBy = _httpContextProvider.GetCurrentUserId(),
                    Deadline = DateOnly.Parse(purchaseRequest.Deadline),
                    Status = isDraft == true ? PurchaseRequestStatus.SavedToDraft : isDraft == false ? PurchaseRequestStatus.SendForApproval : isSent == true ? PurchaseRequestStatus.RFQSentToVender : PurchaseRequestStatus.CancelPurchaseRequest
                };
                await _purchaseRequestRepository.Create(purchase);
                await _purchaseRequestRepository.SaveChanges();
                if (purchaseRequest.Items.Any())
                {
                    await _purchaseRequestItemService.BulkAdd(purchaseRequest.Items.Select(p => new AddPurchasRequestItemDTO
                    {
                        Description = p.Description,
                        UnitType = p.UnitType,
                        Quantity = p.Quantity,
                        PurchaseRquestId = purchase.Id,
                        EstimatedUnitCost = p.EstimatedUnitCost
                    }).ToList());
                }
                if (purchaseRequest.Approvers != null && purchaseRequest.Approvers.ToList().Any())
                {
                    foreach (var approver in purchaseRequest?.Approvers)
                    {
                        var purchaseRequestApprover = new Domain.Entities.PurchaseRequestApproval
                        {
                            Approver = approver.ApproverId,
                            PurchaseRequestId = purchase.Id,
                            Remarks = null,
                            Status = PurchaseRequestApproverStatus.SendForApproval
                        };
                        await _purchaseRequestApprovalRepository.Create(purchaseRequestApprover);
                    }
                    await _purchaseRequestApprovalRepository.SaveChanges();
                }
                if (purchaseRequest.Venders != null && purchaseRequest.Venders.ToList().Any())
                {
                    foreach (var vendor in purchaseRequest?.Venders)
                    {
                        var quotation = new Domain.Entities.Quotation
                        {
                            VendorId = vendor,
                            PurchaseRequestId = purchase.Id
                        };
                        await _quotationRepository.Create(quotation);
                    }
                    await _quotationRepository.SaveChanges();
                }
                var items = await _purchaseRequestItemService.GetPurchaseRequestItems(purchase.Id);
                var attachmentUrls = new List<string>();
                if (!string.IsNullOrEmpty(purchase.Attachment))
                {
                    var attachmentPaths = purchase.Attachment.Split("||");
                    foreach (var attachmentPath in attachmentPaths)
                    {
                        var url = await _awsService.GetDocumentUrl(attachmentPath.Trim());
                        attachmentUrls.Add(url);
                    }
                }
                var vendors = await _venderRepository.FindByIds(purchaseRequest.Venders.ToList());
                var vendorList = new List<VenderData>();
                foreach (var v in purchaseRequest.Venders)
                {
                    var vendor = new VenderData()
                    {
                        Id = v,
                        VenderName = vendors.FirstOrDefault(x => x.Id == v).Name,
                        VenderEmail = vendors.FirstOrDefault(x => x.Id == v).Email
                    };
                    vendorList.Add(vendor);
                }
                scope.Complete();
                
                return new PurchaseRequestResponseDto
                {
                    Id = purchase.Id,
                    PurchaseRequestName = purchase.Name,
                    Attachment = attachmentUrls,
                    Deadline = purchase.Deadline.ToString(),
                    Status = purchase.Status.ToString(),
                    Venders = vendorList,
                    Items = items
                };
            }
        }

        public async Task<PurchaseRequestResponseDto> SavePurchaseRequest(CreatePurchaseRequestDto purchaseRequest, string s3BucketFilePath)
        {
            if (purchaseRequest.Id.HasValue)
            {
                var editpurchaserequest = await EditPurchaseRequest(purchaseRequest, s3BucketFilePath, false);
                return editpurchaserequest;
            }
            else
            {
                var addpurchaserequest = AddPurchaseRequest(purchaseRequest, s3BucketFilePath, false, false);
                return addpurchaserequest.Result;
            }
        }
        public async Task<PurchaseRequestResponseDto> DraftPurchaseRequest(CreatePurchaseRequestDto purchaseRequest, string s3BucketFilePath)
        {
            if (purchaseRequest.Id.HasValue)
            {
                var editpurchaserequest = await EditPurchaseRequest(purchaseRequest, s3BucketFilePath, true);
                return editpurchaserequest;
            }
            else
            {
                var addpurchaserequest = AddPurchaseRequest(purchaseRequest, s3BucketFilePath, true, false);
                return addpurchaserequest.Result;
            }
        }
    }
}

