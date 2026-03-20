using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KaasLamaBackend.Models
{
    public class TreatmentProgress
    {
        [Key]
        public Guid TreatmentProgress_ID { get; set; }
        [ForeignKey("TreatmentSteps_ID")]
        public Guid TreatmentSteps_ID { get; set; }
        [ForeignKey("User_ID")]
        public Guid User_ID { get; set; }
        public bool IsCompleted { get; set; }
    }
}
