using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.AwsService;
using VertexERP.Service.PurchaseRequest;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace VertexERP.Service.Quotation
{
    public class QuotationService : IQuotationService
    {
        private readonly IQuotationRepository _quotationRepository;
        private readonly IPurchaseRequestRepository _purchaseRequestRepository;
        private readonly IAwsService _awsService;
        public QuotationService(IQuotationRepository quotationRepository, IAwsService awsService, IPurchaseRequestRepository purchaseRequestRepository) 
        {
            _quotationRepository = quotationRepository;
            _awsService = awsService;
            _purchaseRequestRepository = purchaseRequestRepository;
        }
        public async Task<PagedList<Domain.Entities.Quotation>> GetQuotationByPurchaseRequestId([Required] int purchaseRequestId, BaseFilter filter)
        {
            var quotation = await _quotationRepository.FindByCondition(x=> x.PurchaseRequestId == purchaseRequestId);
            
            var pagination = quotation.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize).OrderByDescending(x => x.Id).ToList();
            var responseDtoList = new List<Domain.Entities.Quotation>();
            foreach (var p in pagination)
            {
                var attachmentUrl = string.IsNullOrWhiteSpace(p.Attachment) ? null : await _awsService.GetDocumentUrl(p.Attachment);
                responseDtoList.Add(new Domain.Entities.Quotation
                {
                    Id = p.Id,
                    VendorId = p.VendorId,
                    Attachment = attachmentUrl,
                    IsApproved = p.IsApproved,
                    PurchaseRequestId = purchaseRequestId,
                    Remarks = p.Remarks
                });
            }
            return new PagedList<Domain.Entities.Quotation>(responseDtoList, pagination.Count(), filter.PageNumber, filter.PageSize);
        }
        public async Task<UploadVendorAttachmentResponseDto> UploadVendorAttachment(int quotationId, IFormFile vendorAttachment, string remarks)
        {
            var quotation = await _quotationRepository.GetById(quotationId);
            var purchaseRequestDetails = await _purchaseRequestRepository.GetById(quotation.PurchaseRequestId);
            var s3BucketFilePath = "Quotation/"+ purchaseRequestDetails.Name + "/" + Guid.NewGuid().ToString() + "_" + Path.GetFileName(vendorAttachment.FileName);
            var uploadResponse = _awsService.UploadFileAsync(vendorAttachment, s3BucketFilePath).Result;

            if (uploadResponse.Status != HttpStatusCode.OK)
                throw new Exception(uploadResponse.Message);
            quotation.Attachment = s3BucketFilePath;
            quotation.Remarks = remarks;
            await _quotationRepository.Update(quotation);
            await _quotationRepository.SaveChanges();
            return new UploadVendorAttachmentResponseDto 
            {
                QuotationId = quotation.Id,
                VendorAttachment = await _awsService.GetDocumentUrl(s3BucketFilePath)
            };
        }
    }
}
