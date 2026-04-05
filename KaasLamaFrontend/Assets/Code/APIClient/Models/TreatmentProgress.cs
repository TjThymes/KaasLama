
using System;

public class TreatmentProgress
{
    public Guid TreatmentProgress_ID { get; set; }
    public Guid TreatmentSteps_ID { get; set; }
    public Guid User_ID { get; set; }
    public bool IsCompleted { get; set; }
}
