using RoleBasedLeaveManagement.Models;

namespace RoleBasedLeaveManagement.Services
{
    public interface ILeaveService
    {
        Task<bool> CreateLeaveRequest(LeaveRequest leaveRequest);
        Task<List<LeaveRequest>> GetUserLeaveRequests(string userId);
        Task<List<LeaveRequest>> GetTeamLeaveRequests(string managerId);
        Task<bool> UpdateLeaveStatus(int leaveId, LeaveStatus status, string managerId, string comments);
        Task<AnalyticsViewModel> GetAnalytics();
    }
}
