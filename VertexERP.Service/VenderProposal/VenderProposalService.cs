using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Service.AwsService;
using VertexERP.Service.EmailService;
using VertexERP.Service.PurchaseRequest;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using System.Transactions;

namespace VertexERP.Service.VenderProposal
{
    public class VenderProposalService : IVenderProposalService
    {
        private readonly IVendorProposalRepository _vendorProposalRepo;
        private readonly IQuotationRepository _quotationRepository;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IPurchaseRequestItemRepository _purchaseRequestItemRepo;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IAwsService _awsService;
        private readonly IAssetRepository _assetRepository;
        private readonly IVenderRepository _venderRepository;
        private readonly IEmailSender _emailSender;
        private readonly IPurchaseRequestRepository _purchaseRequestRepository;
        private readonly IVenderRepository _vendorRepository;
        private readonly IVendorProposalApproverRepository _vendorProposalApprovalRepository;
        public VenderProposalService(IVendorProposalRepository vendorProposalRepo,
            IHttpContextProvider httpContextProvider,
            IPurchaseRequestItemRepository purchaseRequestItemRepository,
            IQuotationRepository quotationRepository, IAwsService awsService, IPurchaseOrderRepository purchaseOrderRepository, IAssetRepository assetRepository,
            IVenderRepository venderRepository, IEmailSender emailSender, IPurchaseRequestRepository purchaseRequestRepository, IVenderRepository vendorRepository, IVendorProposalApproverRepository vendorProposalApprovalRepository)
        {
            _vendorProposalRepo = vendorProposalRepo;
            _httpContextProvider = httpContextProvider;
            _purchaseRequestItemRepo = purchaseRequestItemRepository;
            _quotationRepository = quotationRepository;
            _awsService = awsService;
            _purchaseOrderRepository = purchaseOrderRepository;
            _assetRepository = assetRepository;
            _venderRepository = venderRepository;
            _emailSender = emailSender;
            _purchaseRequestRepository = purchaseRequestRepository;
            _vendorRepository = vendorRepository;
            _vendorProposalApprovalRepository = vendorProposalApprovalRepository;
        }

        public async Task<VendorProposalRequest> Save(VendorProposalRequest request)
        {
            var statusPurchaseRequest = await _purchaseRequestRepository.GetById(request.PurchaseRequestId);
            foreach (var item in request.VendorProposalList)
            {
                var data = new VendorProposal()
                {
                    CreatedBy = _httpContextProvider.GetCurrentUserId(),
                    PurchaseRequestItemId = item.PurchaseRequestItemId,
                    VendorId = item.VendorId,
                    TaxPayerStatus = item.TaxPayerStatus,
                    Price = item.Price,
                    Tax = item.Tax,
                    Total = item.Total,
                    DateOfSubmission = DateOnly.Parse(item.DateOfSubmission)
                };
                await _vendorProposalRepo.Create(data);
            }
            await _vendorProposalRepo.SaveChanges();
            var purchaseOrder = new Domain.Entities.PurchaseOrder()
            {
                PurchaseRequestId = request.PurchaseRequestId,
                VendorId = request.SelectedVendorId,
                Remarks = request.SelectionReason
            };
            await _purchaseOrderRepository.Create(purchaseOrder);
            await _purchaseOrderRepository.SaveChanges();
            var selectedVendor = await _quotationRepository.FindByPurchaseRequestItemIdAndVendorId(request.PurchaseRequestId, request.SelectedVendorId);
            selectedVendor.IsApproved = true;
            await _quotationRepository.Update(selectedVendor);
            await _quotationRepository.SaveChanges();
            statusPurchaseRequest.Status = Domain.Enum.PurchaseRequestStatus.BIDSendForApproval;
            await _purchaseRequestRepository.Update(statusPurchaseRequest);
            await _purchaseRequestRepository.SaveChanges();
            return request;

        }

