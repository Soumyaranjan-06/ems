using EmployeeManagement.Models;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // All authenticated employees can access
    public class WorkingStatusController : ControllerBase
    {
        private readonly IWorkingStatusService _service;
        private readonly IEmployeeService _employeeService;

        public WorkingStatusController(IWorkingStatusService service, IEmployeeService employeeService)
        {
            _service = service;
            _employeeService = employeeService;
        }

        /// <summary>
        /// Get all working statuses for today (Admin and Employees can view)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var statuses = await _service.GetAllStatusesAsync();
                return Ok(ApiResponse<IEnumerable<WorkingStatusDto>>.Success(statuses, "Working statuses retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<WorkingStatusDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// Get working status for the logged-in employee
        /// </summary>
        [HttpGet("my-team")]
        public async Task<IActionResult> GetMyTeamStatus([FromQuery] DateTime? date)
        {
            try
            {
                // This endpoint is deprecated since Manager/Associate roles are removed
                // Return empty list for backward compatibility
                return Ok(ApiResponse<List<WorkingStatusDto>>.Success(new List<WorkingStatusDto>(), "Team working status feature is no longer available"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<WorkingStatusDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// Get working statuses by specific date (Admin and Employees can view)
        /// </summary>
        [HttpGet("by-date")]
        public async Task<IActionResult> GetByDate([FromQuery] DateTime date)
        {
            try
            {
                var statuses = await _service.GetStatusesByDateAsync(date);
                return Ok(ApiResponse<IEnumerable<WorkingStatusDto>>.Success(statuses, "Working statuses retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<WorkingStatusDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        // GET: api/workingstatus/my-status
        [HttpGet("my-status")]
        public async Task<IActionResult> GetMyStatus([FromQuery] DateTime? date)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var targetDate = date ?? DateTime.Today;
                
                var status = await _service.GetEmployeeStatusAsync(userId, targetDate);
                
                return Ok(ApiResponse<WorkingStatusDto?>.Success(status, status == null ? "No working status found for this date" : "Working status retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<WorkingStatusDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// Update own working status
        /// </summary>
        [HttpPost("my-status")]
        public async Task<IActionResult> UpdateMyStatus([FromBody] UpdateMyWorkingStatusDto dto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                
                var createDto = new CreateWorkingStatusDto
                {
                    EmployeeId = userId,
                    Status = dto.Status,
                    Date = dto.Date,
                    Remarks = dto.Remarks
                };

                // Check if status already exists
                var existingStatus = await _service.GetEmployeeStatusAsync(userId, dto.Date);
                
                WorkingStatusDto result;
                if (existingStatus != null)
                {
                    // Update existing
                    var updateDto = new UpdateWorkingStatusDto
                    {
                        Status = dto.Status,
                        Date = dto.Date,
                        Remarks = dto.Remarks
                    };
                    result = await _service.UpdateStatusAsync(existingStatus.Id, updateDto);
                }
                else
                {
                    // Create new
                    result = await _service.CreateStatusAsync(createDto);
                }
                
                return Ok(ApiResponse<WorkingStatusDto>.Success(result, "Working status updated successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<WorkingStatusDto>.Error(ex.Message));
            }
        }
        /// <summary>
        /// Get working status for a specific employee (Admin and Employees can view)
        /// </summary>
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetEmployeeStatus(int employeeId, [FromQuery] DateTime date)
        {
            try
            {
                var status = await _service.GetEmployeeStatusAsync(employeeId, date);
                if (status == null)
                    return NotFound(ApiResponse<WorkingStatusDto>.Error("Status not found for this employee on this date"));
                
                return Ok(ApiResponse<WorkingStatusDto>.Success(status, "Working status retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<WorkingStatusDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// Create a new working status (Admin only)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateWorkingStatusDto dto)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;

                // Only Admins can access this endpoint
                if (userType != "Admin")
                {
                    return Forbid();
                }

                var result = await _service.CreateStatusAsync(dto);
                return Ok(ApiResponse<WorkingStatusDto>.Success(result, "Working status created successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<WorkingStatusDto>.Error(ex.Message));
            }
        }

        /// <summary>
        /// Update an existing working status (Admin only)
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateWorkingStatusDto dto)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;

                // Only Admins can access this endpoint
                if (userType != "Admin")
                {
                    return Forbid();
                }

                var result = await _service.UpdateStatusAsync(id, dto);
                if (result == null)
                    return NotFound(ApiResponse<WorkingStatusDto>.Error("Working status not found"));
                
                return Ok(ApiResponse<WorkingStatusDto>.Success(result, "Working status updated successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<WorkingStatusDto>.Error(ex.Message));
            }
        }

        /// <summary>
        /// Delete a working status (Admin only)
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;

                // Only Admins can access this endpoint
                if (userType != "Admin")
                {
                    return Forbid();
                }

                var deleted = await _service.DeleteStatusAsync(id);
                if (!deleted)
                    return NotFound(ApiResponse.Error("Working status not found"));
                
                return Ok(ApiResponse.Success("Working status deleted successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.Error($"An error occurred: {ex.Message}"));
            }
        }
    }
}
