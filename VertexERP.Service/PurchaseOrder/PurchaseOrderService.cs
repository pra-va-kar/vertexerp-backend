
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Service.AwsService;
using VertexERP.Service.EmailService;
using Microsoft.AspNetCore.Identity;
using MimeKit;

namespace VertexERP.Service.PurchaseOrder
{
    public class PurchaseOrderService : IPurchaseOrderService
    {
        private readonly IQuotationRepository _quotationRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IPurchaseRequestRepository _purchaseRequestRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly EmailConfiguration _emailConfig;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IAwsService _awsService;
        private readonly IVenderRepository _venderRepository;
        public PurchaseOrderService(IQuotationRepository quotationRepository, 
            IPurchaseOrderRepository purchaseOrderRepository, 
            IPurchaseRequestRepository purchaseRequestRepository, 
            IHttpContextProvider httpContextProvider, 
            UserManager<ApplicationUser> userManager,
            IEmailSender emailSender, 
            EmailConfiguration emailConfig, 
            IAwsService awsService, 
            IVenderRepository venderRepository)
        {
            _quotationRepository = quotationRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _purchaseRequestRepository = purchaseRequestRepository;
            _httpContextProvider = httpContextProvider;
            _userManager = userManager;
            _emailSender = emailSender;
            _emailConfig = emailConfig;
            _awsService = awsService;
            _venderRepository = venderRepository;
        }

        public async Task<string> SelectedVendorEmail(int purchaseRequestId)
        {
            var purchaseRequest = await _purchaseRequestRepository.GetById(purchaseRequestId);
            var checkApproved = await _purchaseOrderRepository.FindByCondition(x=> x.PurchaseRequestId == purchaseRequestId);
            var vendorSelected = checkApproved.FirstOrDefault();
            if (checkApproved.IsNullOrEmpty())
            {
                throw new Exception("No vendor has been selected for that purchase request!");
            }
            var userId = _httpContextProvider.GetCurrentUserId();
            var userDetails = await _userManager.FindByIdAsync(userId);

            var vendor = await _venderRepository.GetById(vendorSelected.VendorId);
            var message = new Message(new string[] { vendor.Email } , "Vendor Selection Notification",
            $"Dear {vendor.Name},<br><br>We are pleased to inform you that your company has been selected as the preferred vendor for {purchaseRequest.Name} by the Cricket Association of Nepal (CAN).<br><br>We appreciate the quality of your products/services and believe they align well with our requirements. We look forward to a successful collaboration.<br><br><b>Our team will be in touch shortly to discuss further details.</b><br><br>Best regards,<br>{userDetails.FullName}<br>Cricket Association of Nepal (CAN)",
            null);
            var emailMessage = _emailSender.BuildEmail(message);
            emailMessage.From.Add(new MailboxAddress("", _emailConfig.From));
            await _emailSender.SendTemplatedEmailAsync(emailMessage);

            //Email for not selected vendors
            var unapprovedVendors = (await _quotationRepository.FindByCondition(x => x.PurchaseRequestId == purchaseRequestId && x.IsApproved == false)).ToList();
            foreach (var unapprovedVendor in unapprovedVendors)
            {
                var vender = await _venderRepository.GetById(unapprovedVendor.VendorId);
                var unapprovedVendorsMessage = new Message(new string[] { vender.Email }, "Procurement Vendor Selection",
                $"Dear Vendor,<br><br>Thank you for your interest in partnering with us for the procurement opportunity.<br><br>We wanted to inform you that we have selected another vendor for this project. We appreciate your understanding and hope to collaborate with you in the future.<br><br>Best regards,<br>{userDetails.FullName}<br>Cricket Association of Nepal (CAN)",
                null);
                var unapprovedVendorsEmailMessage = _emailSender.BuildEmail(unapprovedVendorsMessage);
                unapprovedVendorsEmailMessage.From.Add(new MailboxAddress("", _emailConfig.From));
                await _emailSender.SendTemplatedEmailAsync(unapprovedVendorsEmailMessage);
            }
            purchaseRequest.Status = Domain.Enum.PurchaseRequestStatus.EmailSendToVender;
            await _purchaseRequestRepository.Update(purchaseRequest);
            await _purchaseRequestRepository.SaveChanges();
            return "Email Send to Vendors after purchase request approval!";
        }
    }
}
