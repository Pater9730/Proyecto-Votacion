using Microsoft.AspNetCore.Identity;

namespace P2.Models
{
    public class Usuario : IdentityUser<int>
    {

        public string fullname { get; set; } = string.Empty;
    }
}
    
