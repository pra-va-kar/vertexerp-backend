using AutoMapper;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.AwsService;
using VertexERP.Service.EmailService;
using VertexERP.Service.PurchaseRequest;
using VertexERP.Service.PurchaseRequestItem;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using SelectPdf;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text;
using VertexERP.Domain.Enum;

namespace VertexERP.API.PurchaseRequest
{
    [ApiExplorerSettings(GroupName = "Procurement")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "SuperAdmin, Admin, Manager")]
    public class PurchaseRequestController : ControllerBase
    {
        private readonly IPurchaseRequestService _purchaseRequestService;
        private readonly IMapper _mapper;
        private readonly IAwsService _awsService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHostEnvironment _hostingEnvironment;
        private readonly IHttpContextProvider _httpContextProvider;
        TimeZoneInfo nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
        private readonly IPurchaseRequestRepository _purchaseRequestRepository;
        private readonly IQuotationRepository _quotationRepository;
        private readonly IVenderRepository _venderRepository;
        private readonly IEmailSender _emailSender;
        private readonly EmailConfiguration _emailConfig;
        private readonly IPurchaseRequestApprovalRepository _purchaseRequestApprovalRepository;
        private readonly IPurchaseRequestItemRepository _purchaseRequestItemRepository;
        private readonly IVendorProposalRepository _vendorProposalRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IConfiguration _configuration;
        public PurchaseRequestController(IPurchaseRequestService purchaseRequestService,
            IMapper mapper, IAwsService awsService, UserManager<ApplicationUser> userManager,
            IHostEnvironment hostEnvironment, IHttpContextProvider httpContextProvider,
            IPurchaseRequestRepository purchaseRequestRepository,
            IQuotationRepository quotationRepository, IVenderRepository venderRepository,
            IEmailSender emailSender, EmailConfiguration emailConfig,
            IPurchaseRequestApprovalRepository purchaseRequestApprovalRepository,
            IPurchaseRequestItemRepository purchaseRequestItemRepository, IVendorProposalRepository vendorProposalRepository,
            IPurchaseOrderRepository purchaseOrderRepository, IConfiguration configuration)
        {
            _purchaseRequestService = purchaseRequestService;
            _mapper = mapper;
            _awsService = awsService;
            _userManager = userManager;
            _hostingEnvironment = hostEnvironment;
            _httpContextProvider = httpContextProvider;
            _purchaseRequestRepository = purchaseRequestRepository;
            _quotationRepository = quotationRepository;
            _venderRepository = venderRepository;
            _emailSender = emailSender;
            _emailConfig = emailConfig;
            _purchaseRequestApprovalRepository = purchaseRequestApprovalRepository;
            _purchaseRequestItemRepository = purchaseRequestItemRepository;
            _vendorProposalRepository = vendorProposalRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _configuration = configuration;
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var paginatedPurchase = await _purchaseRequestService.GetPurchaseRequest(filter, false);
            var purchase = _mapper.Map<List<PurchaseRequestResponseDto>>(paginatedPurchase.Items);
            return Ok(new ApiResponse() { Data = new PagedList<PurchaseRequestResponseDto>(purchase, paginatedPurchase.TotalCount, paginatedPurchase.CurrentPage, paginatedPurchase.PageSize) });
        }
        [HttpGet("all-bid")]
        public async Task<IActionResult> GetAllForBID([FromQuery] BaseFilter filter)
        {
            var paginatedPurchase = await _purchaseRequestService.GetPurchaseRequest(filter, true);
            var purchase = _mapper.Map<List<PurchaseRequestResponseDto>>(paginatedPurchase.Items);
            return Ok(new ApiResponse() { Data = new PagedList<PurchaseRequestResponseDto>(purchase, paginatedPurchase.TotalCount, paginatedPurchase.CurrentPage, paginatedPurchase.PageSize) });
        }
        [HttpGet("id")]
        public async Task<IActionResult> GetById([Required] int id)
        {
            try
            {
                var purchase = await _purchaseRequestService.GetPurchaseRequestById(id);
                return Ok(new ApiResponse() { Data = purchase });
            }
            catch (Exception ex)
            {
                var errors = new List<string> { ex.Message };
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
            }
        }
        [HttpPost("draft")]
        public async Task<IActionResult> CreatePurchaseRequest([FromForm] CreatePurchaseRequestDto purchaseRequest)
        {
            try
            {
                var errors = new List<string>();
                await Validate(purchaseRequest, errors);
                if (errors.Count > 0) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
                if (purchaseRequest.Id.HasValue)
                {
                    var p = await _purchaseRequestRepository.GetById(purchaseRequest.Id.Value);
                    if (p != null)
                    {
                        await _awsService.DeleteFileAsync(p.Attachment);
                    }
                }
                var s3BucketFilePaths = new List<string>();
                if (purchaseRequest.Attachment != null && purchaseRequest.Attachment.Count > 0)
                {
                    foreach (var attachment in purchaseRequest.Attachment)
                    {
                        var s3BucketFilepath = "Procurement/" + Guid.NewGuid().ToString() + "_" + Path.GetFileName(attachment.FileName);
                        var uploadResponse = _awsService.UploadFileAsync(attachment, s3BucketFilepath).Result;

                        if (uploadResponse.Status != HttpStatusCode.OK)
                            return StatusCode((int)uploadResponse.Status, uploadResponse.Message);

                        s3BucketFilePaths.Add(s3BucketFilepath);
                    }
                }
                if (purchaseRequest.ExportedAttachment != null)
                {
                    var s3BucketFilepath = "Procurement/" + Guid.NewGuid().ToString() + "_" + Path.GetFileName(purchaseRequest.ExportedAttachment.FileName);
                    var uploadResponse = _awsService.UploadFileAsync(purchaseRequest.ExportedAttachment, s3BucketFilepath).Result;

                    if (uploadResponse.Status != HttpStatusCode.OK)
                        return StatusCode((int)uploadResponse.Status, uploadResponse.Message);

                    s3BucketFilePaths.Add(s3BucketFilepath);
                }
                var s3BucketFilePath = s3BucketFilePaths.Count > 0 ? string.Join("||", s3BucketFilePaths) : string.Empty;
                var response = await _purchaseRequestService.DraftPurchaseRequest(purchaseRequest, s3BucketFilePath);
                return Ok(new ApiResponse
                {
                    Data = _mapper.Map<PurchaseRequestResponseDto>(response)
                });
            }
            catch (Exception ex)
            {
                var errors = new List<string> { ex.Message };
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
            }

        }
        [HttpPost("save")]
        public async Task<IActionResult> SavePurchaseRequest([FromForm] CreatePurchaseRequestDto purchaseRequest)
        {
            try
            {
                var errors = new List<string>();
                await Validate(purchaseRequest, errors);
                if (errors.Count > 0) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
                if (purchaseRequest.Venders == null || purchaseRequest.Venders.Count == 0)
                {
                    return StatusCode((int)HttpStatusCode.BadRequest, new ApiResponse { Errors = new List<string> { "Vendors list cannot be null or empty." } });
                }
                if (purchaseRequest.Id.HasValue)
                {
                    var p = await _purchaseRequestRepository.GetById(purchaseRequest.Id.Value);
                    if (p != null)
                    {
                        await _awsService.DeleteFileAsync(p.Attachment);
                    }
                }
                var s3BucketFilePaths = new List<string>();
                if (purchaseRequest.Attachment != null && purchaseRequest.Attachment.Count > 0)
                {
                    foreach (var attachment in purchaseRequest.Attachment)
                    {
                        var s3BucketFilepath = "Procurement/" + Guid.NewGuid().ToString() + "_" + Path.GetFileName(attachment.FileName);
                        var uploadResponse = _awsService.UploadFileAsync(attachment, s3BucketFilepath).Result;

                        if (uploadResponse.Status != HttpStatusCode.OK)
                            return StatusCode((int)uploadResponse.Status, uploadResponse.Message);

                        s3BucketFilePaths.Add(s3BucketFilepath);
                    }
                }
                if (purchaseRequest.ExportedAttachment != null)
                {
                    var s3BucketFilepath = "Procurement/" + Guid.NewGuid().ToString() + "_" + Path.GetFileName(purchaseRequest.ExportedAttachment.FileName);
                    var uploadResponse = _awsService.UploadFileAsync(purchaseRequest.ExportedAttachment, s3BucketFilepath).Result;

                    if (uploadResponse.Status != HttpStatusCode.OK)
                        return StatusCode((int)uploadResponse.Status, uploadResponse.Message);

                    s3BucketFilePaths.Add(s3BucketFilepath);
                }
                var s3BucketFilePath = s3BucketFilePaths.Count > 0 ? string.Join("||", s3BucketFilePaths) : string.Empty;
                var response = await _purchaseRequestService.SavePurchaseRequest(purchaseRequest, s3BucketFilePath);

                var approverEmails = new List<string>();
                foreach (var approverId in purchaseRequest.Approvers)
                {
                    var approver = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == approverId.ApproverId);
                    if (approver != null)
                    {
                        approverEmails.Add(approver.Email);
                    }
                }
                if (approverEmails.Any())
                {
                    await SendPurchaseRequestEmail(approverEmails, purchaseRequest.ExportedAttachment);
                }
                return Ok(new ApiResponse
                {
                    Data = _mapper.Map<PurchaseRequestResponseDto>(response)
                });
            }
            catch (Exception ex)
            {
                var errors = new List<string> { ex.Message };
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
            }

        }
        [HttpPost("email-send")]
        public async Task<IActionResult> SendEmailPurchaseRequest(int purchaseRequestId)
        {
            var purchaseRequest = await _purchaseRequestRepository.GetById(purchaseRequestId);
            var attachmentUrls = new List<string>();

            var attachments = new List<IFormFile>();
            if (!string.IsNullOrWhiteSpace(purchaseRequest.Attachment))
            {
                var attachmentPaths = purchaseRequest.Attachment.Split("||");
                foreach (var attachmentPath in attachmentPaths)
                {
                    try
                    {
                        var attachmentUrl = await _awsService.GetDocumentUrl(attachmentPath.Trim());

                        using (var client = new HttpClient())
                        using (var response = await client.GetAsync(attachmentUrl))
                        {
                            if (response.IsSuccessStatusCode)
                            {
                                var content = await response.Content.ReadAsByteArrayAsync();
                                var fileName = Path.GetFileName(attachmentPath);
                                var file = new FormFile(new MemoryStream(content), 0, content.Length, null, fileName);

                                attachments.Add(file);
                            }
                            else
                            {
                                throw new Exception($"Failed to download file from URL: {attachmentUrl}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Failed to get document URL for attachment: {attachmentPath}", ex);
                    }
                }
            }

            var userId = _httpContextProvider.GetCurrentUserId();
            var userDetails = await _userManager.FindByIdAsync(userId);
            var quotations = await _quotationRepository.FindByCondition(x => x.PurchaseRequestId == purchaseRequestId);
            var vendors = await _venderRepository.FindByIds(quotations.Select(x => x.VendorId).ToList());
            var emails = vendors.Select(x => x.Email).ToList();
            var message = new Message(
                emails,
                "Request for Quotation from Cricket Association of Nepal (CAN)",
                $"Dear Vendor,<br> <br> Cricket Association of Nepal (CAN) is seeking eligible suppliers to provide the best price quotation. The details of the required goods are listed in the attached document.<br> <br>Kindly send your quotation to procurement@cricketnepal.org.np by {purchaseRequest.Deadline}.<br> <br>Thank you for your prompt attention to this request.<br> <br>Best regards,<br>{userDetails.FullName}<br>Cricket Association of Nepal (CAN)",
                attachments
            );
            var emailMessage = _emailSender.BuildEmail(message);
            emailMessage.From.Add(new MailboxAddress("Procurement", _emailConfig.From));
            await _emailSender.SendTemplatedEmailAsync(emailMessage);
            purchaseRequest.Status = Domain.Enum.PurchaseRequestStatus.RFQSentToVender;
            await _purchaseRequestRepository.Update(purchaseRequest);
            await _purchaseRequestRepository.SaveChanges();
            return Ok(new ApiResponse
            {
                Data = "Email has been sent successfully."
            });
        }

        [HttpDelete]
        public async Task<IActionResult> DeletePurchaseRequest(int id)
        {
            try
            {
                await _purchaseRequestService.DeletePurchaseRequest(id);
                return Ok(new ApiResponse() { Data = id });
            }
            catch (Exception ex)
            {
                var errors = new List<string> { ex.Message };
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
            }
        }

        private async Task Validate(CreatePurchaseRequestDto purchaseRequest, List<string> errors)
        {
            DateTime nepalTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone);
            DateOnly currentDateInNepal = DateOnly.FromDateTime(nepalTime.Date);
            try
            {
                DateOnly deadlineDate = DateOnly.Parse(purchaseRequest.Deadline);

                if (deadlineDate <= currentDateInNepal)
                {
                    errors.Add("Deadline date cannot be past and present date.");
                }
                if(purchaseRequest.Approvers != null)
                {
                    foreach(var data  in purchaseRequest.Approvers)
                    {
                        if(data.ApproverId == _httpContextProvider.GetCurrentUserId())
                        {
                            errors.Add("You cannot add yourself as approver for your own purchase request");
                        }
                    }
                }
            }
            catch (FormatException)
            {
                errors.Add("Invalid Deadline date, Required Format is: mm/dd/yyyy");
            }
            if (purchaseRequest.Attachment != null && purchaseRequest.Attachment.Count > 0)
            {
                foreach (var attachment in purchaseRequest.Attachment)
                {
                    if (Path.GetExtension(attachment.FileName)?.ToLower() != ".pdf")
                    {
                        errors.Add("You can only upload pdf files!");
                    }
                }
            }
        }
        [HttpPost]
        [Route("exportPdf")]
        public async Task<IActionResult> ExportPdf(int purchaseRequestId)
        {
            var purchaseRequestResponse = await _purchaseRequestService.GetPurchaseRequestById(purchaseRequestId);
            if (purchaseRequestResponse == null)
            {
                return BadRequest("Item not found.");
                throw new Exception();
            }
            var purchaseRequestItems = purchaseRequestResponse.Items;
            if (purchaseRequestItems == null || !purchaseRequestItems.Any())
            {
                return BadRequest("No items found for the given purchase request.");
                throw new Exception();
            }
            var itemList = new List<Item>();
            foreach (var data in purchaseRequestItems)
            {
                string unitType = "-";
                if (Enum.TryParse(typeof(UnitType), data.UnitType.ToString(), out var parsedUnitType))
                {
                    unitType = ((UnitType)parsedUnitType).ToString();
                }
                var itemData = new Item
                {
                    Description = data.Description,
                    Quantity = data.Quantity,
                    UnitType = unitType,
                };
                itemList.Add(itemData);
            }
            var deadlineDate = purchaseRequestResponse.Deadline.ToString();
            var Data = await _purchaseRequestApprovalRepository.FindByCondition(x => x.PurchaseRequestId == purchaseRequestId && x.Status == Domain.Enum.PurchaseRequestApproverStatus.Approved);
            var reviewerDetail = await _purchaseRequestApprovalRepository.FindByCondition(x => x.PurchaseRequestId == purchaseRequestId && x.Status == Domain.Enum.PurchaseRequestApproverStatus.ApprovedAndForwarded);
            var reviewerData = reviewerDetail.FirstOrDefault();
            var reviewer = reviewerData?.Approver.ToString();
            var reviewedData = _userManager.Users.FirstOrDefault(x => x.Id == reviewer);
            var reivewedDate = reviewerData?.CreatedOn;
            var reviewerName = reviewedData?.FullName;
            var reviewerRole = reviewedData?.Designation;
            var approverData = Data.FirstOrDefault();
            var approver = approverData?.Approver.ToString();
            var approvedDate = approverData?.CreatedOn;
            var approverDetail = _userManager.Users.FirstOrDefault(x => x.Id == approver);
            var approverName = approverDetail?.FullName;
            var approverRole = approverDetail?.Designation;
            var htmlContent = GeneratePDF(itemList, deadlineDate,reviewerName,reviewerRole,reivewedDate, approverName, approverRole, approvedDate);

            var imagePath = Path.Combine(_hostingEnvironment.ContentRootPath, "wwwroot", "Image", "canlogo.png");
            if (System.IO.File.Exists(imagePath))
            {
                var imageBytes = System.IO.File.ReadAllBytes(imagePath);
                var imageBase64 = Convert.ToBase64String(imageBytes);
                var logoDataUrl = $"data:image/png;base64,{imageBase64}";
                htmlContent = htmlContent.Replace("cid:logo", logoDataUrl);
            }

            HtmlToPdf converter = new HtmlToPdf();

            converter.Options.PdfPageSize = PdfPageSize.A4;
            converter.Options.MarginTop = 20;
            converter.Options.MarginBottom = 20;
            converter.Options.MarginLeft = 20;
            converter.Options.MarginRight = 20;
            converter.Options.DisplayFooter = true;
            converter.Footer.DisplayOnFirstPage = true;
            converter.Footer.DisplayOnOddPages = true;
            converter.Footer.DisplayOnEvenPages = true;
            converter.Footer.Height = 40;

            PdfTextSection footerText1 = new PdfTextSection(0, 0, "This is a system-generated report and does not require a signature.", new System.Drawing.Font("Arial", 8));
            footerText1.HorizontalAlign = PdfTextHorizontalAlign.Center;
            converter.Footer.Add(footerText1);

            PdfTextSection footerText2 = new PdfTextSection(0, 15, "© Cricket Association of Nepal | Mulpani-6, Kathmandu | Email: info@cricketnepal.org.np", new System.Drawing.Font("Arial", 8));
            footerText2.HorizontalAlign = PdfTextHorizontalAlign.Center;
            converter.Footer.Add(footerText2);

            PdfDocument doc = converter.ConvertHtmlString(htmlContent);

            byte[] pdfBytes;
            using (var ms = new MemoryStream())
            {
                doc.Save(ms);
                pdfBytes = ms.ToArray();
            }
            doc.Close();

            string fileName = "Procurement.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }

        private string GeneratePDF(List<Item> items, string deadlineDate,string reviewerName, string reviewerRole, DateTime? reviewedDate, string approverName, string approverRole, DateTime? approvedDate)
        {
            var currentUserDetails = _userManager.Users.FirstOrDefault(x => x.Id == _httpContextProvider.GetCurrentUserId());
            DateTime nepalTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone);
            DateOnly currentDateInNepal = DateOnly.FromDateTime(nepalTime.Date);
            string templatePath = Path.Combine(_hostingEnvironment.ContentRootPath, "HtmlTemplate", "RFQtemplate.cshtml");
            string template = System.IO.File.ReadAllText(templatePath);
            int serialNumber = 1;
            var tableRows = new StringBuilder();
            foreach (var data in items)
            {
                tableRows.Append("<tr>")
                         .Append(AddTableData(serialNumber.ToString()))
                         .Append(AddTableData(data.Description))
                         .Append(AddTableData(data.UnitType))
                         .Append(AddTableData(data.Quantity.ToString()))
                         .Append("</tr>");
                serialNumber++;
            }
            string htmlContent = template.Replace("{{Date}}", deadlineDate)
                                         .Replace("{{TableRows}}", tableRows.ToString())
                                         .Replace("{{User}}", currentUserDetails.FullName)
                                         .Replace("{{Role}}", currentUserDetails.Designation)
                                         .Replace("{{RequestDate}}", currentDateInNepal.ToString());
            if (approverName != null && approverRole != null && approvedDate != null)
            {
                htmlContent = htmlContent.Replace("{{Approver}}", approverName)
                                         .Replace("{{ApproverRole}}", approverRole)
                                         .Replace("{{ApprovedDate}}", approvedDate.Value.ToString("MM-dd-yyyy"));
            }
            else
            {
                htmlContent = htmlContent.Replace("{{Approver}}", "")
                                         .Replace("{{ApproverRole}}", "")
                                         .Replace("{{ApprovedDate}}", "");
            }
            if (reviewerName != null && reviewerRole != null && reviewedDate != null)
            {
                htmlContent = htmlContent.Replace("{{ReviewerSection}}", @"
                <div class=""signature-block"">
                    <h4>Reviewer</h4>
                    <div style=""display: flex; gap: 20px;"">
                        <div>
                            <p>Name :</p>
                            <p>Designation :</p>
                            <p>Requested Date :</p>
                        </div>
                        <div>
                            <p>{{Reviewer}}</p>
                            <p>{{ReviewerRole}}</p>
                            <p>&nbsp;{{ReviewedDate}}</p>
                        </div>
                    </div>
                </div> ")
            .Replace("{{Reviewer}}", reviewerName)
            .Replace("{{ReviewerRole}}", reviewerRole)
            .Replace("{{ReviewedDate}}", reviewedDate.Value.ToString("MM-dd-yyyy"));
            }
            else
            {
                htmlContent = htmlContent.Replace("{{ReviewerSection}}", "");
            }
            return htmlContent;
        }

        private string AddTableData(string cellText)
        {
            return $"<td>{cellText}</td>";
        }

        [HttpPost]
        [Route("composeRFQ")]
        public async Task<IActionResult> ExportPdf([FromBody] Service.PurchaseRequest.PurchaseRequest purchaseRequest)
        {
            if (purchaseRequest == null || purchaseRequest.Item == null || !purchaseRequest.Item.Any())
            {
                return BadRequest("Invalid purchase request or no items provided.");
            }
            string[] dateFormats = { "MM-dd-yyyy", "MM/dd/yyyy" };
            if (!DateTime.TryParseExact(purchaseRequest.Deadline, dateFormats, null, System.Globalization.DateTimeStyles.None, out var deadline))
            {
                return BadRequest("Invalid deadline format. Please use 'MM-dd-yyyy', 'MM/dd/yyyy'.");
            }
            var deadlineDateOnly = DateOnly.FromDateTime(deadline);
            var itemList = new List<Item>();
            foreach (var data in purchaseRequest.Item)
            {
                string unitType = "-";
                if (Enum.TryParse(typeof(UnitType), data.UnitType.ToString(), out var parsedUnitType))
                {
                    unitType = ((UnitType)parsedUnitType).ToString();
                }
                var itemData = new Item
                {
                    Description = data.Description,
                    Quantity = data.Quantity,
                    UnitType = unitType
                };
                itemList.Add(itemData);
            }

            var htmlContent = GenerateHtmlContent(itemList, deadlineDateOnly);

            var imagePath = Path.Combine(_hostingEnvironment.ContentRootPath, "wwwroot", "Image", "canlogo.png");
            if (System.IO.File.Exists(imagePath))
            {
                var imageBytes = System.IO.File.ReadAllBytes(imagePath);
                var imageBase64 = Convert.ToBase64String(imageBytes);
                var logoDataUrl = $"data:image/png;base64,{imageBase64}";
                htmlContent = htmlContent.Replace("cid:logo", logoDataUrl);
            }

            HtmlToPdf converter = new HtmlToPdf();

            converter.Options.PdfPageSize = PdfPageSize.A4;
            converter.Options.MarginTop = 20;
            converter.Options.MarginBottom = 20;
            converter.Options.MarginLeft = 20;
            converter.Options.MarginRight = 20;
            converter.Options.DisplayFooter = true;
            converter.Footer.DisplayOnFirstPage = true;
            converter.Footer.DisplayOnOddPages = true;
            converter.Footer.DisplayOnEvenPages = true;
            converter.Footer.Height = 40;

            PdfTextSection footerText1 = new PdfTextSection(0, 0, "This is a system-generated report and does not require a signature.", new System.Drawing.Font("Arial", 8));
            footerText1.HorizontalAlign = PdfTextHorizontalAlign.Center;
            converter.Footer.Add(footerText1);

            PdfTextSection footerText2 = new PdfTextSection(0, 15, "© Cricket Association of Nepal | Mulpani-6, Kathmandu | Email: info@cricketnepal.org.np", new System.Drawing.Font("Arial", 8));
            footerText2.HorizontalAlign = PdfTextHorizontalAlign.Center;
            converter.Footer.Add(footerText2);

            SelectPdf.PdfDocument doc = converter.ConvertHtmlString(htmlContent);

            byte[] pdfBytes;
            using (var ms = new MemoryStream())
            {
                doc.Save(ms);
                pdfBytes = ms.ToArray();
            }
            doc.Close();

            string fileName = "Procurement.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }

        private string GenerateHtmlContent(List<Item> items, DateOnly deadline)
        {
            var currentUserDetails = _userManager.Users.FirstOrDefault(x => x.Id == _httpContextProvider.GetCurrentUserId());
            DateTime nepalTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone);
            DateOnly currentDateInNepal = DateOnly.FromDateTime(nepalTime.Date);
            string templatePath = Path.Combine(_hostingEnvironment.ContentRootPath, "HtmlTemplate", "ComposeRFQtemplate.cshtml");
            string template = System.IO.File.ReadAllText(templatePath);
            int serialNumber = 1;
            var tableRows = new StringBuilder();
            foreach (var data in items)
            {
                tableRows.Append("<tr>")
                         .Append(AddTableCell(serialNumber.ToString()))
                         .Append(AddTableCell(data.Description))
                         .Append(AddTableCell(data.UnitType))
                         .Append(AddTableCell(data.Quantity.ToString()))
                         .Append("</tr>");
                serialNumber++;
            }

            string htmlContent = template.Replace("{{Date}}", deadline.ToString())
                                         .Replace("{{TableRows}}", tableRows.ToString())
                                         .Replace("{{User}}", currentUserDetails.FullName)
                                         .Replace("{{Role}}", currentUserDetails.Designation)
                                         .Replace("{{RequestDate}}", currentDateInNepal.ToString());
            return htmlContent;
        }

        private string AddTableCell(string cellContent)
        {
            return $"<td>{cellContent}</td>";
        }
        private async Task SendPurchaseRequestEmail(List<string> emails, IFormFile attachment)
        {
            var subject = "RFQ Notification";
            var body = $@"
            <html>
            <body>
                <p>Dear Recipient,</p>
                <p>This is to inform you that a new Request for Quotation (RFQ) has been submitted. Please review the attachment and take the necessary action</p>
                <p><a href='{_configuration["EmailSettings:FrontEndApplicationUrl"]}'>Click here to login</a></p>
                <p>Thank you.</p>
            </body>
            </html>";
            var message = new Message(emails, subject, body, new List<IFormFile> { attachment });

            await _emailSender.SendEmailAsync(message);
        }

        [HttpPost("GenerateExcelReport")]

        // Assuming `_purchaseRequestItemRepository`, `_vendorProposalRepository`, and `_venderRepository` are already defined and initialized
        public async Task<IActionResult> DownloadExcelAsync(int PurchaseRequestId)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var query = from pri in await _purchaseRequestItemRepository.FindAll()
                        where pri.PurchaseRequestId == PurchaseRequestId
                        join vp in (await _vendorProposalRepository.FindAll())
                        on pri.Id equals vp.PurchaseRequestItemId into joined
                        from vp in joined.DefaultIfEmpty()
                        join v in await _venderRepository.FindAll()
                        on vp.VendorId equals v.Id into vendorJoined
                        from v in vendorJoined.DefaultIfEmpty()
                        join po in await _purchaseOrderRepository.FindAll()
                        on pri.PurchaseRequestId equals po.PurchaseRequestId into purchaseOrdersJoined
                        from po in purchaseOrdersJoined.DefaultIfEmpty()
                        select new BidComparisonExcelDTO
                        {
                            PurchaseRequestItemId = pri.Id,
                            Item = pri.Description,
                            Quantity = pri.Quantity,
                            TaxPayerStatus = vp != null ? vp.TaxPayerStatus : null,
                            Tax = vp != null ? vp.Tax : null,
                            Unit = pri != null ? pri.UnitType : null,
                            Price = vp != null ? vp.Price : null,
                            Total = vp != null ? vp.Total : null,
                            VendorId = vp != null ? vp.VendorId : null,
                            VendorName = v != null ? v.Name : null,
                            DateOfSubmission = vp != null ? vp.DateOfSubmission : null,
                            Remarks = po != null ? po.Remarks : null,
                            PurchaseRequestId = pri.PurchaseRequestId
                        };

            var result = await query.ToListAsync();

            // Group by Vendor
            var vendorGroups = result.GroupBy(r => new { r.VendorName, r.DateOfSubmission }).ToList();

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Bid Comparison Analysis Sheet");

                // Define headers
                worksheet.Cells[7, 1, 9, 1].Merge = true;
                worksheet.Cells[7, 1].Style.Font.Bold = true;

                worksheet.Cells[7, 1].Value = "Item";
                worksheet.Cells[7, 2, 9, 2].Merge = true;
                worksheet.Cells[7, 2].Style.Font.Bold = true;

                worksheet.Cells[7, 2].Value = "Description";
                worksheet.Cells[7, 3, 9, 3].Merge = true;
                worksheet.Cells[7, 3].Style.Font.Bold = true;

                worksheet.Cells[7, 3].Value = "Quantity";
                worksheet.Cells[7, 4, 9, 4].Merge = true;
                worksheet.Cells[7, 4].Style.Font.Bold = true;

                worksheet.Cells[7, 4].Value = "Unit";
                worksheet.Cells[7, 1, 9, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Cells[7, 1, 9, 4].Style.VerticalAlignment = ExcelVerticalAlignment.Center;


                int column = 5;
                foreach (var vendorGroup in vendorGroups)
                {
                    worksheet.Cells[7, column].Value = vendorGroup.Key.VendorName;
                    worksheet.Cells[7, column].Style.Font.Bold = true;

                    worksheet.Cells[8, column].Value = "Date of Submission: " + vendorGroup.Key.DateOfSubmission?.ToString("dd/MM/yyyy");
                    worksheet.Cells[8, column].Style.Font.Bold = true;

                    worksheet.Cells[9, column].Value = "Price";
                    worksheet.Cells[9, column].Style.Font.Bold = true;

                    column += 1;
                }

                // Fill data
                int row = 10;

                var itemGroups = result.GroupBy(r => new { r.Item, r.Quantity, r.Unit });
                foreach (var itemGroup in itemGroups)
                {
                    worksheet.Cells[row, 1].Value = itemGroup.Key.Item;

                    worksheet.Cells[row, 2].Value = itemGroup.First().Item;

                    worksheet.Cells[row, 3].Value = itemGroup.Key.Quantity;

                    worksheet.Cells[row, 4].Value = Enum.Parse(typeof(UnitType), itemGroup.Key.Unit);


                    column = 5;
                    foreach (var vendorGroup in vendorGroups)
                    {
                        var item = vendorGroup.FirstOrDefault(v => v.PurchaseRequestItemId == itemGroup.First().PurchaseRequestItemId);
                        worksheet.Cells[row, column].Value = item?.Price ?? 0;
                        column += 1;
                    }
                    row++;
                }

                // Calculate subtotals, VAT, and totals for each vendor
                column = 4;
                worksheet.Cells[row, 1, row, column].Merge = true;
                worksheet.Cells[row + 1, 1, row + 1, column].Merge = true;
                worksheet.Cells[row + 2, 1, row + 2, column].Merge = true;

                worksheet.Cells[row, 1].Value = "Sub total";
                worksheet.Cells[row, 1].Style.Font.Bold = true;
                worksheet.Cells[row + 1, 1].Value = "VAT 13%";
                worksheet.Cells[row + 1, 1].Style.Font.Bold = true;
                worksheet.Cells[row + 2, 1].Value = "Total";
                worksheet.Cells[row + 2, 1].Style.Font.Bold = true;
                foreach (var vendorGroup in vendorGroups)
                {
                    decimal subtotal = vendorGroup.Sum(v => v.Price ?? 0);
                    decimal vat = vendorGroup.Sum(v => v.Tax ?? 0);
                    decimal total = subtotal + vat;
                    worksheet.Cells[row, column + 1].Value = subtotal;
                    worksheet.Cells[row + 1, column + 1].Value = vat;
                    worksheet.Cells[row + 2, column + 1].Value = total;
                    column += 1;
                }

                var remarks = result
                .Where(r => r.PurchaseRequestId == PurchaseRequestId)
                .Select(r => r.Remarks)
                .FirstOrDefault();

                worksheet.Cells[row + 4, 1, row + 4, column].Value = "Remarks: " + remarks;

                worksheet.Cells[row + 3, 1, row + 3, column].Merge = true;
                worksheet.Cells[row + 4, 1, row + 5, column].Style.WrapText = true;
                worksheet.Cells[row + 4, 1, row + 5, column].Merge = true;

                string text = "This is a system-generated report and does not require a signature.\n" +
                          "© Cricket Association of Nepal | Mulpani-6, Kathmandu | Email: info@cricketnepal.org.np";

                // Set the value of the cell
                worksheet.Cells[row + 7, 1, row + 7, column].Value = text;

                // Enable text wrapping for the cell

                worksheet.Cells[row + 6, 1, row + 6, column].Merge = true;
                worksheet.Cells[row + 7, 1, row + 9, column].Style.WrapText = true;
                worksheet.Cells[row + 7, 1, row + 9, column].Merge = true;
                worksheet.Cells[row + 7, 1, row + 9, column].Value = text;

                //Insert logo
                var logoPath = Path.Combine(_hostingEnvironment.ContentRootPath, "wwwroot", "Image", "canlogo.png");
                var fileInfo = new FileInfo(logoPath);
                var excelLogo = worksheet.Drawings.AddPicture("Logo", fileInfo);
                excelLogo.SetSize(135, 90); // Adjust size as needed

                // Merge rows for logo
                worksheet.Cells[1, 1, 5, column].Merge = true;
                worksheet.Cells[1, 1, 5, column].Style.Border.BorderAround(ExcelBorderStyle.Thin);


                string text1 = new string(' ', 10) + "Cricket Association of Nepal\n" + "Mulpani-6, Kathmandu"; // Adjust the number of spaces as needed
                worksheet.Cells[1, 1].Value = text1;
                worksheet.Cells[1, 1, 5, column].Style.WrapText = true;
                worksheet.Cells[1, 1].Style.Font.Bold = true;
                worksheet.Cells[1, 1].Style.Font.Size = 14;
                worksheet.Cells[1, 1, 5, column].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Cells[1, 1, 5, column].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                // Optionally, adjust the text alignment
                worksheet.Cells[1, column].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Cells[1, column].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                worksheet.Cells[6, 1, 6, column].Merge = true;
                worksheet.Cells[6, 1].Value = "Bid-Comparison Report";
                worksheet.Cells[6, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Cells[6, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                worksheet.Cells[6, 1, 6, column].Style.Font.Bold = true;
                worksheet.Cells[6, 1, 6, column].Style.Font.Size = 12;

                var cellRange = worksheet.Cells[1, 1, row + 2, column];
                cellRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                cellRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                cellRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                cellRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;




                // Generate a memory stream to store the excel file
                worksheet.Cells.AutoFitColumns();
                var stream = new MemoryStream();
                await package.SaveAsAsync(stream);
                stream.Position = 0;

                var fileName = "Bid-Comparison-Report.xlsx";
                var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                // Return the file as a downloadable response
                return File(stream, contentType, fileName);
            }
        }
    }
}



