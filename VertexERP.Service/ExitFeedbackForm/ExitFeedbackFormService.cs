using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VertexERP.Common.Attributes;
using VertexERP.Common.CustomeExceptions;
using VertexERP.Domain;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;

namespace VertexERP.Service.ExitFeedbackForm
{
    public class ExitFeedbackFormService(IExitFormRepository _exitFormRepository, IResignationDetailRepository _resignationDetailRepository,
        IEmployeeRepository _employeeRepository, UserManager<ApplicationUser> _userManager, IEmployeeExitFeedbackRepository _employeeExitFeedbackRepository,
        IEmployeeExitFeedbackDetailRepository _employeeExitFeedbackDetailRepository, VertexERPDbContext _context, ISupervisorRepository _supervisorRepository) : IExitFeedbackFormService
    {
        public async Task<string> CreateOrEditExitForm(List<CreateExitFormDTO> dto, string loggedInUserId)
        {
            var existingQuestions = await _exitFormRepository.FindAll();
            if (existingQuestions.Any())
            {
                _exitFormRepository.DeleteRange(existingQuestions);
                await _exitFormRepository.SaveChanges();
            }
            var exitFormQuestions = new List<Domain.Entities.ExitForm>();
            foreach (var data in dto)
            {
                exitFormQuestions.Add(new Domain.Entities.ExitForm()
                {
                    Question = data.Question,
                    CreatedBy = loggedInUserId,
                    CreatedOn = DateTimeOffset.Now
                });
            }
            await _exitFormRepository.AddRange(exitFormQuestions);
            await _exitFormRepository.SaveChanges();
            if (existingQuestions.Any())
            {
                return "Exit form has been edited.";
            }
            return "Exit Form has been created.";
        }

        public async Task<List<ViewExitFormDTO>> GetExitFormDetails(string loggedInUserId)
        {
            var loggedInUser = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId))
                    .Include(e => e.User)
                    .FirstOrDefault();
            var role = (await _userManager.GetRolesAsync(loggedInUser.User)).First();
            if (role == RoleHelper.HR || role == RoleHelper.Manager || loggedInUser.IsExitFeedbackInitiated == true)
            {
                var exitForm = (await _exitFormRepository.FindAll()).Select(x => new ViewExitFormDTO()
                {
                    QuestionId = x.Id,
                    Question = x.Question
                }).ToList() ?? null;
                return exitForm ?? new List<ViewExitFormDTO>();
            }
            throw new BadRequestException("Invalid User.");
        }

        public async Task SendExitForm(int resignationId)
        {
            var resignationDetail = (await _resignationDetailRepository.FindByCondition(r => r.Id == resignationId))
                .FirstOrDefault() ?? throw new BadRequestException("Invalid ResignationId");
            var employee = (await _employeeRepository.FindByCondition(e => e.Id == resignationDetail.EmployeeId))
                .Include(e => e.User).FirstOrDefault() ?? throw new BadRequestException("Employee not found.");
            if (employee.IsExitFeedbackInitiated)
            {
                throw new BadRequestException("Exit form has already been sent.");
            }
            employee.IsExitFeedbackInitiated = true;
            await _employeeRepository.Update(employee);
            await _employeeRepository.SaveChanges();
        }

        public async Task<string> FillFeedbackForm(List<FillExitFormDTO> dto, string loggedInUserId)
        {
            var loggedInUser = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).FirstOrDefault() ?? throw new BadRequestException("Employee not found.");
            if (!loggedInUser.IsExitFeedbackInitiated)
            {
                throw new BadRequestException("Form has not been sent.");
            }
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var employeeExitFeedback = new EmployeeExitFeedback()
                    {
                        EmployeeId = loggedInUser.Id
                    };
                    await _employeeExitFeedbackRepository.Create(employeeExitFeedback);
                    await _employeeExitFeedbackRepository.SaveChanges();
                    var exitFeedbackForm = await _exitFormRepository.FindAll();
                    var employeeExitFeedbackDetails = new List<EmployeeExitFeedbackDetail>();
                    foreach (var data in dto.DistinctBy(x => x.QuestionId))
                    {
                        employeeExitFeedbackDetails.Add(new EmployeeExitFeedbackDetail()
                        {
                            EmployeeExitFeedbackId = employeeExitFeedback.Id,
                            Question = exitFeedbackForm.Where(e => e.Id == data.QuestionId).Select(e => e.Question).First(),
                            Answer = data.Answer,
                            CreatedBy = loggedInUserId,
                            CreatedOn = DateTimeOffset.Now
                        });
                    }
                    await _employeeExitFeedbackDetailRepository.AddRange(employeeExitFeedbackDetails);
                    await _employeeExitFeedbackDetailRepository.SaveChanges();
                    transaction.Commit();
                    return "Feedback form submitted successfully.";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw ex;
                } 
            }
        }

        public async Task<List<FilledFeedbackDTO>> GetFilledExitFormDetail(int employeeId, string loggedInUserId)
        {
            var loggedInUser = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).Include(e => e.User).FirstOrDefault() ?? throw new BadRequestException("User not found.");
            var resignationDetail = (await _resignationDetailRepository.FindByCondition(r => r.EmployeeId == employeeId && r.Status == Domain.Enum.ResignationStatus.Approved))
                .FirstOrDefault() ?? throw new BadRequestException("Only resignation request approved employee will be forwarded the exit form.");
            var role = (await _userManager.GetRolesAsync(loggedInUser.User)).First();
            var exitFeedback = (await _employeeExitFeedbackRepository.FindByCondition(x => x.EmployeeId == employeeId))
                .FirstOrDefault();
            if(role == RoleHelper.Employee)
            {
                var supervisor = (await _supervisorRepository.FindByCondition(s => s.EmployeeId == employeeId)).FirstOrDefault();
                if(resignationDetail.EmployeeId != employeeId || loggedInUser.Id != supervisor.SupervisorId)
                {
                    throw new BadRequestException("Invalid access.");
                }
            }
            if(exitFeedback == null)
            {
                var exitForms = await _exitFormRepository.FindAll();
                var response = exitForms.Select(x => new FilledFeedbackDTO()
                {
                    Question = x.Question ?? null,
                    Answer = null,
                }).ToList();
                return response;
            }
            var exitFeedbackDetails = (await _employeeExitFeedbackDetailRepository.FindByCondition(x => x.EmployeeExitFeedbackId == exitFeedback.Id))
                .ToList();
            var result = exitFeedbackDetails.Select(x => new FilledFeedbackDTO()
            {
                Question = x.Question,
                Answer = x.Answer
            }).ToList();
            return result;
        }
    }
}
