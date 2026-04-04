using System;

namespace APIClient.Models
{
    public class UserInfoDto
    {
        public string UserId { get; set; }
        public string Username { get; set; }
        public string ChildName { get; set; }
        public int Age { get; set; }
        public int AvatarHead { get; set; }
        public int AvatarBody { get; set; }
        public DateTime TreatmentDate { get; set; }
        public Guid CareProviderId { get; set; }
        public Guid ChildTreatmentId { get; set; }
    }
}