using System.ComponentModel.DataAnnotations;

namespace KaasLamaBackend.Models
{
    public class CareProvider
    {
        [Key]
        public Guid CareProvider_ID { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;

        public ICollection<ChildTreatment> ChildTreatments { get; set; } = new List<ChildTreatment>();
    }
}
