using System;
using System.ComponentModel.DataAnnotations;
namespace APIClient.Models
{
    public class RegisterRequestDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string ChildName { get; set; }
        public int ChildAge { get; set; }
        public Guid CareProviderId { get; set; }
        public int AvatarHead { get; set; }
        public int AvatarBody { get; set; }
        public Guid ChildTreatmentId { get; set; }
        public DateOnly StartDate { get; set; }
    }
}