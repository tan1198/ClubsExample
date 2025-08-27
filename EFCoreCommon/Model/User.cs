using System.ComponentModel.DataAnnotations;

namespace EFCoreCommon.Model
{
    public class User : BaseEntity
    {
        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; }

        [StringLength(100)]
        public string FirstName { get; set; }

        [StringLength(100)]
        public string LastName { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime? LastLoginTime { get; set; }
    }
}