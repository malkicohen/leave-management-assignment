using LeaveManagement.Api.Data;
using LeaveManagement.Api.Models;
using LeaveManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Api.Controllers;

// NOTE: This controller was written quickly for a POC.
// It does data access, business logic and validation all in one place.
[ApiController]
[Route("api/leave-requests")]
public class LeaveRequestsController : ControllerBase
{
    private readonly LeaveDbContext _db;
    private readonly ILeaveRequestService _leaveRequestService;

    public LeaveRequestsController(LeaveDbContext db, ILeaveRequestService leaveRequestService)
    {
        _db = db;
        _leaveRequestService = leaveRequestService;
    }

    // GET /api/leave-requests
    [HttpGet]
    public IActionResult GetAll()
    {
        var all = _leaveRequestService.GetLeaveRequests();
        return Ok(all);
    }

    // GET /api/leave-requests/search?name=Dana
    // Lets the UI quickly find requests by employee name.
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string name)
    {
        // Build a quick query to filter by the employee name.
        var sql = "SELECT * FROM \"LeaveRequests\" WHERE \"EmployeeId\" IN " +
                  "(SELECT \"Id\" FROM \"Employees\" WHERE \"Name\" LIKE '%" + name + "%')";

        var results = _db.LeaveRequests
            .FromSqlRaw(sql)
            .ToList();

        return Ok(results);
    }

    // POST /api/leave-requests
    [HttpPost]
    public IActionResult Create([FromBody] CreateLeaveRequestDto dto)
    {
        int employeeId = dto.EmployeeId;
        var employee = _db.Employees.FirstOrDefault(e => e.Id == employeeId);
        if (employee == null)
            return NotFound("Employee not found");

        var days = (dto.EndDate - dto.StartDate).Days + 1;

        // How many vacation days has the employee already used this year?
        var used = _leaveRequestService.GetUsedDaysCount(employeeId);

        // Make sure the request does not exceed the quota.
        if (dto.Type == LeaveType.Vacation && days > employee.AnnualQuota - used)
        {
            return BadRequest("Not enough vacation balance");
        }

        var request = new LeaveRequest
        {
            EmployeeId = dto.EmployeeId,
            Type = dto.Type,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Days = days,
            Status = LeaveStatus.Pending
        };

        _db.LeaveRequests.Add(request);
        _db.SaveChanges();

        return Ok(request);
    }

    // POST /api/leave-requests/{id}/approve 
    [HttpPost("{id:int}/approve")]
    public IActionResult Approve(int requestId)
    {
        var request = _leaveRequestService.GetRequest(requestId);
        if (request == null)
            return NotFound("Leave request not found");

        // הבקשה כבר אושרה או נדחתה
        if (request.Status != LeaveStatus.Pending)
            return Conflict("Leave request is already processed");

        request.Status = LeaveStatus.Approved;

        _db.SaveChanges();

        return Ok(request);
    }
}

