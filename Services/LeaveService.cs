using RoleBasedLeaveManagement.Data;
using RoleBasedLeaveManagement.Models;
using Microsoft.EntityFrameworkCore;
namespace RoleBasedLeaveManagement.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly ApplicationDbContext _context;

        public LeaveService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateLeaveRequest(LeaveRequest leaveRequest)
        {
            try
            {
                _context.LeaveRequests.Add(leaveRequest);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<List<LeaveRequest>> GetUserLeaveRequests(string userId)
        {
            return await _context.LeaveRequests
                .Where(lr => lr.UserId == userId)
                .OrderByDescending(lr => lr.RequestDate)
                .ToListAsync();
        }

        public async Task<List<LeaveRequest>> GetTeamLeaveRequests(string managerId)
        {
            return await _context.LeaveRequests
                //.Include(lr => lr.User)
                //.Where(lr => lr.User.Id == managerId)
                .OrderByDescending(lr => lr.RequestDate)
                .ToListAsync();
        }

        public async Task<bool> UpdateLeaveStatus(int leaveId, LeaveStatus status, string managerId, string comments)
        {
            try
            {
                var leaveRequest = await _context.LeaveRequests.FindAsync(leaveId);
                if (leaveRequest == null) return false;

                leaveRequest.Status = status;
              //  leaveRequest.ReviewedById = managerId;
                leaveRequest.ReviewedDate = DateTime.Now;
                leaveRequest.Comments = comments;

                _context.LeaveRequests.Update(leaveRequest);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<AnalyticsViewModel> GetAnalytics()
        {
            var analytics = new AnalyticsViewModel
            {
                TotalEmployees = await _context.Users.CountAsync(u => u.Role == "Employee"),
                TotalLeaveRequests = await _context.LeaveRequests.CountAsync(),
                PendingRequests = await _context.LeaveRequests.CountAsync(lr => lr.Status == LeaveStatus.Pending),
                ApprovedRequests = await _context.LeaveRequests.CountAsync(lr => lr.Status == LeaveStatus.Approved),
                RejectedRequests = await _context.LeaveRequests.CountAsync(lr => lr.Status == LeaveStatus.Rejected),
                LeavesByType = await _context.LeaveRequests
                    .GroupBy(lr => lr.LeaveType)
                    .Select(g => new { Type = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.Type.ToString(), x => x.Count),
                RecentRequests = await _context.LeaveRequests
                    .Include(lr => lr.User)
                    .OrderByDescending(lr => lr.RequestDate)
                    .Take(10)
                    .ToListAsync()
            };

            return analytics;
        }
    }

}