        public async Task<VendorProposalResponseDto> GetByPurchaseRequestId(int purchaseRequestId)
        {
            var statusPurchaseRequest = await _purchaseRequestRepository.GetById(purchaseRequestId);
            var items = (await _purchaseRequestItemRepo.FindByCondition(x => x.PurchaseRequestId == purchaseRequestId)).Select(x => x.Id).ToList();

            var vendorProposals = (await _vendorProposalRepo.FindByCondition(x => items.Contains(x.PurchaseRequestItemId))).ToList();

            var vendorProposalList = new List<VendorProposalDto>();

            foreach (var vp in vendorProposals)
            {
                var vendor = await _vendorRepository.GetById(vp.VendorId);
                var item = await _purchaseRequestItemRepo.GetById(vp.PurchaseRequestItemId);
                vendorProposalList.Add(new VendorProposalDto
                {
                    PurchaseRequestItemId = vp.PurchaseRequestItemId,
                    TaxPayerStatus = vp.TaxPayerStatus,
                    Price = vp.Price,
                    Tax = vp.Tax,
                    Total = vp.Total,
                    VendorId = vp.VendorId,
                    VendorName = vendor.Name,
                    PurchaseRequestName = item.Description,
                    DateOfSubmission = vp.DateOfSubmission.ToString()
                });
            }
            var vendorSendAttachmentDtos = new List<VendorAttachmentDto>();
            var vendorListDto = new List<VendorListDto>();
            var processedAttachmentPaths = new HashSet<string>();

            foreach (var data in vendorProposalList)
            {
                var attachments = await _quotationRepository.FindByCondition(x => x.PurchaseRequestId == purchaseRequestId && x.VendorId == data.VendorId);

                foreach (var attachment in attachments)
                {
                    var attachmentPaths = attachment.Attachment != null ? attachment.Attachment.Split("||") : null;
                    if (attachmentPaths != null)
                    {
                        foreach (var attachmentPath in attachmentPaths)
                        {
                            var trimmedAttachmentPath = attachmentPath.Trim();
                            if (!processedAttachmentPaths.Contains(trimmedAttachmentPath))
                            {
                                var attachmentSignedUrl = await _awsService.GetDocumentUrl(trimmedAttachmentPath);
                                vendorSendAttachmentDtos.Add(new VendorAttachmentDto
                                {
                                    VendorId = data.VendorId,
                                    PurchaseRequestId = purchaseRequestId,
                                    Attachment = attachmentSignedUrl,
                                });
                                processedAttachmentPaths.Add(trimmedAttachmentPath);
                            }
                        }
                    }
                }
            }

            var selectedVendor = await _purchaseOrderRepository.FindByCondition(x => x.PurchaseRequestId == purchaseRequestId);
            var vendors = await _quotationRepository.FindByCondition(x => x.PurchaseRequestId == purchaseRequestId);
            foreach (var vendor in vendors)
            {
                var vendorName = await _vendorRepository.GetById(vendor.VendorId);
                vendorListDto.Add(new VendorListDto
                {
                    VendorId = vendor.VendorId,
                    VendorName = vendorName.Name
                });
            }
            var vendorDetail = await _venderRepository.FindByCondition(x => x.Id == selectedVendor.FirstOrDefault().VendorId);
            var response = new VendorProposalResponseDto
            {
                PurchaseRequestId = purchaseRequestId,
                SelectedVendorId = selectedVendor.FirstOrDefault()?.VendorId ?? 0,
                SelectedVendorName = vendorDetail.FirstOrDefault().Name,
                SelectionReason = selectedVendor.FirstOrDefault()?.Remarks,
                VendorProposalList = vendorProposalList,
                VendorSendAttachments = vendorSendAttachmentDtos,
                VendorList = vendorListDto,
                Status = statusPurchaseRequest.Status.ToString()
            };

            return response;
        }

