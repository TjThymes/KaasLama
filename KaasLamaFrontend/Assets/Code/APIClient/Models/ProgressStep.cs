using System;

public class ProgressStep
{
    public Guid TreatmentStep_Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Media_Type { get; set; } = string.Empty;
    public string Media_URL { get; set; } = string.Empty;
    public bool Has_Game { get; set; }
    public bool isCompleted { get; set; }
}