using KaasLamaBackend.Data;
using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using KaasLamaBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace KaasLamaBackend.Repos
{
    public class TreatmentRepository : ITreatmentRepository
    {
        private readonly ApplicationDbContext _context;

        public TreatmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        #region Get User Total Treatment Progress
        public async Task<List<TreatmentProgressDto>> GetUserTreatmentProgressAsync(Guid userId)
        {
            return await _context.treatmentProgresses
                .Where(tp => tp.User_ID == userId)
                .Join(
                    _context.treatmentSteps,
                    progress => progress.TreatmentSteps_ID,
                    step => step.TreatmentSteps_ID,
                    (progress, step) => new TreatmentProgressDto
                    {
                        TreatmentProgressId = progress.TreatmentProgress_ID,
                        TreatmentStepId = progress.TreatmentSteps_ID,
                        StepNumber = step.StepNumber,
                        IsCompleted = progress.IsCompleted
                    })
                .OrderBy(x => x.StepNumber)
                .ToListAsync();
        }
        #endregion

        #region Get Last Treatment Step
        public async Task<TreatmentSteps?> GetTreatmentStepAsync(Guid treatmentStepId)
        {
            return await _context.treatmentSteps
                .FirstOrDefaultAsync(ts => ts.TreatmentSteps_ID == treatmentStepId);
        }
        #endregion

        #region Update UserTreatment Progress
        public async Task<bool> SetTreatmentCompletedAsync(Guid treatmentProgressId, bool state)
        {
            var progress = await _context.treatmentProgresses
                .FirstOrDefaultAsync(tp => tp.TreatmentProgress_ID == treatmentProgressId);

            if (progress == null)
                return false;

            progress.IsCompleted = state;
            await _context.SaveChangesAsync();

            return true;
        }
        #endregion

        #region Create a child treatment

        public async Task<ChildTreatment> CreateTreatmentAsync(ChildTreatment treatment)
        {
            treatment.ChildTreatment_ID = Guid.NewGuid();
            await _context.ChildTreatments.AddAsync(treatment);
            await _context.SaveChangesAsync();
            return treatment;
        }

        #endregion
    }
}
         