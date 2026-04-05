using System;

public class UserInfoDto
    {
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Age { get; set; }
        public string ChildName { get; set; } = string.Empty;
        public int AvatarHead { get; set; }
        public int AvatarBody { get; set; }
        public string TreatmentDate { get; set; }
        public Guid CareProviderId { get; set; }
        public Guid ChildTreatmentId { get; set; }
}