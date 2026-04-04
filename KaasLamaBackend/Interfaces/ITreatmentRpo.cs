using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Models;
namespace KaasLamaBackend.Interfaces
{
    public interface ITreatmentRepository
    {
        Task<List<TreatmentProgressDto>> GetUserTreatmentProgressAsync(Guid userid);
        Task<TreatmentSteps> GetTreatmentStepAsync(Guid treatmentStepId);
        Task<bool> SetTreatmentCompletedAsync(Guid userId, Guid treatmentStepId, bool state);
        Task<ChildTreatment> CreateTreatmentAsync(ChildTreatment treatment);
        Task<IEnumerable<TreatmentSteps>> GetAllStepsByChildTreatmentIdAsync(Guid childTreatmentId);
        Task<TreatmentSteps> CreateTreatmentStepAsync(TreatmentSteps treatmentStep);
        Task<TreatmentSteps?> DeleteTreatmentStepAsync(Guid id);
        Task<List<TreatmentProgress>> GetLastCompletedStepsByUserAsync(Guid userId);

        Task<bool> FirstStepCompleteAsync(Guid userId, Guid treatmentId);
    }
}
