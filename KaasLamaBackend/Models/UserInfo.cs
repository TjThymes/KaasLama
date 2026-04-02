using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
namespace KaasLamaBackend.Models
{
    public class UserInfo : IdentityUser
    //{
    //    [Key]
    //    public Guid User_ID { get; set; }
    //    [Required]
    //    public string Username { get; set; }
    //    [Required]
    //    public string Password_Hash { get; set; }
    //    [Required]
    //    public string EmailAdress { get; set; }
    //    [Required]
    //    public DateOnly TreatmentDate {  get; set; }
    //    [Required]
    //    public int Age { get; set; }
    //    [Required]
    //    public int AvatarHead { get; set; }
    //    [Required]
    //    public int AvatarBody { get; set; }
    //    [ForeignKey("CareProvider_ID")]
    //    public Guid CareProvider_ID { get; set; }
    //}
    
        {
        public DateOnly TreatmentDate { get; set; }
        public string ChildName { get; set; }
        public int Age { get; set; }
        public int AvatarHead { get; set; }
        public int AvatarBody { get; set; }

        [ForeignKey(nameof(CareProvider))]
        public Guid CareProvider_ID { get; set; }

        public CareProvider? CareProvider { get; set; }

        [Required]
        public Guid ChildTreatmentId { get; set; }

        [ForeignKey(nameof(ChildTreatmentId))]
        public ChildTreatment? ChildTreatment { get; set; }
    }

    }


