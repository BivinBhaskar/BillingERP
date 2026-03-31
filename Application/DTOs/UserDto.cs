using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BillingERP.Application.DTOs
{
    public class UserDto
    {
        public int UserID { get; set; }

        [Required, MaxLength(50)]
        [DisplayName("User Name")]
        public string UserName { get; set; } = null!;

        [EmailAddress]
        public string? Email { get; set; }
        [DisplayName("Admin")]
        public bool IsAdmin { get; set; } = false;
        [DisplayName("Status")]
        public bool IsActive { get; set; } = true;
        [DisplayName("Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [MaxLength(100)]
        [DisplayName("Password")]
        public string? Password { get; set; }

        [DisplayName("Confirm Password")]
        public string? ConfirmPassword { get; set; }
        public int RoleID { get; set; }
    }
}

