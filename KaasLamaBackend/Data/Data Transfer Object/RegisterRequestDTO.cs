using System.ComponentModel.DataAnnotations;

namespace KaasLamaBackend.Data.Data_Transfer_Object
{
    public class RegisterRequestDto
    {
        [Required]
        public string Email { get; set; } = string.Empty;
       
        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string ChildName { get; set; } = string.Empty;

        [Required]
        public int ChildAge { get; set; }

        [Required]
        public Guid CareProviderId { get; set; }

        [Required]
        public int AvatarHead { get; set; }

        [Required]
        public int AvatarBody { get; set; }

        [Required]
        public Guid ChildTreatmentId { get; set; }  

        [Required]
        public DateOnly StartDate { get; set; }
    }
}