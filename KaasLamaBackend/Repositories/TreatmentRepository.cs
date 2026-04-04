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
        public async Task<bool> SetTreatmentCompletedAsync(Guid userId, Guid treatmentStepId, bool state)
        {
            var progress = await _context.treatmentProgresses
                .FirstOrDefaultAsync(tp => tp.User_ID == userId && tp.TreatmentSteps_ID == treatmentStepId);

            if (progress == null)
            {
                progress = new TreatmentProgress
                {
                    TreatmentProgress_ID = Guid.NewGuid(),
                    User_ID = userId,
                    TreatmentSteps_ID = treatmentStepId,
                    IsCompleted = state
                };

                await _context.treatmentProgresses.AddAsync(progress);
            }
            else
            {
                progress.IsCompleted = state;
            }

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

        #region Get all Steps in childtreatment
        public async Task<IEnumerable<TreatmentSteps>> GetAllStepsByChildTreatmentIdAsync(Guid childTreatmentId)
        {
            return await _context.treatmentSteps
                .Where(ts => ts.ChildTreatment_ID == childTreatmentId)
                .OrderBy(ts => ts.StepNumber)
                .ToListAsync();
        }
        #endregion

        #region Create Treatment Step
        public async Task<TreatmentSteps> CreateTreatmentStepAsync(TreatmentSteps treatmentStep)
        {
            treatmentStep.TreatmentSteps_ID = Guid.NewGuid();

            await _context.treatmentSteps.AddAsync(treatmentStep);
            await _context.SaveChangesAsync();

            return treatmentStep;
        }
        #endregion

        #region Remove Treatment Step
        public async Task<TreatmentSteps?> DeleteTreatmentStepAsync(Guid id)
        {
            var existingStep = await _context.treatmentSteps
                .FirstOrDefaultAsync(ts => ts.TreatmentSteps_ID == id);

            if (existingStep == null)
            {
                return null;
            }

            _context.treatmentSteps.Remove(existingStep);
            await _context.SaveChangesAsync();

            return existingStep;
        }
        #endregion

        #region Last Completed Step by userid
        public async Task<List<TreatmentProgress>> GetLastCompletedStepsByUserAsync(Guid userId)
        {
            var completedProgress = await _context.treatmentProgresses
                .Where(tp => tp.User_ID == userId && tp.IsCompleted)
                .ToListAsync();

            var treatmentStepIds = completedProgress
                .Select(tp => tp.TreatmentSteps_ID)
                .ToList();

            var treatmentSteps = await _context.treatmentSteps
                .Where(ts => treatmentStepIds.Contains(ts.TreatmentSteps_ID))
                .ToListAsync();

            var lastCompletedSteps = completedProgress
                .Join(
                    treatmentSteps,
                    progress => progress.TreatmentSteps_ID,
                    step => step.TreatmentSteps_ID,
                    (progress, step) => new { progress, step }
                )
                .GroupBy(x => x.step.ChildTreatment_ID)
                .Select(g => g
                    .OrderByDescending(x => x.step.StepNumber)
                    .First()
                    .progress)
                .ToList();

            return lastCompletedSteps;
        }
        #endregion




    }
}
         