using System;


    public class RegisterRequestDto
    {
        public string Email { get; set; } = string.Empty;
       
        public string Password { get; set; } = string.Empty;

        public string ChildName { get; set; } = string.Empty;

        public int ChildAge { get; set; }

        public Guid CareProviderId { get; set; }

        public int AvatarHead { get; set; }

        public int AvatarBody { get; set; }

        public Guid ChildTreatmentId { get; set; }  

        public string StartDate { get; set; }
    }