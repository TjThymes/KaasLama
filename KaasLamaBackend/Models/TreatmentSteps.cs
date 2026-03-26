using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KaasLamaBackend.Models
{
    public class TreatmentSteps
    {
        [Key]
        public Guid TreatmentSteps_ID { get; set; }
        [Required]
        public int StepNumber { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        public string Media_Type { get; set;  } = string.Empty;
        public string Media_URL { get; set; } = string.Empty;
        public bool Has_Game { get; set; } 

        [Required]
        [ForeignKey(nameof(ChildTreatment))]
        public Guid ChildTreatment_ID { get; set; }

        public ChildTreatment? ChildTreatment { get; set; }
    }
}
