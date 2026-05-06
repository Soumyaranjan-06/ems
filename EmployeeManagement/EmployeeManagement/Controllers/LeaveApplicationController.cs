using EmployeeManagement.Models;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LeaveApplicationController : ControllerBase
    {
        private readonly ILeaveApplicationService _leaveApplicationService;
        private readonly IEmployeeService _employeeService;

        public LeaveApplicationController(ILeaveApplicationService leaveApplicationService, IEmployeeService employeeService)
        {
            _leaveApplicationService = leaveApplicationService;
            _employeeService = employeeService;
        }

        // POST: api/leaveapplication/apply
        // Employees can apply for leave (auto-approved)
        [HttpPost("apply")]
        public async Task<ActionResult<ApiResponse<LeaveApplicationDto>>> ApplyLeave([FromBody] ApplyLeaveDto request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                
                // Check if the employee exists
                var employee = await _employeeService.GetByIdAsync(userId);
                if (employee == null)
                    return NotFound(ApiResponse<LeaveApplicationDto>.Error("Employee not found"));

                var leave = await _leaveApplicationService.ApplyLeaveAsync(userId, request.FromDate, request.ToDate, request.Reason);

                var dto = MapToDto(leave);

                return Ok(ApiResponse<LeaveApplicationDto>.Success(dto, "Leave application submitted and auto-approved successfully"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<LeaveApplicationDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<LeaveApplicationDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        // GET: api/leaveapplication/history
        [HttpGet("history")]
        public async Task<ActionResult<ApiResponse<List<LeaveApplicationDto>>>> GetHistory()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var history = await _leaveApplicationService.GetEmployeeLeaveHistoryAsync(userId);

                var dtos = history.Select(MapToDto).ToList();

                return Ok(ApiResponse<List<LeaveApplicationDto>>.Success(dtos, "Leave history retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<LeaveApplicationDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        // GET: api/leaveapplication/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<LeaveApplicationDto>>> GetLeaveById(int id)
        {
            try
            {
                var leave = await _leaveApplicationService.GetLeaveByIdAsync(id);

                if (leave == null)
                {
                    return NotFound(ApiResponse<LeaveApplicationDto>.Error("Leave application not found"));
                }

                var dto = MapToDto(leave);

                return Ok(ApiResponse<LeaveApplicationDto>.Success(dto, "Leave application retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<LeaveApplicationDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        private LeaveApplicationDto MapToDto(LeaveApplication leave)
        {
            return new LeaveApplicationDto
            {
                Id = leave.Id,
                EmployeeId = leave.EmployeeId,
                EmployeeName = leave.Employee?.Name ?? "",
                EmployeeEmail = leave.Employee?.Email ?? "",
                DepartmentName = leave.Employee?.Department?.Name,
                FromDate = leave.FromDate,
                ToDate = leave.ToDate,
                Reason = leave.Reason,
                Status = leave.Status,
                AppliedAt = leave.AppliedAt,
                ApprovedBy = leave.ApprovedBy,
                ApprovedByName = leave.Approver?.Name,
                ApprovedAt = leave.ApprovedAt
            };
        }
    }
}



