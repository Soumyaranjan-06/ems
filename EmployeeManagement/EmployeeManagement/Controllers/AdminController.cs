using EmployeeManagement.Models;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly IEmployeeService _employeeService;
        private readonly ICheckInOutService _checkInOutService;
        private readonly IWorkingStatusService _workingStatusService;
        private readonly ILeaveApplicationService _leaveApplicationService;

        public AdminController(
            IAdminService adminService,
            IEmployeeService employeeService,
            ICheckInOutService checkInOutService,
            IWorkingStatusService workingStatusService,
            ILeaveApplicationService leaveApplicationService)
        {
            _adminService = adminService;
            _employeeService = employeeService;
            _checkInOutService = checkInOutService;
            _workingStatusService = workingStatusService;
            _leaveApplicationService = leaveApplicationService;
        }

        // GET: api/admin
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<AdminDto>>>> GetAllAdmins()
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;

                // Only Admins can access this endpoint
                if (userType != "Admin")
                {
                    return Forbid();
                }

                var admins = await _adminService.GetAllAdminsAsync();

                var dtos = admins.Select(a => new AdminDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Email = a.Email,
                    Role = a.Role,
                    CreatedAt = a.CreatedAt,
                    UpdatedAt = a.UpdatedAt
                }).ToList();

                return Ok(ApiResponse<List<AdminDto>>.Success(dtos, "Admins retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<AdminDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        // GET: api/admin/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<AdminDto>>> GetAdminById(int id)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;

                // Only Admins can access this endpoint
                if (userType != "Admin")
                {
                    return Forbid();
                }

                var admin = await _adminService.GetAdminByIdAsync(id);

                if (admin == null)
                {
                    return NotFound(ApiResponse<AdminDto>.Error("Admin not found"));
                }

                var dto = new AdminDto
                {
                    Id = admin.Id,
                    Name = admin.Name,
                    Email = admin.Email,
                    CreatedAt = admin.CreatedAt,
                    UpdatedAt = admin.UpdatedAt
                };

                return Ok(ApiResponse<AdminDto>.Success(dto, "Admin retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<AdminDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        // POST: api/admin
        [HttpPost]
        public async Task<ActionResult<ApiResponse<AdminDto>>> CreateAdmin([FromBody] CreateAdminDto request)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;

                // Only Admins can create new admins
                if (userType != "Admin")
                {
                    return Forbid();
                }

                var admin = await _adminService.CreateAdminAsync(request.Name, request.Email, request.Password);

                var dto = new AdminDto
                {
                    Id = admin.Id,
                    Name = admin.Name,
                    Email = admin.Email,
                    CreatedAt = admin.CreatedAt,
                    UpdatedAt = admin.UpdatedAt
                };

                return CreatedAtAction(nameof(GetAdminById), new { id = admin.Id }, 
                    ApiResponse<AdminDto>.Success(dto, "Admin created successfully"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<AdminDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<AdminDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        // PUT: api/admin/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<AdminDto>>> UpdateAdmin(int id, [FromBody] UpdateAdminDto request)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;

                // Only Admins can update admins
                if (userType != "Admin")
                {
                    return Forbid();
                }

                var admin = await _adminService.UpdateAdminAsync(id, request.Name, request.Email, request.Password);

                if (admin == null)
                {
                    return NotFound(ApiResponse<AdminDto>.Error("Admin not found"));
                }

                var dto = new AdminDto
                {
                    Id = admin.Id,
                    Name = admin.Name,
                    Email = admin.Email,
                    CreatedAt = admin.CreatedAt,
                    UpdatedAt = admin.UpdatedAt
                };

                return Ok(ApiResponse<AdminDto>.Success(dto, "Admin updated successfully"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<AdminDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<AdminDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        // DELETE: api/admin/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteAdmin(int id)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;

                // Only Admins can delete admins
                if (userType != "Admin")
                {
                    return Forbid();
                }

                var result = await _adminService.DeleteAdminAsync(id);

                if (!result)
                {
                    return NotFound(ApiResponse<object>.Error("Admin not found"));
                }

                return Ok(ApiResponse<object>.Success(null, "Admin deleted successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.Error($"An error occurred: {ex.Message}"));
            }
        }

        // GET: api/admin/dashboard?date=2026-04-27
        [HttpGet("dashboard")]
        public async Task<ActionResult<ApiResponse<AdminDashboardDto>>> GetDashboard([FromQuery] DateTime? date)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;

                // Only Admins can access this endpoint
                if (userType != "Admin")
                {
                    return Forbid();
                }

                var targetDate = date ?? DateTime.Today;
                var dashboard = new AdminDashboardDto
                {
                    Date = targetDate,
                    Employees = new List<EmployeeDashboardDto>()
                };

                // Get all employees
                var employees = await _employeeService.GetAllAsync();

                foreach (var emp in employees)
                {
                    var empDashboard = new EmployeeDashboardDto
                    {
                        EmployeeId = emp.Id,
                        EmployeeName = emp.Name,
                        Email = emp.Email,
                        DepartmentName = emp.DepartmentName,
                        ProfileImage = emp.ProfileImage,
                        AssignedProjects = emp.AssignedProjects
                    };

                    // Get working status
                    var workingStatus = await _workingStatusService.GetEmployeeStatusAsync(emp.Id, targetDate);
                    if (workingStatus != null)
                    {
                        empDashboard.WorkingStatus = workingStatus.Status;
                        empDashboard.WorkingStatusRemarks = workingStatus.Remarks;
                    }

                    // Get check-in/out data for the day
                    var checkIns = await _checkInOutService.GetEmployeeCheckInOutHistoryAsync(emp.Id, targetDate, targetDate);
                    if (checkIns != null && checkIns.Any())
                    {
                        empDashboard.CheckInCount = checkIns.Count;
                        empDashboard.TotalHours = checkIns.Sum(c => c.TotalHours ?? 0);
                        empDashboard.FirstCheckIn = checkIns.Min(c => c.CheckInTime);
                        empDashboard.LastCheckOut = checkIns.Max(c => c.CheckOutTime);
                        empDashboard.HasActiveCheckIn = checkIns.Any(c => c.CheckOutTime == null);
                        
                        // Get work location from most recent check-in
                        var latestCheckIn = checkIns.OrderByDescending(c => c.CheckInTime).FirstOrDefault();
                        empDashboard.WorkLocation = latestCheckIn?.WorkLocation;
                    }

                    // Get leave status for the day
                    var leaves = await _leaveApplicationService.GetEmployeeLeaveHistoryAsync(emp.Id);
                    var todayLeave = leaves.FirstOrDefault(l => 
                        l.FromDate.Date <= targetDate.Date && 
                        l.ToDate.Date >= targetDate.Date &&
                        (l.Status == "Approved" || l.Status == "Auto-Approved"));
                    
                    if (todayLeave != null)
                    {
                        empDashboard.OnLeave = true;
                        empDashboard.LeaveReason = todayLeave.Reason;
                        empDashboard.LeaveStatus = todayLeave.Status;
                    }

                    dashboard.Employees.Add(empDashboard);
                }

                // Calculate summary statistics
                dashboard.TotalEmployees = dashboard.Employees.Count;
                dashboard.PresentCount = dashboard.Employees.Count(e => e.CheckInCount > 0);
                dashboard.OnLeaveCount = dashboard.Employees.Count(e => e.OnLeave);
                dashboard.AbsentCount = dashboard.TotalEmployees - dashboard.PresentCount - dashboard.OnLeaveCount;
                dashboard.InOfficeCount = dashboard.Employees.Count(e => e.WorkingStatus == "In Office" || e.WorkLocation == "In Office");
                dashboard.WorkFromHomeCount = dashboard.Employees.Count(e => e.WorkingStatus == "Work From Home" || e.WorkLocation == "Work From Home");

                return Ok(ApiResponse<AdminDashboardDto>.Success(dashboard, "Dashboard data retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<AdminDashboardDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        // GET: api/admin/employee-details/{id}?date=2026-04-27
        [HttpGet("employee-details/{id}")]
        public async Task<ActionResult<ApiResponse<EmployeeDetailedDashboardDto>>> GetEmployeeDetails(int id, [FromQuery] DateTime? date)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;

                // Only Admins can access this endpoint
                if (userType != "Admin")
                {
                    return Forbid();
                }

                var targetDate = date ?? DateTime.Today;
                var employee = await _employeeService.GetByIdAsync(id);

                if (employee == null)
                {
                    return NotFound(ApiResponse<EmployeeDetailedDashboardDto>.Error("Employee not found"));
                }

                var details = new EmployeeDetailedDashboardDto
                {
                    EmployeeId = employee.Id,
                    EmployeeName = employee.Name,
                    Email = employee.Email,
                    DepartmentName = employee.DepartmentName,
                    Date = targetDate,
                    AssignedProjects = employee.AssignedProjects
                };

                // Get working status
                var workingStatus = await _workingStatusService.GetEmployeeStatusAsync(id, targetDate);
                if (workingStatus != null)
                {
                    details.WorkingStatus = workingStatus.Status;
                    details.WorkingStatusRemarks = workingStatus.Remarks;
                }

                // Get all check-ins for the day
                var checkIns = await _checkInOutService.GetEmployeeCheckInOutHistoryAsync(id, targetDate, targetDate);
                details.CheckIns = checkIns.Select(c => new CheckInOutDetailDto
                {
                    Id = c.Id,
                    CheckInTime = c.CheckInTime,
                    CheckOutTime = c.CheckOutTime,
                    WorkLocation = c.WorkLocation,
                    TotalHours = c.TotalHours
                }).ToList();

                details.TotalHours = checkIns.Sum(c => c.TotalHours ?? 0);
                details.CheckInCount = checkIns.Count;

                // Get leave information
                var leaves = await _leaveApplicationService.GetEmployeeLeaveHistoryAsync(id);
                var todayLeave = leaves.FirstOrDefault(l => 
                    l.FromDate.Date <= targetDate.Date && 
                    l.ToDate.Date >= targetDate.Date);
                
                if (todayLeave != null)
                {
                    details.OnLeave = true;
                    details.LeaveReason = todayLeave.Reason;
                    details.LeaveStatus = todayLeave.Status;
                    details.LeaveFromDate = todayLeave.FromDate;
                    details.LeaveToDate = todayLeave.ToDate;
                }

                return Ok(ApiResponse<EmployeeDetailedDashboardDto>.Success(details, "Employee details retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<EmployeeDetailedDashboardDto>.Error($"An error occurred: {ex.Message}"));
            }
        }
    }

    public class AdminDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Admin";
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateAdminDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Admin"; // Default to Admin
    }

    public class UpdateAdminDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Password { get; set; } // Optional - only update if provided
        public string? Role { get; set; } // Optional - only update if provided
    }

    // Dashboard DTOs
    public class AdminDashboardDto
    {
        public DateTime Date { get; set; }
        public int TotalEmployees { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public int OnLeaveCount { get; set; }
        public int InOfficeCount { get; set; }
        public int WorkFromHomeCount { get; set; }
        public List<EmployeeDashboardDto> Employees { get; set; } = new();
    }

    public class EmployeeDashboardDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string? ProfileImage { get; set; }
        
        // Working Status
        public string? WorkingStatus { get; set; } // "In Office", "Work From Home", "On Leave"
        public string? WorkingStatusRemarks { get; set; }
        
        // Check-In/Out Info
        public int CheckInCount { get; set; }
        public decimal TotalHours { get; set; }
        public DateTime? FirstCheckIn { get; set; }
        public DateTime? LastCheckOut { get; set; }
        public bool HasActiveCheckIn { get; set; }
        public string? WorkLocation { get; set; }
        
        // Leave Info
        public bool OnLeave { get; set; }
        public string? LeaveReason { get; set; }
        public string? LeaveStatus { get; set; }
        
        // Project Info
        public List<string> AssignedProjects { get; set; } = new();
    }

    public class EmployeeDetailedDashboardDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        
        // Working Status
        public string? WorkingStatus { get; set; }
        public string? WorkingStatusRemarks { get; set; }
        
        // Check-In/Out Details
        public List<CheckInOutDetailDto> CheckIns { get; set; } = new();
        public decimal TotalHours { get; set; }
        public int CheckInCount { get; set; }
        
        // Leave Details
        public bool OnLeave { get; set; }
        public string? LeaveReason { get; set; }
        public string? LeaveStatus { get; set; }
        public DateTime? LeaveFromDate { get; set; }
        public DateTime? LeaveToDate { get; set; }
        
        // Project Info
        public List<string> AssignedProjects { get; set; } = new();
    }

    public class CheckInOutDetailDto
    {
        public int Id { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string? WorkLocation { get; set; }
        public decimal? TotalHours { get; set; }
    }
}


