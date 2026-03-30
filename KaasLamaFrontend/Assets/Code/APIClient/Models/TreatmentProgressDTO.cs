using System;

namespace Assets.Code.APIClient.Models
{
    public class TreatmentProgressDto
    {
        public Guid TreatmentProgressId { get; set; }
        public Guid TreatmentStepId { get; set; }
        public int StepNumber { get; set; }
        public bool IsCompleted { get; set; }
    }
}
