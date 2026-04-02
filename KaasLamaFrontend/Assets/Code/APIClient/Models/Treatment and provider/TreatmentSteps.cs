using System;

public class TreatmentSteps
{
    public Guid TreatmentSteps_ID { get; set; }
    public int StepNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Media_Type { get; set;  } = string.Empty;
    public string Media_URL { get; set; } = string.Empty;
    public bool Has_Game { get; set; } 
    public Guid ChildTreatment_ID { get; set; }
    public ChildTreatment? ChildTreatment { get; set; }
}
