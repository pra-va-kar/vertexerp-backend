using VertexERP.Common.Extension;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Service.PurchaseRequest;
using VertexERP.Service.VenderProposal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SelectPdf;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text;

namespace VertexERP.API.GRNPdfExport
{
    [ApiExplorerSettings(GroupName = "Procurement")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GoodReceiptNoteController : ControllerBase
    {
        private readonly IHostEnvironment _hostingEnvironment;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IPurchaseRequestService _purchaseRequestService;
        TimeZoneInfo nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
        private readonly IVenderProposalService _venderProposalService;
        public GoodReceiptNoteController(IHostEnvironment hostingEnvironment, UserManager<ApplicationUser> userManager, IHttpContextProvider httpContextProvider, IPurchaseRequestService purchaseRequestService,IVenderProposalService venderProposalService)
        {
            _hostingEnvironment = hostingEnvironment;
            _userManager = userManager;
            _httpContextProvider = httpContextProvider;
            _purchaseRequestService = purchaseRequestService; 
            _venderProposalService = venderProposalService;
        }

        [Route("exportPdf")]
        [HttpPost]
        public async Task<IActionResult> GRNExportPdf(GRNDto response)
        {
            try
            {
                var purchaseRequestResponse = await _purchaseRequestService.GetPurchaseRequestById(response.PurchaseRequestId);
                var vendor = purchaseRequestResponse.Venders.FirstOrDefault()?.VenderName;
                if (vendor == null)
                {
                    throw new ValidationException("Vendor not found.");
                }
                var purchaseDetail = await _venderProposalService.GetByPurchaseRequestId(response.PurchaseRequestId);
                var purchaseDetailList = purchaseDetail.VendorProposalList;
                if (purchaseDetailList == null)
                {
                    throw new ValidationException("Purchase detail not found.");
                }
                var subTotal = purchaseDetailList.Sum(x=>x.Price);
                var tax = purchaseDetailList.Sum(x => x.Tax);
                var total = purchaseDetailList.Sum(x => x.Total);
                var purchaseOrderId = $"PR-{purchaseRequestResponse.Id}";
                var invoiceNumber = response.InvoiceNumber;
                var invoiceDate = response.InvoiceDate;
                var items = response.Items;

                var htmlContent = GenerateHtmlContent(purchaseRequestResponse, vendor, purchaseOrderId, invoiceNumber, invoiceDate, items, subTotal, tax, total, purchaseDetailList);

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
                converter.Footer.Height = 60;

                var pageNumberingText = new PdfTextSection(0, 10, "Page: {page_number} of {total_pages}", new System.Drawing.Font("Arial", 10));
                pageNumberingText.HorizontalAlign = PdfTextHorizontalAlign.Center;
                converter.Footer.Add(pageNumberingText);

                var footerText1 = new PdfTextSection(0, 25, "This is a system-generated report and does not require a signature.", new System.Drawing.Font("Arial", 10));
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

                string fileName = $"GRNReport.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch(ValidationException ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        private string GenerateHtmlContent(PurchaseRequestResponseDto purchaseRequestResponse, string vendor, string purchaseOrderId, string invoiceNumber, string invoiceDate, List<GRNItemDto> items, decimal subTotal, decimal tax, decimal total, List<VendorProposalDto> purchaseDetailList)
        {
            var currentUserDetails = _userManager.Users.FirstOrDefault(x => x.Id == _httpContextProvider.GetCurrentUserId());
            DateTime nepalTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone);
            DateOnly currentDateInNepal = DateOnly.FromDateTime(nepalTime.Date);
            string templatePath = Path.Combine(_hostingEnvironment.ContentRootPath, "HtmlTemplate", "GRNtemplate.cshtml");
            string template = System.IO.File.ReadAllText(templatePath);
            int serialNumber = 1;
            var tableRows = new StringBuilder();
            foreach (var item in items)
            {
                var proposal = purchaseDetailList.FirstOrDefault(x => x.PurchaseRequestItemId == item.PurchaseRequestItemId);
                var purchaseItem = purchaseRequestResponse.Items.FirstOrDefault(i => i.Id == item.PurchaseRequestItemId);
                if (purchaseItem != null)
                {
                    string unitType = "-";
                    if (Enum.TryParse(typeof(UnitType), purchaseItem.UnitType.ToString(), out var parsedUnitType))
                    {
                        unitType = ((UnitType)parsedUnitType).ToString();
                    }
                    tableRows.Append("<tr>")
                             .Append(AddTableCell(serialNumber.ToString()))
                             .Append(AddTableCell(purchaseItem.Description))
                             .Append(AddTableCell(unitType))
                             .Append(AddTableCell(purchaseItem.Quantity.ToString()))
                             .Append(AddTableCell(proposal?.Price.ToString("F2")))
                             .Append(AddTableCell(item.Remarks))
                             .Append("</tr>");
                    serialNumber++;
                }
            }
            string inword = NumberToWordsConverter.ConvertToWords((int)total) + " Only.";

            string htmlContent = template.Replace("{{TableRows}}", tableRows.ToString())
                                         .Replace("{{Vendor}}", vendor)
                                         .Replace("{{PurchaseOrderId}}", purchaseOrderId.ToString())
                                         .Replace("{{InvoiceNumber}}", invoiceNumber)
                                         .Replace("{{InvoiceDate}}", invoiceDate)
                                         .Replace("{{User}}", currentUserDetails?.FullName)
                                         .Replace("{{Role}}", currentUserDetails.Designation)
                                         .Replace("{{Date}}", currentDateInNepal.ToString())
                                         .Replace("{{SubTotal}}", subTotal.ToString("F2"))
                                         .Replace("{{VAT}}", tax.ToString())
                                         .Replace("{{Total}}", total.ToString("F2"))
                                         .Replace("{{TotalInWord}}", inword);

            return htmlContent;
        }

        private string AddTableCell(string cellText)
        {
            return $"<td>{cellText}</td>";
        }
    }
}
