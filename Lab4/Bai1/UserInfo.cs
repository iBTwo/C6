using System.ComponentModel.DataAnnotations;

namespace Bai1
{
    public class UserInfo
    {
        [Key]
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
}
