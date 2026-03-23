namespace KaasLamaBackend.Data.Data_Transfer_Object
{
    public class TreatmentProgressDto
    {
        public Guid TreatmentProgressId { get; set; }
        public Guid TreatmentStepId { get; set; }
        public int StepNumber { get; set; }
        public bool IsCompleted { get; set; }
    }
}