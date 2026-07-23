using Microsoft.EntityFrameworkCore;
using VertexERP.Domain.Repositories;

namespace VertexERP.Service.PerformanceEvaluation
{
    public class PerformanceEvaluationService  : IPerformanceEvaluationService
    {
        private readonly IPerformanceEvaluationRepository _performanceEvaluationRepository;

        public PerformanceEvaluationService(IPerformanceEvaluationRepository performanceEvaluationRepository)
        {
            _performanceEvaluationRepository = performanceEvaluationRepository;
        }

        public async Task<dynamic> GetEmployeePerformanceEvaluation(int reviewId)
        {
            
            var performanceEvaluation = (await _performanceEvaluationRepository.FindByCondition(p=>p.ReviewId == reviewId))
                .Include(p=>p.Criteria)
                .Include(p=>p.Criteria.Competency).GroupBy(p => p.Criteria.Competency.Id).ToList();
            var result = performanceEvaluation.SelectMany(item => item.Select(p=> new
            {
                CompetencyId = p.Criteria.Competency.Id,
                CompetencyName = p.Criteria.Competency.Name,
                Criterias = item.Select(i=> new 
                {
                    CriteriaId = i.Criteria.Id,
                    CriteriaName = i.Criteria.Name,
                    Score = i.Criteria.EndingScore,
                    Self = i.SelfScore,
                    supervisor = i.SupervisorScore,
                }).ToList(),
            })).ToList();
            return result;
        }
    }
}
