using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace RoleBasedLeaveManagement.Models
{
    public class User : IdentityUser
    {
        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        public string Role { get; set; }

        // For employees: who is their manager
        public string? ManagerId { get; set; }
        public virtual User? Manager { get; set; }

        // Navigation properties
        public virtual ICollection<LeaveRequest> LeaveRequests { get; set; }
        public virtual ICollection<User> TeamMembers { get; set; } // For managers
    }
}
