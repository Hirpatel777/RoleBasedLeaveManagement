using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace RoleBasedLeaveManagement.Models
{
    public class LeaveRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }
        [NotMapped]
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        [Display(Name = "Leave Type")]
        public LeaveType LeaveType { get; set; }

        [Required]
        public string Reason { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.Now;

        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;

        //public string ReviewedById { get; set; }
        //[ForeignKey("ReviewedById")]
        //public virtual User ReviewedBy { get; set; }

        public DateTime? ReviewedDate { get; set; }

        public string Comments { get; set; }

    }

    public enum LeaveType
    {
        Vacation,
        Sick,
        Personal,
        Bereavement,
        Other
    }

    public enum LeaveStatus
    {
        Pending,
        Approved,
        Rejected
    }
}
