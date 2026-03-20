using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;

namespace KaasLamaBackend.Models
{
    public class ChildTreatment
    {
        [Key]
        public Guid ChildTreatment_ID { get; set; }
        [Required]
        public string ChildTreatmentName { get; set; }
        [ForeignKey("CareProviderID")]
        public Guid CareProvider_ID { get; set; }
    }
}
