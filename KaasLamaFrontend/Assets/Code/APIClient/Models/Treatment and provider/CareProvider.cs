using System;
using System.Collections.Generic;

public class CareProvider
{
    public Guid CareProvider_ID { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<ChildTreatment> ChildTreatments { get; set; } = new List<ChildTreatment>();
}
