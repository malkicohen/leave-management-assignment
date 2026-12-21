using LeaveManagement.Api.Models;

namespace LeaveManagement.Api.Services;

public interface ILeaveRequestService
{
    List<LeaveRequest> GetLeaveRequests();
    LeaveRequest GetRequest(int requestId);
    int GetUsedDaysCount(int employeeId);
}

