using Ahmad_web_api.Models.Enum;
using System.ComponentModel.DataAnnotations;

namespace Ahmad_web_api.Models.Entity   
{
    public class Student
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]  
        [MaxLength(100)] 
        public string Username { get; set; } = string.Empty;

        [Required] 
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        public StudentStatus Status { get; set; }
            = StudentStatus.Active;
    }
}
