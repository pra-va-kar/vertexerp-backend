using Microsoft.EntityFrameworkCore;
using VertexERP.Common.CustomeExceptions;
using VertexERP.Domain;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;

namespace VertexERP.Service.ReviewForm
{
    public class ReviewFormService : IReviewFormService
    {
        private readonly IFormRepository _formRepository;
        private readonly IReviewsRepository _reviewsRepository;
        private readonly ICompetencyRepository _competencyRepository;
        private readonly ICriteriaRepository _criteriaRepository;
        private readonly VertexERPDbContext _vertexERPDbContext;
        private readonly IReviewQuestionsRepository _reviewQuestionsRepository;

        public ReviewFormService(IFormRepository formRepository,
            IReviewsRepository reviewsRepository,
            ICompetencyRepository competencyRepository,
            ICriteriaRepository criteriaRepository,
            VertexERPDbContext vertexERPDbContext,
            IReviewQuestionsRepository reviewQuestionsRepository)
        {
            _formRepository = formRepository;
            _reviewsRepository = reviewsRepository;
            _competencyRepository = competencyRepository;
            _criteriaRepository = criteriaRepository;
            _vertexERPDbContext = vertexERPDbContext;
            _reviewQuestionsRepository = reviewQuestionsRepository;
        }
        public async Task<string> CreateOrEditReviewForm(FormStatus formStatus, ReviewFormCreationDTO reviewForm, string loggedInUserId)
        {
            using (var transaction = _vertexERPDbContext.Database.BeginTransaction())
            {
                try
                {
                    if (reviewForm.Id > 0)
                    {
                        var formDetail = (await _formRepository.FindByCondition(f => f.Id == reviewForm.Id)).FirstOrDefault() ?? throw new BadRequestException("Form not found.");
                        bool isNameDuplicate = (await _formRepository.FindByCondition(p => p.Id != formDetail.Id && p.Name.ToLower() == reviewForm.Name.ToLower())).Any();
                        if (isNameDuplicate) throw new BadRequestException("Duplicate Form Name.");

                        if (formDetail != null)
                        {
                            var reviewExists = (await _reviewsRepository.FindByCondition(r => r.FormId == formDetail.Id)).Any();
                            if (reviewExists) throw new BadRequestException("The form has already been sent to an employee and cannot be edited.");
                            var competencies = (await _competencyRepository.FindByCondition(c => c.FormId == formDetail.Id)).ToList();
                            var competencyIds = competencies.Select(c => c.Id).ToList();
                            var criterias = await _criteriaRepository.FindByCondition(cr => competencyIds.Contains(cr.CompetencyId));
                            var questions = await _reviewQuestionsRepository.FindByCondition(q => competencyIds.Contains(q.CompetencyId));
                            _competencyRepository.DeleteRange(competencies);
                            _criteriaRepository.DeleteRange(criterias);
                            _reviewQuestionsRepository.DeleteRange(questions);
                            await _competencyRepository.SaveChanges();
                            await _criteriaRepository.SaveChanges();
                            await _reviewQuestionsRepository.SaveChanges();
                        }
                        await SaveForm(formDetail, formStatus, reviewForm, loggedInUserId);
                        transaction.Commit();
                        if (formStatus == FormStatus.Saved) return "Form has been updated.";
                        else return "Form has been drafted.";
                    }
                    else
                    {
                        var formDetail = (await _formRepository.FindByCondition(p => p.Name.ToLower() == reviewForm.Name.ToLower())).FirstOrDefault();
                        if (formDetail != null)
                        {
                            throw new BadRequestException("Duplicate Form Name.");
                        }
                        await SaveForm(formDetail, formStatus, reviewForm, loggedInUserId);
                        transaction.Commit();
                        if (formStatus == FormStatus.Saved) return "Form has been created.";
                        else return "Form has been drafted.";
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw ex;
                }
            }
        }

        private async Task SaveForm(Domain.Entities.Form? formDetail, FormStatus formStatus, ReviewFormCreationDTO reviewForm, string loggedInUserId)
        {
            Form form = formDetail;
            if (formDetail == null)
            {
                form = new Form()
                {
                    Name = reviewForm.Name,
                    Status = formStatus,
                    CreatedBy = loggedInUserId,
                    CreatedOn = DateTimeOffset.Now
                };
                await _formRepository.Create(form);
                await _formRepository.SaveChanges();
            }
            else
            {
                form.Name = reviewForm.Name;
                form.Status = formStatus;
                form.UpdatedBy = loggedInUserId;
                form.UpdatedOn = DateTimeOffset.Now;
                await _formRepository.Update(form);
                await _formRepository.SaveChanges();
            }
            foreach (var item in reviewForm.Competencies)
            {
                var competency = new Domain.Entities.Competency()
                {
                    Name = item.CompetencyName,
                    FormId = formDetail != null ? formDetail.Id : form.Id,
                    CreatedBy = loggedInUserId,
                    CreatedOn = DateTimeOffset.Now
                };
                await _competencyRepository.Create(competency);
                await _competencyRepository.SaveChanges();
                var criterias = new List<Domain.Entities.Criteria>();
                var questions = new List<Domain.Entities.ReviewQuestions>();
                foreach (var data in item.Criterias)
                {

                    if (data.QuestionType == CriteriaType.Linear)
                    {
                        if (data.Interval == 0)
                        {
                            throw new BadRequestException($"Interval should be more than 0 if the question type is linear.({data.Question})");
                        }
                        if (data.EndingScore < 1)
                        {
                            throw new BadRequestException($"Ending Score should be more than or equal to 1 if the question type is linear.({data.Question})");
                        }
                        if (data.Order < 1)
                        {
                            throw new BadRequestException($"Order should start from 1.");
                        }
                        if (data.StartingScore > 1)
                        {
                            throw new BadRequestException($"Starting Score should be either 0 or 1.({data.Question})");
                        }
                        criterias.Add(new Domain.Entities.Criteria()
                        {
                            Name = data.Question,
                            CompetencyId = competency.Id,
                            Order = data.Order,
                            StartingScore = data.StartingScore ?? 0,
                            Interval = data.Interval ?? 0.0m,
                            EndingScore = data.EndingScore ?? 0,
                            CreatedBy = loggedInUserId,
                            CreatedOn = DateTimeOffset.Now,
                            Description = string.Empty,
                            ForSupervisor = data.ForSupervisor,
                            IsRequired = data.IsRequired
                        });
                    }
                    else if (data.QuestionType == CriteriaType.Paragraph)
                    {
                        questions.Add(new Domain.Entities.ReviewQuestions()
                        {
                            Questions = data.Question,
                            CompetencyId = competency.Id,
                            Order = data.Order,
                            ForSupervisor = data.ForSupervisor,
                            IsRequired = data.IsRequired,
                            CreatedBy = loggedInUserId,
                            CreatedOn = DateTimeOffset.Now
                        });
                    }
                    else
                    {
                        throw new BadRequestException($"Invalid QuestionType for question({data.Question}).");
                    }
                }
                var duplicateOrders = criterias.Select(c => c.Order)
                        .Concat(questions.Select(q => q.Order))
                        .GroupBy(o => o)
                        .Where(g => g.Count() > 1)
                        .Select(g => g.Key)
                        .ToList();
                if (duplicateOrders.Any())
                {
                    throw new BadRequestException($"Duplicate order values found for {item.CompetencyName}: {string.Join(", ", duplicateOrders)}");
                }
                if (criterias.Any())
                {
                    await _criteriaRepository.AddRange(criterias);
                    await _criteriaRepository.SaveChanges();
                }
                if (questions.Any())
                {
                    await _reviewQuestionsRepository.AddRange(questions);
                    await _reviewQuestionsRepository.SaveChanges();
                }
            }
        }
        public async Task<List<FormDTO>> GetForms(FormStatus formStatus)
        {
            return (await _formRepository.FindByCondition(f => f.Status == formStatus)).Select(x => new FormDTO
            {
                Id = x.Id,
                Name = x.Name,
                CreatedOn = x.CreatedOn.HasValue ? DateOnly.FromDateTime(x.CreatedOn.Value.DateTime) : null,
                UpdatedOn = x.UpdatedOn.HasValue ? DateOnly.FromDateTime(x.UpdatedOn.Value.DateTime) : null
            }).ToList();
        }

        public async Task<string> Delete(string formName)
        {
            var form = (await _formRepository.FindByCondition(f => f.Name.ToLower() == formName.ToLower())).FirstOrDefault() ?? throw new BadRequestException("Form not found.");
            var isExisting = (await _reviewsRepository.FindByCondition(r => r.FormId == form.Id)).Any();
            if (isExisting) throw new BadRequestException("The form has already been sent to an employee and cannot be deleted.");
            using (var transaction = _vertexERPDbContext.Database.BeginTransaction())
            {
                try
                {
                    var competencies = (await _competencyRepository.FindByCondition(c => c.FormId == form.Id)).ToList();
                    var competencyIds = competencies.Select(c => c.Id).ToList();
                    var criterias = (await _criteriaRepository.FindByCondition(cr => competencyIds.Contains(cr.CompetencyId))).ExecuteDeleteAsync();
                    var questions = (await _reviewQuestionsRepository.FindByCondition(q => competencyIds.Contains(q.CompetencyId))).ExecuteDeleteAsync();
                    _competencyRepository.DeleteRange(competencies);
                    await _competencyRepository.SaveChanges();
                    await _formRepository.Delete(form);
                    await _formRepository.SaveChanges();
                    transaction.Commit();
                    return ($"{form.Name} form has been deleted.");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
