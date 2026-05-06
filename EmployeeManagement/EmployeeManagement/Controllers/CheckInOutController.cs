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
    public class CheckInOutController : ControllerBase
    {
        private readonly ICheckInOutService _checkInOutService;
        private readonly IEmployeeService _employeeService;

        public CheckInOutController(ICheckInOutService checkInOutService, IEmployeeService employeeService)
        {
            _checkInOutService = checkInOutService;
            _employeeService = employeeService;
        }

        // POST: api/checkinout/checkin
        [HttpPost("checkin")]
        public async Task<ActionResult<ApiResponse<CheckInOutDto>>> CheckIn([FromBody] CheckInRequestDto request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var checkIn = await _checkInOutService.CheckInAsync(userId, request.WorkLocation);

                var dto = new CheckInOutDto
                {
                    Id = checkIn.Id,
                    EmployeeId = checkIn.EmployeeId,
                    EmployeeName = checkIn.Employee?.Name ?? "",
                    Date = checkIn.Date,
                    CheckInTime = checkIn.CheckInTime,
                    CheckOutTime = checkIn.CheckOutTime,
                    WorkLocation = checkIn.WorkLocation,
                    TotalHours = checkIn.TotalHours,
                    Status = checkIn.CheckOutTime.HasValue ? "Checked Out" : "Checked In"
                };

                return Ok(ApiResponse<CheckInOutDto>.Success(dto, "Check-in successful"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<CheckInOutDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<CheckInOutDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        // POST: api/checkinout/checkout
        [HttpPost("checkout")]
        public async Task<ActionResult<ApiResponse<CheckInOutDto>>> CheckOut()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var checkOut = await _checkInOutService.CheckOutAsync(userId);

                if (checkOut == null)
                {
                    return NotFound(ApiResponse<CheckInOutDto>.Error("No check-in record found for today"));
                }

                var dto = new CheckInOutDto
                {
                    Id = checkOut.Id,
                    EmployeeId = checkOut.EmployeeId,
                    EmployeeName = checkOut.Employee?.Name ?? "",
                    Date = checkOut.Date,
                    CheckInTime = checkOut.CheckInTime,
                    CheckOutTime = checkOut.CheckOutTime,
                    WorkLocation = checkOut.WorkLocation,
                    TotalHours = checkOut.TotalHours,
                    Status = "Checked Out"
                };

                return Ok(ApiResponse<CheckInOutDto>.Success(dto, "Check-out successful"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<CheckInOutDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<CheckInOutDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        // GET: api/checkinout/today
        [HttpGet("today")]
        public async Task<ActionResult<ApiResponse<CheckInOutDto>>> GetTodayStatus()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var checkInOut = await _checkInOutService.GetTodayCheckInOutAsync(userId);

                if (checkInOut == null)
                {
                    return Ok(ApiResponse<CheckInOutDto>.Success(null, "No check-in record for today"));
                }

                var dto = new CheckInOutDto
                {
                    Id = checkInOut.Id,
                    EmployeeId = checkInOut.EmployeeId,
                    EmployeeName = checkInOut.Employee?.Name ?? "",
                    Date = checkInOut.Date,
                    CheckInTime = checkInOut.CheckInTime,
                    CheckOutTime = checkInOut.CheckOutTime,
                    WorkLocation = checkInOut.WorkLocation,
                    TotalHours = checkInOut.TotalHours,
                    Status = checkInOut.CheckOutTime.HasValue ? "Checked Out" : "Checked In"
                };

                return Ok(ApiResponse<CheckInOutDto>.Success(dto, "Today's status retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<CheckInOutDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        // GET: api/checkinout/today/all
        // GET: api/checkinout/today/summary (alias)
        [HttpGet("today/all")]
        [HttpGet("today/summary")]
        public async Task<ActionResult<ApiResponse<TodayCheckInSummaryDto>>> GetTodayAllCheckIns()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var checkIns = await _checkInOutService.GetTodayAllCheckInsAsync(userId);
                var totalHours = await _checkInOutService.GetTodayTotalHoursAsync(userId);

                var checkInDtos = checkIns.Select(c => new CheckInOutDto
                {
                    Id = c.Id,
                    EmployeeId = c.EmployeeId,
                    EmployeeName = c.Employee?.Name ?? "",
                    Date = c.Date,
                    CheckInTime = c.CheckInTime,
                    CheckOutTime = c.CheckOutTime,
                    WorkLocation = c.WorkLocation,
                    TotalHours = c.TotalHours,
                    Status = c.CheckOutTime.HasValue ? "Checked Out" : "Checked In"
                }).ToList();

                var summary = new TodayCheckInSummaryDto
                {
                    CheckIns = checkInDtos,
                    TotalHoursToday = totalHours,
                    CheckInCount = checkIns.Count,
                    HasActiveCheckIn = checkIns.Any(c => c.CheckOutTime == null)
                };

                return Ok(ApiResponse<TodayCheckInSummaryDto>.Success(summary, "Today's check-ins retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<TodayCheckInSummaryDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        // GET: api/checkinout/history?fromDate=2024-01-01&toDate=2024-12-31
        [HttpGet("history")]
        public async Task<ActionResult<ApiResponse<List<CheckInOutDto>>>> GetHistory([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var history = await _checkInOutService.GetEmployeeCheckInOutHistoryAsync(userId, fromDate, toDate);

                var dtos = history.Select(c => new CheckInOutDto
                {
                    Id = c.Id,
                    EmployeeId = c.EmployeeId,
                    EmployeeName = c.Employee?.Name ?? "",
                    Date = c.Date,
                    CheckInTime = c.CheckInTime,
                    CheckOutTime = c.CheckOutTime,
                    WorkLocation = c.WorkLocation,
                    TotalHours = c.TotalHours,
                    Status = c.CheckOutTime.HasValue ? "Checked Out" : "Checked In"
                }).ToList();

                return Ok(ApiResponse<List<CheckInOutDto>>.Success(dtos, "History retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<CheckInOutDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        // GET: api/checkinout/team?date=2024-01-01
        [HttpGet("team")]
        public async Task<ActionResult<ApiResponse<List<CheckInOutDto>>>> GetTeamStatus([FromQuery] DateTime? date)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;

                // Only Admin can view all employees
                if (userType != "Admin")
                {
                    return Ok(ApiResponse<List<CheckInOutDto>>.Success(new List<CheckInOutDto>(), "Team status feature is no longer available for employees"));
                }

                var targetDate = date ?? DateTime.Today;
                
                // For admin, get all employees' check-in status
                var allEmployees = await _employeeService.GetAllAsync();
                var result = new List<CheckInOutDto>();

                foreach (var emp in allEmployees)
                {
                    var checkIns = await _checkInOutService.GetEmployeeCheckInOutHistoryAsync(emp.Id, targetDate, targetDate);
                    
                    foreach (var c in checkIns)
                    {
                        result.Add(new CheckInOutDto
                        {
                            Id = c.Id,
                            EmployeeId = c.EmployeeId,
                            EmployeeName = emp.Name,
                            Date = c.Date,
                            CheckInTime = c.CheckInTime,
                            CheckOutTime = c.CheckOutTime,
                            WorkLocation = c.WorkLocation,
                            TotalHours = c.TotalHours,
                            Status = c.CheckOutTime.HasValue ? "Checked Out" : "Checked In"
                        });
                    }
                }

                return Ok(ApiResponse<List<CheckInOutDto>>.Success(result, "Team status retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<CheckInOutDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }
    }

    public class CheckInRequestDto
    {
        public string WorkLocation { get; set; } = "In Office"; // "In Office" or "Work From Home"
    }

    public class TodayCheckInSummaryDto
    {
        public List<CheckInOutDto> CheckIns { get; set; } = new();
        public decimal TotalHoursToday { get; set; }
        public int CheckInCount { get; set; }
        public bool HasActiveCheckIn { get; set; }
    }
}



