using EmployeeManagement.Models;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EmployeeManagement.Controllers
{
    [Route("api/employee/projects")]
    [ApiController]
    [Authorize]
    public class EmployeeProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly IProjectRequestService _projectRequestService;

        public EmployeeProjectController(IProjectService projectService, IProjectRequestService projectRequestService)
        {
            _projectService = projectService;
            _projectRequestService = projectRequestService;
        }

        #region Project Pulse - View & Request Projects

        /// <summary>
        /// GET: api/employee/projects/available
        /// View all available projects
        /// </summary>
        [HttpGet("available")]
        public async Task<ActionResult<ApiResponse<List<ProjectDto>>>> GetAvailableProjects()
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Employee")
                    return Forbid();

                var projects = await _projectService.GetAllProjectsAsync();
                return Ok(ApiResponse<List<ProjectDto>>.Success(projects, "Available projects retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<ProjectDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// GET: api/employee/projects/my-projects
        /// View employee's assigned projects
        /// </summary>
        [HttpGet("my-projects")]
        public async Task<ActionResult<ApiResponse<List<ProjectDto>>>> GetMyProjects()
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Employee")
                    return Forbid();

                var employeeId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var projects = await _projectService.GetEmployeeProjectsAsync(employeeId);
                
                return Ok(ApiResponse<List<ProjectDto>>.Success(projects, "Your projects retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<ProjectDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// POST: api/employee/projects/request
        /// Submit project request (single project)
        /// </summary>
        [HttpPost("request")]
        public async Task<ActionResult<ApiResponse<ProjectRequestDto>>> SubmitProjectRequest([FromBody] CreateProjectRequestDto dto)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Employee")
                    return Forbid();

                var employeeId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var request = await _projectRequestService.SubmitProjectRequestAsync(employeeId, dto.ProjectId, dto.RequestMessage);
                
                return Ok(ApiResponse<ProjectRequestDto>.Success(request, "Project request submitted successfully"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<ProjectRequestDto>.Error(ex.Message));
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
        /// POST: api/employee/projects/request-multiple
        /// Submit multiple project requests at once
        /// </summary>
        [HttpPost("request-multiple")]
        public async Task<ActionResult<ApiResponse<List<ProjectRequestDto>>>> SubmitMultipleProjectRequests([FromBody] SubmitMultipleProjectRequestsDto dto)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Employee")
                    return Forbid();

                var employeeId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var requests = await _projectRequestService.SubmitMultipleProjectRequestsAsync(employeeId, dto.ProjectIds, dto.RequestMessage);
                
                return Ok(ApiResponse<List<ProjectRequestDto>>.Success(requests, $"{requests.Count} project request(s) submitted successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<ProjectRequestDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// GET: api/employee/projects/my-requests
        /// Track all project requests (Pending, Approved, Rejected)
        /// </summary>
        [HttpGet("my-requests")]
        public async Task<ActionResult<ApiResponse<List<ProjectRequestDto>>>> GetMyRequests()
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Employee")
                    return Forbid();

                var employeeId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var requests = await _projectRequestService.GetEmployeeRequestsAsync(employeeId);
                
                return Ok(ApiResponse<List<ProjectRequestDto>>.Success(requests, "Your project requests retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<ProjectRequestDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// GET: api/employee/projects/my-requests/pending
        /// Get only pending requests
        /// </summary>
        [HttpGet("my-requests/pending")]
        public async Task<ActionResult<ApiResponse<List<ProjectRequestDto>>>> GetMyPendingRequests()
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Employee")
                    return Forbid();

                var employeeId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var allRequests = await _projectRequestService.GetEmployeeRequestsAsync(employeeId);
                var pendingRequests = allRequests.Where(r => r.Status == "Pending").ToList();
                
                return Ok(ApiResponse<List<ProjectRequestDto>>.Success(pendingRequests, "Your pending requests retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<ProjectRequestDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// GET: api/employee/projects/request/{requestId}
        /// Get specific request details
        /// </summary>
        [HttpGet("request/{requestId}")]
        public async Task<ActionResult<ApiResponse<ProjectRequestDto>>> GetRequestById(int requestId)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Employee")
                    return Forbid();

                var employeeId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var request = await _projectRequestService.GetRequestByIdAsync(requestId);
                
                if (request == null)
                    return NotFound(ApiResponse<ProjectRequestDto>.Error("Request not found"));

                // Ensure employee can only view their own requests
                if (request.EmployeeId != employeeId)
                    return Forbid();

                return Ok(ApiResponse<ProjectRequestDto>.Success(request, "Request retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ProjectRequestDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        #endregion
    }

    public class SubmitMultipleProjectRequestsDto
    {
        public List<int> ProjectIds { get; set; } = new();
        public string? RequestMessage { get; set; }
    }
}
