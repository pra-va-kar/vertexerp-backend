using AutoMapper;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;
using VertexERP.Service.AwsService;
using VertexERP.Service.PurchaseRequest;
using VertexERP.Service.Quotation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace VertexERP.API.QuotationController
{
    [ApiExplorerSettings(GroupName = "Procurement")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class QuotationController : ControllerBase
    {
        private readonly IQuotationService _quotationService;
        private readonly IMapper _mapper;
        private readonly IAwsService _awsService;
        public QuotationController(IQuotationService quotationService, IMapper mapper, IAwsService awsService)
        {
            _quotationService = quotationService;
            _mapper = mapper;
            _awsService = awsService;
        }
        [HttpGet("purchase-id")]
        public async Task<IActionResult> GetByPurchaseId([Required]int purchaseRequestId,[FromQuery] BaseFilter filter)
        {
            var paginatedQuotation = await _quotationService.GetQuotationByPurchaseRequestId(purchaseRequestId, filter);
            var response = _mapper.Map<List<Domain.Entities.Quotation>>(paginatedQuotation.Items);
            return Ok(new ApiResponse() { Data = new PagedList<Domain.Entities.Quotation>(response, paginatedQuotation.TotalCount, paginatedQuotation.CurrentPage, paginatedQuotation.PageSize)});
        }
        [HttpPost("vendor-attachment")]
        public async Task<IActionResult> UploadVendorAttachment([FromForm] int quotationId , IFormFile vendorAttachment, string remarks)
        {
            if (Path.GetExtension(vendorAttachment.FileName) != ".pdf")
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "You can only upload pdf file!" } });
            var response = await _quotationService.UploadVendorAttachment(quotationId, vendorAttachment, remarks);
            return Ok(new ApiResponse
            {
                Data = _mapper.Map<UploadVendorAttachmentResponseDto>(response)
            });
        }
    }
}
