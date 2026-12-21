using LeaveManagement.Api.Data;
using LeaveManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Api.Services;

public class LeaveRequestService : ILeaveRequestService
{
    private readonly LeaveDbContext _db;

    public LeaveRequestService(LeaveDbContext db)
    {
        _db = db;
    }

    public List<LeaveRequest> GetLeaveRequests()
    {
        return _db.LeaveRequests
                       .Include(r => r.Employee)
                       .OrderByDescending(r => r.StartDate)
                       .ToList();
    }

    public int GetUsedDaysCount(int employeeId)
    {
        return _db.LeaveRequests
          .Where(r => r.EmployeeId == employeeId
                      && r.Type == LeaveType.Vacation
                      && r.Status == LeaveStatus.Approved)
          .Sum(r => r.Days);
    }

    public LeaveRequest GetRequest(int requestId)
    {
        return _db.LeaveRequests
              .FirstOrDefault(r => r.Id == requestId);

    }



}

