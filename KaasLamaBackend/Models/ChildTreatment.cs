using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;

namespace KaasLamaBackend.Models
{
    public class ChildTreatment
    {
        [Key]
        public Guid ChildTreatment_ID { get; set; }
        [Required]
        public string ChildTreatmentName { get; set; } = string.Empty;

        [ForeignKey(nameof(CareProvider))]
        public Guid CareProvider_ID { get; set; }
        [JsonIgnore]
        public CareProvider? CareProvider { get; set; }

        public ICollection<TreatmentSteps> TreatmentSteps { get; set; } = new List<TreatmentSteps>();
    }
}
    