        public async Task<string> AddVendorSentAttachmnet(UploadVendorSendAttachmentDto request)
        {
            //Vendor send attachent save in Quotation table
            var existingQuotation = await _quotationRepository.FindByPurchaseRequestItemIdAndVendorId(request.PurchaseRequestId, request.VendorId);
            var s3BucketFilepath = "Quotation/" + Guid.NewGuid().ToString() + "_" + Path.GetFileName(request.Attachment.FileName);
            var uploadResponse = _awsService.UploadFileAsync(request.Attachment, s3BucketFilepath).Result;
            if (existingQuotation != null)
            {
                existingQuotation.Attachment = s3BucketFilepath;
                await _quotationRepository.Update(existingQuotation);
                await _quotationRepository.SaveChanges();
            }
            else
            {
                throw new Exception("Not found!");
            }
            return "Attachment Uploaded!";
        }
        public async Task<AddGoodReceiptNoteDto> AddGoodReceiptNote(AddGoodReceiptNoteDto request, string s3BucketFilepath)
        {
            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var goodReceipts = await _purchaseOrderRepository.FindByCondition(x => x.PurchaseRequestId == request.PurchaseRequestId && x.VendorId == request.SelectedVendorId);

                var goodReceipt = goodReceipts.FirstOrDefault();
                if (goodReceipt == null)
                {
                    throw new ValidationException("No matching purchase order found.");
                }
                goodReceipt.Attachment = s3BucketFilepath;
                await _purchaseOrderRepository.Update(goodReceipt);
                await _purchaseOrderRepository.SaveChanges();

                //Adding items to asset if not present 
                var receivedItems = new List<OrderedItems>();

                foreach (var data in request.ReceivedItems)
                {
                    Domain.Entities.Asset asset = null;

                    if (data.AssetId.HasValue)
                    {
                        asset = await _assetRepository.GetById(data.AssetId.Value);
                    }

                    var purchaseRequestItem = await _purchaseRequestItemRepo.GetById(data.PurchaseRequestItemId);
                    purchaseRequestItem.Remarks = data.Remarks;
                    await _purchaseRequestItemRepo.Update(purchaseRequestItem);
                    if (asset != null)
                    {
                        asset.Quantity += purchaseRequestItem.Quantity;
                        await _assetRepository.Update(asset);
                    }
                    else
                    {
                        var assetUnitType = Enum.Parse(typeof(UnitType), purchaseRequestItem.UnitType);
                        var vender = await _venderRepository.GetById(request.SelectedVendorId);
                        var newAsset = new Domain.Entities.Asset()
                        {
                            Name = purchaseRequestItem.Description,
                            Description = purchaseRequestItem.Description,
                            Quantity = purchaseRequestItem.Quantity,
                            Type = AssetType.Fix,
                            UnitType = (UnitType)assetUnitType,
                            CountryCode = vender.CountryCode,
                            AlternateContactNumber = vender.AlternateContactNumber,
                            Supplier = vender.Name,
                            SupplierContactPerson = vender.ContactPerson,
                            SupplierEmail =vender.Email,
                            SupplierAddress = vender.Address,
                            SupplierContactPersonNumber = vender.ContactPersonNumber
                        };
                        await _assetRepository.Create(newAsset);
                    }
                    await _assetRepository.SaveChanges();
                    receivedItems.Add(data);
                }
                await _purchaseRequestItemRepo.SaveChanges();
                var response = new AddGoodReceiptNoteDto
                {
                    PurchaseRequestId = goodReceipt.PurchaseRequestId,
                    SelectedVendorId = goodReceipt.VendorId,
                    ReceivedItems = receivedItems
                };
                var purchaseRequest = await _purchaseRequestRepository.GetById(request.PurchaseRequestId);
                purchaseRequest.Status = Domain.Enum.PurchaseRequestStatus.GRNSent;
                await _purchaseRequestRepository.Update(purchaseRequest);
                await _purchaseRequestRepository.SaveChanges();
                scope.Complete();
                return response;
            }
        }
        public async Task<VendorProposalRequestEditDto> UpdateVendorProposalRequest(VendorProposalRequestEditDto request)
        {
            var purchaseRequest = await _purchaseRequestRepository.GetById(request.PurchaseRequestId);
            if (purchaseRequest.Status == PurchaseRequestStatus.BIDRejected)
            {
                var userId = _httpContextProvider.GetCurrentUserId();
                if (purchaseRequest.CreatedBy != userId)
                {
                    throw new UnauthorizedAccessException("You do not have permission to edit this request.");
                }

                var purchaseOrder = await _purchaseOrderRepository.GetByPurchaseRequestId(request.PurchaseRequestId);
                if (purchaseOrder != null)
                {
                    purchaseOrder.VendorId = request.SelectedVendorId;
                    purchaseOrder.Remarks = request.SelectionReason;

                    await _purchaseOrderRepository.Update(purchaseOrder);
                    await _purchaseOrderRepository.SaveChanges();
                }
                var quotations = await _quotationRepository.GetByPurchaseRequestId(request.PurchaseRequestId);
                foreach (var quotation in quotations)
                {
                    quotation.IsApproved = (quotation.VendorId == request.SelectedVendorId);
                    await _quotationRepository.Update(quotation);
                }
                await _quotationRepository.SaveChanges();
                purchaseRequest.Status = Domain.Enum.PurchaseRequestStatus.BIDSendForApproval;
                await _purchaseRequestRepository.Update(purchaseRequest);
                await _purchaseRequestRepository.SaveChanges();
                var vendorProposalApproval = await _vendorProposalApprovalRepository.GetByPurchaseRequestId(request.PurchaseRequestId);
                vendorProposalApproval.Status = Domain.Enum.VendorProposalApproverStatus.BIDSendForApproval;
                await _vendorProposalApprovalRepository.Update(vendorProposalApproval);
                await _vendorProposalApprovalRepository.SaveChanges();
                return request;
            }
            else
            {
                throw new Exception("BID request can only be edited if status is in rejection.");
            }
        }

    }
}
