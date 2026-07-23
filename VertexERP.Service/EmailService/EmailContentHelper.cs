using VertexERP.Domain.Enum;
using VertexERP.Service.Reviews;
using VertexERP.Service.Vacancy;
using VertexERP.Service.VacancyReferral;
using static VertexERP.Common.Attributes.AssetHelper;

namespace VertexERP.Service.EmailService
{
    public static class EmailContentHelper
    {
        public static string GetEmailForLeaveRequest(Domain.Entities.EmployeeLeave dto, string employeeName, string redirectingUrl, LeaveStatus leaveStatus)
        {
            var layoutTemplatePath = "EmailTemplates/LeaveRequestEmailTemplate.html";
            var layoutTemplate = File.ReadAllText(layoutTemplatePath);
            var emailBody = layoutTemplate.Replace("[FullName]", employeeName)
                                    .Replace("[leaveType]", dto.LeaveType.Name)
                                    .Replace("[LeaveReason]", dto.LeaveReason)
                                    .Replace("[RedirectionUrl]", redirectingUrl);
            if (dto.EmployeeLeaveDates != null && dto.EmployeeLeaveDates.Count > 0)
            {
                var datesList = string.Join(", ", dto.EmployeeLeaveDates.Select(ld => ld.Date.ToString()));
                emailBody = emailBody.Replace("[LeaveDates]", datesList);
            }
            else
            {
                emailBody = emailBody.Replace("[LeaveDates]", "No specific dates provided.");
            }
            var message = leaveStatus switch
            {
                LeaveStatus.Approved => "Leave request has been approved.",
                LeaveStatus.Rejected => "Leave request has been rejected.",
                LeaveStatus.Forwarded => "Leave request has been forwarded.",
                LeaveStatus.Cancelled => "Leave request has been cancelled.",
                LeaveStatus.Edited => "Leave request has been edited.",
                _ => dto.HalfDayShift != null ? "Half day leave has been requested." : "Leave has been requested."
            };
            emailBody = emailBody.Replace("[Message]", message);
            return emailBody;
        }
        public static string GetEmailForAssetRequest(Domain.Entities.AssetRequest dto, string employeeName, string redirectingUrl, string supervisorName, bool IsSupervisor, string status)
        {
            var layoutTemplatePath = "EmailTemplates/AssetRequestEmailTemplate.html";
            var layoutTemplate = File.ReadAllText(layoutTemplatePath);
            var emailBody = layoutTemplate.Replace("[FullName]", employeeName)
                                    .Replace("[AssetType]", dto.Asset.Name)
                                    .Replace("[Quantity]", dto.Quantity.ToString())
                                    .Replace("[UnitType]", dto.Asset.UnitType.ToString())
                                    .Replace("[Remark]", dto.Remarks ?? "NA")
                                    .Replace("[RedirectionUrl]", redirectingUrl);
            if (IsSupervisor)
            {
                emailBody = emailBody.Replace("[Role]", supervisorName);
                var message = status switch
                {
                    AssetStatusHelper.Edited => $"Asset requested by {employeeName} has been edited.",
                    AssetStatusHelper.Cancelled => $"Asset request has been cancelled.",
                    _ => "This is to notify you that a new asset request has been submitted."
                };
                emailBody = emailBody.Replace("[Message]", message);
            }
            else
            {
                emailBody = emailBody.Replace("[Role]", employeeName);
                var message = status switch
                {
                    AssetStatusHelper.Approved => "Your asset request has been approved.",
                    AssetStatusHelper.Rejected => "Your asset request has been rejected.",
                    AssetStatusHelper.Forwarded => "Your asset request has been forwarded.",
                    AssetStatusHelper.Edited => "Your asset request has been edited.",
                    AssetStatusHelper.Cancelled => "Your asset request has been cancelled.",
                    _ => "Asset has been requested."
                };
                emailBody = emailBody.Replace("[Message]", message);
            }
            return emailBody;
        }
        public static string GetEmailForVacancyExpiry(VacancyResponse dto, bool IsExpired)
        {
            var layoutTemplatePath = "EmailTemplates/VacancyExpiryEmailTemplate.html";
            var layoutTemplate = File.ReadAllText(layoutTemplatePath);
            var emailBody = layoutTemplate.Replace("[VacancyType]", IsExpired ? "expired vacancy" : "expiring vacancy")
                                    .Replace("[Vacancy]", dto.JobTitle)
                                    .Replace("[Designation]", dto.Designation)
                                    .Replace("[Department]", dto.Department)
                                    .Replace("[noOfVacancy]", dto.NumberOfOpenings.ToString())
                                    .Replace("[Deadline]", DateOnly.FromDateTime(dto.Deadline.Date).ToString());
            if (!IsExpired)
            {
                emailBody = emailBody.Replace("[Message]", $"This is to notify you that vacancy for {dto.JobTitle} is expiring.");
            }
            else
            {
                emailBody = emailBody.Replace("[Message]", $"This is to notify you that vacancy for {dto.JobTitle} has expired.");
            }
            return emailBody;
        }

