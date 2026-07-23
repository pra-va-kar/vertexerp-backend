using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Service.AwsService;
using VertexERP.Service.EmailService;
using VertexERP.Service.Vacancy;
using Microsoft.AspNetCore.Http.Internal;
using Microsoft.Extensions.Configuration;
using VertexERP.Common.Attributes;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.VacancyReferral
{
    public class VacancyReferralService : IVacancyReferralService
    {
        private readonly IVacancyService _vacancyService;
        private readonly IVacancyReferralRepository _vacancyReferralRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IAwsService _awsService;
        private readonly IVacancyRepository _vacancyRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly EmailConfiguration _emailConfig;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;
        private readonly IInterviewEvaluationRepository _interviewEvaluationRepository;

        public VacancyReferralService(IVacancyService vacancyService,
            IVacancyReferralRepository vacancyReferralRepository,
            IEmployeeRepository employeeRepository,
            IAwsService awsService,
            IVacancyRepository vacancyRepository,
            UserManager<ApplicationUser> userManager,
            EmailConfiguration emailConfig,
            IEmailSender emailSender,
            IConfiguration configuration,
            IInterviewEvaluationRepository interviewEvaluationRepository)
        {
            _vacancyService = vacancyService;
            _vacancyReferralRepository = vacancyReferralRepository;
            _employeeRepository = employeeRepository;
            _awsService = awsService;
            _vacancyRepository = vacancyRepository;
            _userManager = userManager;
            _emailConfig = emailConfig;
            _emailSender = emailSender;
            _configuration = configuration;
            _interviewEvaluationRepository = interviewEvaluationRepository;
        }
        public async Task<string> CreateOrEdit(VacancyReferralDTO dto, string loggedInUserId)
        {
            DateOnly dateOnly = DateOnly.FromDateTime(DateTimeOffset.Now.DateTime);
            var employeeDetail = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).Include(e => e.User).FirstOrDefault();
            if (employeeDetail == null)
            {
                throw new KeyNotFoundException("Employee not found.");
            }
            var guid = Guid.NewGuid();
            var s3BucketFilePath = string.Empty;
            var vacancy = (await _vacancyRepository.FindByCondition(v => v.Id == dto.VacancyId && !v.IsDeleted && v.DeadLine.Date >= dateOnly.ToDateTime(TimeOnly.MinValue).Date))
                                            .Include(v => v.Designation)
                                            .Include(v => v.Department).FirstOrDefault();
            if (vacancy == null)
            {
                throw new KeyNotFoundException("Vacancy not found.");
            }
            if (dto.Id > 0)
            {
                var existingVacancyReferral = (await _vacancyReferralRepository.FindByCondition(x => x.Id == dto.Id)).FirstOrDefault();
                if (existingVacancyReferral == null)
                {
                    throw new KeyNotFoundException("Vacancy referral not found.");
                }
                if (employeeDetail.Id == existingVacancyReferral.ReferredBy)
                {
                    if (dto.File != null)
                    {
                        s3BucketFilePath = "VacancyReferral/" + vacancy.JobTitle + "/" + dto.FullName + "/" + guid.ToString() + "_" + Path.GetFileName(dto.File.FileName);
                        await _awsService.UploadFileAsync(dto.File, s3BucketFilePath);
                        existingVacancyReferral.AttachmentUrl = s3BucketFilePath;
                    }
                    else
                    {
                        existingVacancyReferral.AttachmentUrl = existingVacancyReferral.AttachmentUrl;
                    }
                    existingVacancyReferral.FullName = dto.FullName;
                    existingVacancyReferral.Email = dto.Email;
                    existingVacancyReferral.PhoneNumber = dto.PhoneNumber;
                    existingVacancyReferral.Remarks = dto.Remarks;
                    existingVacancyReferral.VacancyId = dto.VacancyId;
                    existingVacancyReferral.UpdatedBy = loggedInUserId;
                    existingVacancyReferral.UpdatedOn = DateTimeOffset.Now;
                    await _vacancyReferralRepository.Update(existingVacancyReferral);
                    await _vacancyReferralRepository.SaveChanges();
                    return ($"Vacancy referral for {existingVacancyReferral.FullName} has been updated.");
                }
                else
                {
                    throw new KeyNotFoundException("Only the employee who referred the vacancy can edit it.");
                }
            }
            if (dto.File != null)
            {
                s3BucketFilePath = "VacancyReferral/" + vacancy.JobTitle + "/" + dto.FullName + "/" + guid.ToString() + "_" + Path.GetFileName(dto.File.FileName);
                await _awsService.UploadFileAsync(dto.File, s3BucketFilePath);
            }
            var vacancyReferral = new Domain.Entities.VacancyReferall()
            {
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                ReferredBy = employeeDetail.Id,
                Remarks = dto.Remarks,
                VacancyId = dto.VacancyId,
                AttachmentUrl = s3BucketFilePath,
                CreatedOn = DateTimeOffset.Now,
                CreatedBy = loggedInUserId,
            };
            await _vacancyReferralRepository.Create(vacancyReferral);
            await _vacancyReferralRepository.SaveChanges();
            var hrDetails = (await _userManager.GetUsersInRoleAsync("HR")).ToList();
            var hrEmails = hrDetails.Select(h => h.Email).ToList();
            foreach (var hrEmail in hrEmails)
            {
                _ = Task.Run(async () => await SendVacancyReferralEmail(hrEmail, dto, vacancy, employeeDetail.User.FullName));
            }
            return ($"Vacancy referral for {vacancyReferral.FullName} has been created.");
        }

        private async Task SendVacancyReferralEmail(string email, VacancyReferralDTO dto, Domain.Entities.Vacancy vacancy, string referrer)
        {
            var frontEndUrl = _configuration["EmailSettings:FrontEndApplicationUrl"];
            var defaultUrl = frontEndUrl + "#/login";
            var redirectingUrl = frontEndUrl + dto.RedirectingUrl;
            var message = new Message(new string[] { email }, "Vacancy Referral Notification", EmailContentHelper.GetEmailForVacancyReferral(dto, vacancy, referrer, dto.RedirectingUrl == null ? defaultUrl : redirectingUrl), null);
            var emailMessage = _emailSender.BuildEmail(message);
            emailMessage.From.Add(new MailboxAddress("", _emailConfig.From));
            await _emailSender.SendTemplatedEmailAsync(emailMessage);
        }

        public async Task<List<VacancyReferralResponse>> GetById(int vacancyId, List<string> errors, string loggedInUserId)
        {
            var employee = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).Include(e => e.User).FirstOrDefault();
            var role = (await _userManager.GetRolesAsync(employee.User)).First();
            var vacancyReferrals = await (await _vacancyReferralRepository.FindByCondition(vr => vr.VacancyId == vacancyId))
                .Include(x => x.Vacancy)
                    .ThenInclude(v => v.Designation)
                .Include(x => x.Vacancy)
                    .ThenInclude(v => v.Department)
                .Include(x => x.Employee)
                    .ThenInclude(y => y.User)
                .ToListAsync();

            if(role == RoleHelper.Employee)
            {
                vacancyReferrals = await (await _vacancyReferralRepository.FindByCondition(vr => vr.VacancyId == vacancyId && vr.ReferredBy == employee.Id))
               .Include(x => x.Vacancy)
                   .ThenInclude(v => v.Designation)
               .Include(x => x.Vacancy)
                   .ThenInclude(v => v.Department)
               .Include(x => x.Employee)
                   .ThenInclude(y => y.User)
               .ToListAsync();
            }
            if (vacancyReferrals.Count() == 0)
            {
                return null;
            }

            List<VacancyReferralResponse> vacancyReferralResponses = new List<VacancyReferralResponse>();
            foreach (var item in vacancyReferrals)
            {
                if (!string.IsNullOrEmpty(item.AttachmentUrl))
                {
                    item.AttachmentUrl = await _awsService.GetDocumentUrl(item.AttachmentUrl);
                }
                var interviewEvaluation = (await _interviewEvaluationRepository.FindByCondition(ie => ie.IntervieweeId == item.Id)).FirstOrDefault();
                vacancyReferralResponses.Add(
                    new VacancyReferralResponse()
                    {
                        AttachmentUrl = item.AttachmentUrl,
                        Email = item.Email,
                        FullName = item.FullName,
                        Id = item.Id,
                        AppliedDate = DateOnly.FromDateTime((item.CreatedOn ?? DateTimeOffset.Now).DateTime),
                        StatusId = item.Status,
                        Status = interviewEvaluation == null ? Enum.GetName(typeof(VacancyReferralStatus), item.Status) : 
                                interviewEvaluation.Status == InterviewStatus.ApprovedForNextRound ? InterviewStatusHelper.ApprovedForNextRound : InterviewStatusHelper.Denied,
                        PhoneNumber = item.PhoneNumber,
                        Remarks = item.Remarks,
                        ReferredBy = item.Employee.User.FullName,
                        Vacancy = item.Vacancy.JobTitle,
                        VacancyId = item.VacancyId,
                        Designation = item.Vacancy.Designation.Type,
                        Department = item.Vacancy.Department.DepartmentName,
                    });
            }
            return vacancyReferralResponses;
        }

        public async Task ViewReferral(int referralId, List<string> errors)
        {
            var referall = await (await _vacancyReferralRepository.FindByCondition(x => x.Id == referralId)).FirstOrDefaultAsync();
            if (referall == null)
            {
                errors.Add("Referral Not Found");
                return;
            }
            if (referall.Status != Domain.Enum.VacancyReferralStatus.Reviewed)
            {
                referall.Status = Domain.Enum.VacancyReferralStatus.Reviewed;
                await _vacancyReferralRepository.Update(referall);
                await _vacancyReferralRepository.SaveChanges();
            }
        }
    }
}
