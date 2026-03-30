
using System.ComponentModel.DataAnnotations;

namespace KaasLamaBackend.Data.Data_Transfer_Object
{
    
        public class LoginRequestDto
        {
            [Required]
            public string Email { get; set; } = string.Empty;

            [Required]
            public string Password { get; set; } = string.Empty;
        }
    }
