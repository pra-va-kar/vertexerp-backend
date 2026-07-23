namespace VertexERP.Service.PerformanceEvaluation
{
    public interface IPerformanceEvaluationService
    {
        Task<dynamic> GetEmployeePerformanceEvaluation(int reviewId);
    }
}
