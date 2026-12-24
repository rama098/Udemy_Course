using System.ComponentModel.DataAnnotations;

namespace Udemy_Learns.DTOs
{
    public class LoginDTO
    {
        public string email { get; set; } = "";
        
        public string password { get; set; } = "";
    }
}
