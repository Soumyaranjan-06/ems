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
    public class ProjectAdminController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly IProjectRequestService _projectRequestService;
        private readonly IEmployeeService _employeeService;
        private readonly ICheckInOutService _checkInOutService;
        private readonly IWorkingStatusService _workingStatusService;
        private readonly ILeaveApplicationService _leaveApplicationService;

        public ProjectAdminController(
            IProjectService projectService,
            IProjectRequestService projectRequestService,
            IEmployeeService employeeService,
            ICheckInOutService checkInOutService,
            IWorkingStatusService workingStatusService,
            ILeaveApplicationService leaveApplicationService)
        {
            _projectService = projectService;
            _projectRequestService = projectRequestService;
            _employeeService = employeeService;
            _checkInOutService = checkInOutService;
            _workingStatusService = workingStatusService;
            _leaveApplicationService = leaveApplicationService;
        }

        #region Talent Nexus - Employee Discovery & Assignment

        /// <summary>
        /// GET: api/projectadmin/talent-nexus/employees
        /// Search and discover employees with their current project assignments
        /// </summary>
        [HttpGet("talent-nexus/employees")]
        public async Task<ActionResult<ApiResponse<List<EmployeeSearchDto>>>> SearchEmployees(
            [FromQuery] string? name,
            [FromQuery] string? department,
            [FromQuery] bool? availableOnly)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "ProjectAdmin")
                    return Forbid();

                var employees = await _employeeService.GetAllAsync();
                var result = new List<EmployeeSearchDto>();

                foreach (var emp in employees)
                {
                    // Apply filters
                    if (!string.IsNullOrEmpty(name) && !emp.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (!string.IsNullOrEmpty(department) && !emp.DepartmentName.Contains(department, StringComparison.OrdinalIgnoreCase))
                        continue;

                    // Get employee's current projects
                    var projects = await _projectService.GetEmployeeProjectsAsync(emp.Id);
                    var isAvailable = projects.Count == 0;

                    if (availableOnly.HasValue && availableOnly.Value && !isAvailable)
                        continue;

                    result.Add(new EmployeeSearchDto
                    {
                        Id = emp.Id,
                        Name = emp.Name,
                        Email = emp.Email,
                        DepartmentName = emp.DepartmentName,
                        ProfileImageUrl = emp.ProfileImage,
                        CurrentProjects = projects.Select(p => p.Name).ToList(),
                        IsAvailable = isAvailable
                    });
                }

                return Ok(ApiResponse<List<EmployeeSearchDto>>.Success(result, "Employees retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<EmployeeSearchDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// POST: api/projectadmin/talent-nexus/assign
        /// Assign employee to project
        /// </summary>
        [HttpPost("talent-nexus/assign")]
        public async Task<ActionResult<ApiResponse<ProjectEmployeeDto>>> AssignEmployeeToProject([FromBody] AssignEmployeeToProjectDto dto)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "ProjectAdmin")
                    return Forbid();

                var result = await _projectService.AssignEmployeeToProjectAsync(dto.ProjectId, dto.EmployeeId);
                return Ok(ApiResponse<ProjectEmployeeDto>.Success(result, "Employee assigned to project successfully"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<ProjectEmployeeDto>.Error(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<ProjectEmployeeDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ProjectEmployeeDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// POST: api/projectadmin/talent-nexus/unassign
        /// Remove employee from project
        /// </summary>
        [HttpPost("talent-nexus/unassign")]
        public async Task<ActionResult<ApiResponse<object>>> UnassignEmployeeFromProject([FromBody] RemoveEmployeeFromProjectDto dto)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "ProjectAdmin")
                    return Forbid();

                var result = await _projectService.UnassignEmployeeFromProjectAsync(dto.ProjectId, dto.EmployeeId);
                
                if (!result)
                    return NotFound(ApiResponse<object>.Error("Assignment not found"));

                return Ok(ApiResponse<object>.Success(null, "Employee removed from project successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// GET: api/projectadmin/talent-nexus/employee/{employeeId}/projects
        /// View all projects assigned to a specific employee
        /// </summary>
        [HttpGet("talent-nexus/employee/{employeeId}/projects")]
        public async Task<ActionResult<ApiResponse<List<ProjectDto>>>> GetEmployeeProjects(int employeeId)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "ProjectAdmin")
                    return Forbid();

                var projects = await _projectService.GetEmployeeProjectsAsync(employeeId);
                return Ok(ApiResponse<List<ProjectDto>>.Success(projects, "Employee projects retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<ProjectDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        #endregion

        #region Project Requests Management

        /// <summary>
        /// GET: api/projectadmin/requests/pending
        /// View all pending project requests from employees
        /// </summary>
        [HttpGet("requests/pending")]
        public async Task<ActionResult<ApiResponse<List<ProjectRequestDto>>>> GetPendingRequests()
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "ProjectAdmin")
                    return Forbid();

                var requests = await _projectRequestService.GetPendingRequestsForProjectAdminAsync();
                return Ok(ApiResponse<List<ProjectRequestDto>>.Success(requests, "Pending requests retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<ProjectRequestDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// POST: api/projectadmin/requests/{requestId}/approve
        /// Approve a project request and assign employee to project
        /// </summary>
        [HttpPost("requests/{requestId}/approve")]
        public async Task<ActionResult<ApiResponse<ProjectRequestDto>>> ApproveRequest(int requestId)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "ProjectAdmin")
                    return Forbid();

                var projectAdminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var result = await _projectRequestService.ApproveRequestAsync(requestId, projectAdminId);

                if (result == null)
                    return NotFound(ApiResponse<ProjectRequestDto>.Error("Request not found"));

                return Ok(ApiResponse<ProjectRequestDto>.Success(result, "Request approved and employee assigned successfully"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<ProjectRequestDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ProjectRequestDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// POST: api/projectadmin/requests/{requestId}/reject
        /// Reject a project request
        /// </summary>
        [HttpPost("requests/{requestId}/reject")]
        public async Task<ActionResult<ApiResponse<ProjectRequestDto>>> RejectRequest(int requestId, [FromBody] RejectRequestDto dto)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "ProjectAdmin")
                    return Forbid();

                var projectAdminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var result = await _projectRequestService.RejectRequestAsync(requestId, projectAdminId, dto.RejectionReason);

                if (result == null)
                    return NotFound(ApiResponse<ProjectRequestDto>.Error("Request not found"));

                return Ok(ApiResponse<ProjectRequestDto>.Success(result, "Request rejected successfully"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<ProjectRequestDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ProjectRequestDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        #endregion

        #region WorkSphere - Employee Working Status

        /// <summary>
        /// GET: api/projectadmin/worksphere?date=2026-05-06
        /// View all employees' working status (same as Admin WorkSphere)
        /// </summary>
        [HttpGet("worksphere")]
        public async Task<ActionResult<ApiResponse<ProjectAdminWorkingStatusDto>>> GetWorkSphere([FromQuery] DateTime? date)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "ProjectAdmin")
                    return Forbid();

                var targetDate = date ?? DateTime.Today;
                var dashboard = new ProjectAdminWorkingStatusDto
                {
                    Date = targetDate,
                    Employees = new List<EmployeeWorkingStatusDto>()
                };

                // Get all employees
                var employees = await _employeeService.GetAllAsync();

                foreach (var emp in employees)
                {
                    var empStatus = new EmployeeWorkingStatusDto
                    {
                        EmployeeId = emp.Id,
                        EmployeeName = emp.Name,
                        Email = emp.Email,
                        DepartmentName = emp.DepartmentName,
                        ProfileImageUrl = emp.ProfileImage
                    };

                    // Get working status
                    var workingStatus = await _workingStatusService.GetEmployeeStatusAsync(emp.Id, targetDate);
                    if (workingStatus != null)
                    {
                        empStatus.WorkMode = workingStatus.Status;
                    }

                    // Get check-in/out data for the day
                    var checkIns = await _checkInOutService.GetEmployeeCheckInOutHistoryAsync(emp.Id, targetDate, targetDate);
                    if (checkIns != null && checkIns.Any())
                    {
                        empStatus.CheckInTime = checkIns.Min(c => c.CheckInTime);
                        empStatus.CheckOutTime = checkIns.Max(c => c.CheckOutTime);
                        empStatus.TotalHours = checkIns.Sum(c => c.TotalHours ?? 0);
                        empStatus.HasActiveCheckIn = checkIns.Any(c => c.CheckOutTime == null);
                        
                        // Update work mode based on check-in
                        if (string.IsNullOrEmpty(empStatus.WorkMode) || empStatus.WorkMode == "Absent")
                        {
                            var latestCheckIn = checkIns.OrderByDescending(c => c.CheckInTime).FirstOrDefault();
                            empStatus.WorkMode = latestCheckIn?.WorkLocation ?? "In Office";
                        }
                    }

                    // Get leave status for the day
                    var leaves = await _leaveApplicationService.GetEmployeeLeaveHistoryAsync(emp.Id);
                    var todayLeave = leaves.FirstOrDefault(l => 
                        l.FromDate.Date <= targetDate.Date && 
                        l.ToDate.Date >= targetDate.Date &&
                        l.Status == "Approved");
                    
                    if (todayLeave != null)
                    {
                        empStatus.OnLeave = true;
                        empStatus.LeaveReason = todayLeave.Reason;
                        empStatus.WorkMode = "On Leave";
                    }

                    // Get assigned projects
                    var projects = await _projectService.GetEmployeeProjectsAsync(emp.Id);
                    if (projects.Any())
                    {
                        empStatus.ProjectName = string.Join(", ", projects.Select(p => p.Name));
                    }

                    // Set default work mode if still empty
                    if (string.IsNullOrEmpty(empStatus.WorkMode))
                    {
                        empStatus.WorkMode = "Absent";
                    }

                    dashboard.Employees.Add(empStatus);
                }

                // Calculate summary statistics
                dashboard.TotalEmployees = dashboard.Employees.Count;
                dashboard.PresentCount = dashboard.Employees.Count(e => e.CheckInTime.HasValue);
                dashboard.OnLeaveCount = dashboard.Employees.Count(e => e.OnLeave);
                dashboard.AbsentCount = dashboard.TotalEmployees - dashboard.PresentCount - dashboard.OnLeaveCount;
                dashboard.InOfficeCount = dashboard.Employees.Count(e => e.WorkMode == "In Office");
                dashboard.WorkFromHomeCount = dashboard.Employees.Count(e => e.WorkMode == "Work From Home");

                return Ok(ApiResponse<ProjectAdminWorkingStatusDto>.Success(dashboard, "WorkSphere data retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ProjectAdminWorkingStatusDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        #endregion

        #region Project Overview

        /// <summary>
        /// GET: api/projectadmin/projects
        /// View all projects with assigned employees
        /// </summary>
        [HttpGet("projects")]
        public async Task<ActionResult<ApiResponse<List<ProjectDto>>>> GetAllProjects()
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "ProjectAdmin")
                    return Forbid();

                var projects = await _projectService.GetAllProjectsAsync();
                return Ok(ApiResponse<List<ProjectDto>>.Success(projects, "Projects retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<ProjectDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// GET: api/projectadmin/projects/{projectId}
        /// View specific project with assigned employees
        /// </summary>
        [HttpGet("projects/{projectId}")]
        public async Task<ActionResult<ApiResponse<ProjectDto>>> GetProjectById(int projectId)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "ProjectAdmin")
                    return Forbid();

                var project = await _projectService.GetProjectByIdAsync(projectId);
                
                if (project == null)
                    return NotFound(ApiResponse<ProjectDto>.Error("Project not found"));

                return Ok(ApiResponse<ProjectDto>.Success(project, "Project retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ProjectDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// GET: api/projectadmin/projects/{projectId}/employees
        /// View all employees assigned to a specific project
        /// </summary>
        [HttpGet("projects/{projectId}/employees")]
        public async Task<ActionResult<ApiResponse<List<ProjectEmployeeDto>>>> GetProjectEmployees(int projectId)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "ProjectAdmin")
                    return Forbid();

                var employees = await _projectService.GetProjectEmployeesAsync(projectId);
                return Ok(ApiResponse<List<ProjectEmployeeDto>>.Success(employees, "Project employees retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<ProjectEmployeeDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        #endregion
    }

    public class RejectRequestDto
    {
        public string? RejectionReason { get; set; }
    }
}
