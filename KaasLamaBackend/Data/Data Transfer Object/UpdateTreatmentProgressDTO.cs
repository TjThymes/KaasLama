namespace KaasLamaBackend.Data.Data_Transfer_Object
{
    public class UpdateTreatmentProgressDto
    {
        public Guid TreatmentStepId { get; set; }
        public bool State { get; set; }
    }
}