        public static string GetEmailForVacancyReferral(VacancyReferralDTO dto, Domain.Entities.Vacancy vacancy, string referrer, string redirectionUrl)
        {
            var layoutTemplatePath = "EmailTemplates/VacancyReferralEmailTemplate.html";
            var layoutTemplate = File.ReadAllText(layoutTemplatePath);
            var emailBody = layoutTemplate.Replace("[ReferredBy]", referrer)
                                    .Replace("[Vacancy]", vacancy.JobTitle)
                                    .Replace("[Designation]", vacancy.Designation.Type)
                                    .Replace("[Department]", vacancy.Department.DepartmentName)
                                    .Replace("[Referral]", dto.FullName)
                                    .Replace("[RedirectionUrl]", redirectionUrl)
                                    .Replace("[Message]", $"This is to notify you that {referrer} referred {dto.FullName} for the postion of {vacancy.JobTitle}.");
            return emailBody;
        }

        public static string GetEmailFoAttendanceAdjustmentRequest(Domain.Entities.AttendanceAdjustmentRequest dto, string employeeName, AttendanceAdjustmentStatus status)
        {
            var layoutTemplatePath = "EmailTemplates/AttendanceAdjustmentRequestEmailTemplate.html";
            var layoutTemplate = File.ReadAllText(layoutTemplatePath);
            var emailBody = layoutTemplate.Replace("[FullName]", employeeName)
                                    .Replace("[Date]", dto.Date.ToString())
                                    .Replace("[PunchInTime]", dto.PunchInTime.ToString())
                                    .Replace("[PunchOutTime]", dto.PunchOutTime.ToString());
            var reason = status switch
            {
                AttendanceAdjustmentStatus.Approved => dto.ApprovalRemarks,
                AttendanceAdjustmentStatus.Rejected => dto.ApprovalRemarks,
                _ => dto.Reason,
            };
            emailBody = emailBody.Replace("[Reason]", reason);
            var message = status switch
            {
                AttendanceAdjustmentStatus.Approved => "Attendance adjustment request has been approved.",
                AttendanceAdjustmentStatus.Rejected => "Attendance adjustment request has been rejected.",
                _ => "Attendance adjustment has been requested."
            };
            emailBody = emailBody.Replace("[Message]", message);
            return emailBody;
        }
        public static string GetEmailForReviewInitiation(Domain.Entities.Reviews dto, ReviewStatus status)
        {
            var layoutTemplatePath = "EmailTemplates/ReviewInitiationEmailTemplate.html";
            var layoutTemplate = File.ReadAllText(layoutTemplatePath);
            var emailBody = layoutTemplate.Replace("[FullName]", dto.Employee.User.FullName)
                                    .Replace("[Designation]", dto.Employee.Designation.Type)
                                    .Replace("[Department]", dto.Employee.Department.DepartmentName)
                                    .Replace("[Date]", dto.Employee.ReviewDate.ToString())
                                    .Replace("[Status]", status.ToString())
                                    .Replace("[Message]", $"Review of employee {dto.Employee.User.FullName} is in {dto.Employee.ReviewDate}.");
            return emailBody;
        }

        public static string GetEmailForReviewUpdates(Domain.Entities.Reviews reviews, ReviewStatus status, string redirectingUrl)
        {
            var layoutTemplatePath = "EmailTemplates/ReviewUpdateEmailTemplate.html";
            var layoutTemplate = File.ReadAllText(layoutTemplatePath);
            if (status == ReviewStatus.FormSentToEmployee)
            {
                var emailBody = layoutTemplate.Replace("[Message]", "Your review has been initiated. Please fill the review sheet accordingly.");
                return emailBody;
            }
            else
            {
                var emailBody = layoutTemplate.Replace("[Message]", $"Your review meeting with the HR has been scheduled for {reviews.MeetingDate}.");
                return emailBody;
            }
        }

        public static string GetEmailForProjectUpdates(Domain.Entities.Project project,Domain.Entities.Utilization utilization, string employeeName, bool isAssigned,string? redirectionUrl)
        {
            
            if (isAssigned)
            {
                var layoutTemplatePath = "EmailTemplates/ProjectAssignUpdateEmailTemplate.html";
                var layoutTemplate = File.ReadAllText(layoutTemplatePath);
                var emailBody = layoutTemplate.Replace("[EmployeeName]", employeeName)
                                    .Replace("[ProjectName]", project.ProjectName)
                                    .Replace("[ProjectDescription]", project.ProjectDescription)
                                    .Replace("[ProjectStatus]", project.ProjectStatus.ToString())
                                    .Replace("[StartDate]", project.StartDate.ToString())
                                    .Replace("[EndDate]", project.EndDate.ToString())
                                    .Replace("[Remarks]", project.Remarks)
                                    .Replace("[PercentageAllocated]", utilization.PercentageAllocated.ToString())
                                    .Replace("[AssignedOn]",utilization.AssignedOn.ToString())
                                    .Replace("[RedirectionUrl]", redirectionUrl)
                                    .Replace("[Message]", $"You have been assigned to Project {project.ProjectName}. Please review the details accordingly.");
                return emailBody;
            }
            else
            {
                var layoutTemplatePath = "EmailTemplates/ProjectUnassignUpdateEmailTemplate.html";
                var layoutTemplate = File.ReadAllText(layoutTemplatePath);
                var emailBody = layoutTemplate.Replace("[EmployeeName]", employeeName)
                                    .Replace("[ProjectName]", project.ProjectName)
                                    .Replace("[ProjectDescription]", project.ProjectDescription)
                                    .Replace("[Remarks]", project.Remarks)
                                    .Replace("[ReleasedOn]", utilization.AssignedOn.ToString())
                                     .Replace("[Message]", $"You have been unassigned from Project {project.ProjectName}. Please review the details accordingly.");                                   
                return emailBody;
            }
        }
    }
}
