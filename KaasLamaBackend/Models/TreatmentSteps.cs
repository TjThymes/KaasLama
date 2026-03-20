using System.ComponentModel.DataAnnotations;

namespace KaasLamaBackend.Models
{
    public class TreatmentSteps
    {
        [Key]
        public Guid TreatmentSteps_ID { get; set; }
        [Required]
        public int StepNumber { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        public string Media_Type { get; set;  }
        public string Media_URL { get; set; }
        public bool Has_Game { get; set; }
    }
}
