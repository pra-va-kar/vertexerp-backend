using VertexERP.API.Extension;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.Asset;
using VertexERP.Service.AssetRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SelectPdf;
using System.Linq;
using System.Text;

namespace VertexERP.API.TrackRequestPDF
{
    [ApiExplorerSettings(GroupName = "Procurement")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TrackRequestController : ControllerBase
    {
        private readonly IHostEnvironment _hostEnvironment;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IAssetRequestService _assetRequestService;
        private readonly IPhysicalVerificationRepository _physicalVerificationRepository;
        private readonly IAssetRepository _assetRepository;
        private readonly IAssetRequestRepository _assetRequestRepository;
        public TrackRequestController(IHostEnvironment hostEnvironment, UserManager<ApplicationUser> userManager, IHttpContextProvider httpContextProvider,
            IAssetRequestService assetRequestService, IPhysicalVerificationRepository physicalVerificationRepository, IAssetRepository assetRepository, IAssetRequestRepository assetRequestRepository)

        {
            _hostEnvironment = hostEnvironment;
            _userManager = userManager;
            _httpContextProvider = httpContextProvider;
            _assetRequestService = assetRequestService;
            _physicalVerificationRepository = physicalVerificationRepository;
            _assetRepository = assetRepository;
            _assetRequestRepository = assetRequestRepository;
        }

        [HttpPost]
        [Route("generatePdf")]
        public async Task<IActionResult> GeneratePdf([FromBody] PdfRequest pdfRequest)
        {
            try
            {
                var requestedColumns = pdfRequest.Columns.Select(c => c.ToLower()).ToList();
                var allAssetRequests = await _assetRequestService.FilterAllRequest(new BaseFilter { PageNumber = 1, PageSize = 100000 });

                var filteredAssetRequests = allAssetRequests.Items.Select(assetRequest => new PdfResponseDto
                {
                    Id = requestedColumns.Contains("id") ? assetRequest.Id : null,
                    AssetId = requestedColumns.Contains("assetid") ? assetRequest.AssetId : (int?)null,
                    AssetName = requestedColumns.Contains("assetname") ? assetRequest.AssetName : null,
                    RequestedByFullName = requestedColumns.Contains("requestedbyfullname") ? assetRequest.RequestedByFullName : null,
                    RequestedByEmail = requestedColumns.Contains("requestedbyemail") ? assetRequest.RequestedByEmail : null,
                    Quantity = requestedColumns.Contains("quantity") ? assetRequest.Quantity : (decimal?)null,
                    UnitType = requestedColumns.Contains("unittype") && assetRequest.UnitType != null ?(UnitType?)Enum.Parse<UnitType>(assetRequest.UnitType) : null,
                    RequestedOn = requestedColumns.Contains("requestedon") ? assetRequest.RequestedOn : (DateOnly?)null,
                    Remarks = requestedColumns.Contains("remarks") ? assetRequest.Remarks : null,
                    StatusName = requestedColumns.Contains("statusname") && assetRequest.StatusName != null ? (AssetRequestStatus?)Enum.Parse<AssetRequestStatus>(assetRequest.StatusName) : null,
                    ApproverId = requestedColumns.Contains("approverid") ? assetRequest.ApproverId : null,
                    Approver = requestedColumns.Contains("approver") ? assetRequest.Approver : null,
                    ApprovedOn = requestedColumns.Contains("approvedon") ? assetRequest.ApprovedOn : (DateTime?)null,
                    ApprovalRemarks = requestedColumns.Contains("approvalremarks") ? assetRequest.ApprovalRemarks : null
                }).ToList();

                // Generate HTML content for the PDF
                var htmlContent = GenerateHtmlContent(requestedColumns, filteredAssetRequests);

                // Add logo image to the HTML content
                var imagePath = Path.Combine(_hostEnvironment.ContentRootPath, "wwwroot", "Image", "canlogo.png");
                if (System.IO.File.Exists(imagePath))
                {
                    var imageBytes = System.IO.File.ReadAllBytes(imagePath);
                    var imageBase64 = Convert.ToBase64String(imageBytes);
                    var logoDataUrl = $"data:image/png;base64,{imageBase64}";
                    htmlContent = htmlContent.Replace("cid:logo", logoDataUrl);
                }

                // Create the PDF
                HtmlToPdf converter = new HtmlToPdf
                {
                    Options = {
                        PdfPageSize = PdfPageSize.A4,
                        MarginTop = 20,
                        MarginBottom = 20,
                        MarginLeft = 20,
                        MarginRight = 20,
                        DisplayFooter = true
                    }
                };
                converter.Footer.DisplayOnFirstPage = true;
                converter.Footer.DisplayOnOddPages = true;
                converter.Footer.DisplayOnEvenPages = true;
                converter.Footer.Height = 60;

                var pageNumberingText = new PdfTextSection(0, 10, "Page: {page_number} of {total_pages}", new System.Drawing.Font("Arial", 10));
                pageNumberingText.HorizontalAlign = PdfTextHorizontalAlign.Center;
                converter.Footer.Add(pageNumberingText);

                var footerText1 = new PdfTextSection(0, 25, "This is a system-generated report", new System.Drawing.Font("Arial", 10));
                footerText1.HorizontalAlign = PdfTextHorizontalAlign.Center;
                converter.Footer.Add(footerText1);

                var footerText2 = new PdfTextSection(0, 40, "© Cricket Association of Nepal | Mulpani-6, Kathmandu | Email: info@cricketnepal.org.np", new System.Drawing.Font("Arial", 10));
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

                string fileName = "AssetRequest.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        private string GenerateHtmlContent(List<string> columns, List<PdfResponseDto> assetRequests)
        {
            var currentUserDetails = _userManager.Users.FirstOrDefault(x => x.Id == _httpContextProvider.GetCurrentUserId());
            string templatePath = Path.Combine(_hostEnvironment.ContentRootPath, "HtmlTemplate", "TrackRequestReport.cshtml");

            if (!System.IO.File.Exists(templatePath))
            {
                throw new FileNotFoundException("HTML template file not found.", templatePath);
            }

            string template = System.IO.File.ReadAllText(templatePath);

            var headerRow = new StringBuilder();
            var columnHeaders = GetColumnHeaders();
            foreach (var column in columns)
            {
                if (columnHeaders.TryGetValue(column.ToLower(), out var header))
                {
                    headerRow.Append($"<th>{header}</th>");
                }
                else
                {
                    headerRow.Append($"<th>{column}</th>"); 
                }
            }

            var tableRows = new StringBuilder();
            foreach (var assetRequest in assetRequests)
            {
                tableRows.Append("<tr>");
                foreach (var column in columns)
                {
                    string cellValue = GetCellValue(assetRequest, column);
                    tableRows.Append($"<td>{cellValue}</td>");
                }
                tableRows.Append("</tr>");
            }

            string exportDate = DateTime.UtcNow.Date.ToString("MM-dd-yyyy");
            string htmlContent = template.Replace("{{Date}}", exportDate)
                                          .Replace("{{TableHeaders}}", headerRow.ToString())
                                          .Replace("{{TableRows}}", tableRows.ToString())
                                          .Replace("{{User}}", currentUserDetails?.FullName ?? "Unknown User")
                                          .Replace("{{Role}}", currentUserDetails?.Designation ?? "Unknown Role");
            return htmlContent;
        }

        private string GetCellValue(PdfResponseDto assetRequest, string column)
        {
            return column.ToLower() switch
            {
                "id" => assetRequest.Id.ToString() ?? string.Empty,
                "assetid" => assetRequest.AssetId.ToString() ?? string.Empty,
                "assetname" => assetRequest.AssetName ?? string.Empty,
                "quantity" => assetRequest.Quantity?.ToString() ?? string.Empty,
                "unittype" => assetRequest.UnitType?.ToString() ?? string.Empty,
                "requestedon" => assetRequest.RequestedOn?.ToString("yyyy-MM-dd") ?? string.Empty,
                "remarks" => assetRequest.Remarks ?? string.Empty,
                "approverid" => assetRequest.ApproverId?.ToString() ?? string.Empty,
                "approver" => assetRequest.Approver ?? string.Empty,
                "approvedon" => assetRequest.ApprovedOn?.ToString("yyyy-MM-dd") ?? string.Empty,
                "approvalremarks" => assetRequest.ApprovalRemarks ?? string.Empty,
                "statusname" => assetRequest.StatusName?.ToString() ?? string.Empty,
                "requestedbyfullname" => assetRequest.RequestedByFullName ?? string.Empty,
                "requestedbyemail" => assetRequest.RequestedByEmail ?? string.Empty,
                _ => string.Empty
            };
        }
        private Dictionary<string, string> GetColumnHeaders()
        {
            return new Dictionary<string, string>
            {

                { "id", "Id" },
                { "assetid", "Asset Id" },
                { "assetname", "Asset Name" },
                { "quantity", "Quantity" },
                { "unittype", "Unit Type" },
                { "requestedon", "Requested On" },
                { "remarks", "Remarks" },
                { "approverid", "Approver Id" },
                { "approver", "Approver" },
                { "approvedon", "Approved On" },
                { "approvalremarks", "Approval Remarks" },
                { "statusname", "Status Name" },
                { "requestedbyfullname", "Requested By Full Name" },
                { "requestedbyemail", "Requested By Email" }
            };
        }

        [HttpPost]
        [Route("AssetApprovedPdf")]
        public async Task<IActionResult> ApprovedRequestPDF(int assetRequestId)
        {
            try
            {
                var assetRequestResponse = await _physicalVerificationRepository.FindByCondition(x => x.AssetRequestId == assetRequestId);
                var assetData = assetRequestResponse?.ToList();
                if (assetRequestResponse == null || !assetData.Any())
                {
                    return BadRequest("Item not found.");
                }
                var asset = await _assetRequestRepository.FindByCondition(x => x.Id == assetRequestId);
                var assetDetail = asset?.FirstOrDefault();
                var requesterId = assetDetail.RequestedBy;
                if (assetDetail == null)
                {
                    return BadRequest("Asset details not found.");
                }
                var assetId = assetDetail.AssetId;
                var assetEntity = await _assetRepository.FindByCondition(x => x.Id == assetId);
                var assetName = assetEntity?.FirstOrDefault()?.Name;
                if (string.IsNullOrEmpty(assetName))
                {
                    return BadRequest("Asset name not found.");
                }
                var assetDetailsDtoList = assetData.Select(item => new VerifiedAssetDetailsDto
                {
                    VerifiedOn = item.VerifiedOn,
                    Remarks = item.Remarks,
                    Status = item.Status.ToString()
                }).ToList();
                var htmlContent = GeneratePDF(assetDetailsDtoList, assetName, requesterId);

                var imagePath = Path.Combine(_hostEnvironment.ContentRootPath, "wwwroot", "Image", "canlogo.png");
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

                string fileName = "VerifiedAssetLog.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private string GeneratePDF(List<VerifiedAssetDetailsDto> assetDetailsDtoList, string assetName, string requesterId)
        {
            var currentUserDetails = _userManager.Users.FirstOrDefault(x => x.Id == _httpContextProvider.GetCurrentUserId());
            var assignedUser = _userManager.Users.FirstOrDefault(x => x.Id == requesterId).FullName;
            string templatePath = Path.Combine(_hostEnvironment.ContentRootPath, "HtmlTemplate", "VerifiedRequesttemplate.cshtml");
            string template = System.IO.File.ReadAllText(templatePath);
            int serialNumber = 1;
            var tableRows = new StringBuilder();
            foreach (var item in assetDetailsDtoList)
            {
                tableRows.Append("<tr>")
                         .Append(AddTableData(serialNumber.ToString()))
                         .Append(AddTableData(assetName))
                         .Append(AddTableData(item.VerifiedOn.ToString("MM-dd-yyyy")))
                         .Append(AddTableData(item.Remarks ?? ""))
                         .Append(AddTableData(item.Status))
                         .Append("</tr>");
                serialNumber++;
            }
            string ExportDate = DateTime.UtcNow.Date.ToString("MM-dd-yyyy");
            string htmlContent = template.Replace("{{TableRows}}", tableRows.ToString())
                                         .Replace("{{AssingedUser}}", assignedUser)
                                         .Replace("{{User}}", currentUserDetails.FullName)
                                         .Replace("{{Role}}", currentUserDetails.Designation)
                                         .Replace("{{ExportDate}}", ExportDate);

            return htmlContent;
        }

        private string AddTableData(string cellText)
        {
            return $"<td>{cellText}</td>";
        }        
    }
}
