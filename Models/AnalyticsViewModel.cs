namespace RoleBasedLeaveManagement.Models
{
    public class AnalyticsViewModel
    {
        public int TotalEmployees { get; set; }
        public int TotalLeaveRequests { get; set; }
        public int PendingRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int RejectedRequests { get; set; }
        public Dictionary<string, int> LeavesByType { get; set; }
        public List<LeaveRequest> RecentRequests { get; set; }
    }
}
