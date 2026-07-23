using AutoMapper;
using VertexERP.Common.Response;
using VertexERP.Domain.Repositories;
using VertexERP.Service.AwsService;
using VertexERP.Service.VenderProposal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.WebSockets;

namespace VertexERP.API.VenderProposal
{
    [ApiExplorerSettings(GroupName = "Procurement")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VenderProposalController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IVenderProposalService _venderProposalService;
        private readonly Serilog.ILogger _logger;
        private readonly IAwsService _awsService;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        public VenderProposalController(
            IMapper mapper,
            IVenderProposalService venderProposalService,
            Serilog.ILogger logger, IAwsService awsService, IPurchaseOrderRepository purchaseOrderRepository)
        {
            _mapper = mapper;
            _venderProposalService = venderProposalService;
            _logger = logger;
            _awsService = awsService;
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateVendorProposalRequest(VendorProposalRequest request)
        {
            try
            {
                var data = await _venderProposalService.Save(request);
                return Ok(new ApiResponse(data));
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while saving Vendor Proposals." } });
            }
        }

        [HttpGet("purchaseRequestId")]
        public async Task<IActionResult> GetByPurchaseRequestId(int purchaseRequestId)
        {
            var data = await _venderProposalService.GetByPurchaseRequestId(purchaseRequestId);
            return Ok(new ApiResponse(data));
        }
        [HttpPost("add-venderAttachment")]
        public async Task<IActionResult> UploadVenderAttachment(UploadVendorSendAttachmentDto request)
        {
            await _venderProposalService.AddVendorSentAttachmnet(request);
            return Ok(new ApiResponse() { Data = "Vendor Sent Attachment Uploaded Sucessfully!" });
        }
        [HttpPost("add-grn")]
        public async Task<IActionResult> AddGoodReceiptNote([FromForm]AddGoodReceiptNoteDto request)
        {
             var s3BucketFilepath = "GRN/" + Guid.NewGuid().ToString() + "_" + Path.GetFileName(request.ExportedAttachment.FileName);
             var uploadResponse = _awsService.UploadFileAsync(request.ExportedAttachment, s3BucketFilepath).Result;

            if (uploadResponse.Status != HttpStatusCode.OK)
                return StatusCode((int)uploadResponse.Status, uploadResponse.Message);
            var data = await _venderProposalService.AddGoodReceiptNote(request, s3BucketFilepath);
            return Ok(new ApiResponse(data));
        }
        [HttpGet("grnView")]
        public async Task<IActionResult> GetByPurchaseRequestIdGRNView([Required] int purchaseRequestId)
        {
            var grnAttachment = (await _purchaseOrderRepository.FindByCondition(x=> x.PurchaseRequestId == purchaseRequestId)).FirstOrDefault();
            var attachmentUrl = await _awsService.GetDocumentUrl(grnAttachment.Attachment.Trim());
            return Ok(new ApiResponse(attachmentUrl));
        }
        [HttpPut("edit")]
        public async Task<IActionResult> EditVendorProposalRequest(VendorProposalRequestEditDto request)
        {
            try
            {
                var result = await _venderProposalService.UpdateVendorProposalRequest(request);
                return Ok(new ApiResponse(result));
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.Error("Unauthorized Access", ex);
                return StatusCode(StatusCodes.Status403Forbidden, new ApiResponse { StatusCode = HttpStatusCode.Forbidden, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse { StatusCode = HttpStatusCode.InternalServerError, Errors = new List<string> { "Error while updating Vendor Proposal Request." } });
            }
        }
    }
}
