using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public class ChildTreatment
{
    public Guid ChildTreatment_ID { get; set; }
    public string ChildTreatmentName { get; set; } = string.Empty;
    public Guid CareProvider_ID { get; set; }
    public CareProvider? CareProvider { get; set; }

    public ICollection<TreatmentSteps> TreatmentSteps { get; set; } = new List<TreatmentSteps>();
}
    