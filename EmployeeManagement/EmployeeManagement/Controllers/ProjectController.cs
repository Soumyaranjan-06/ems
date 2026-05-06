using EmployeeManagement.Models;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly IProjectAdminService _projectAdminService;

        public ProjectController(IProjectService projectService, IProjectAdminService projectAdminService)
        {
            _projectService = projectService;
            _projectAdminService = projectAdminService;
        }

        /// <summary>
        /// GET: api/project
        /// Get all projects (Admin only)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<ProjectDto>>>> GetAllProjects()
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Admin")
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
        /// GET: api/project/{id}
        /// Get project by ID (Admin only)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<ProjectDto>>> GetProjectById(int id)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Admin")
                    return Forbid();

                var project = await _projectService.GetProjectByIdAsync(id);
                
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
        /// POST: api/project
        /// Create new project (Admin only)
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<ProjectDto>>> CreateProject([FromBody] CreateProjectDto dto)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Admin")
                    return Forbid();

                var project = await _projectService.CreateProjectAsync(dto);
                return CreatedAtAction(nameof(GetProjectById), new { id = project.Id }, 
                    ApiResponse<ProjectDto>.Success(project, "Project created successfully"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<ProjectDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ProjectDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// PUT: api/project/{id}
        /// Update project (Admin only)
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<ProjectDto>>> UpdateProject(int id, [FromBody] UpdateProjectDto dto)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Admin")
                    return Forbid();

                var project = await _projectService.UpdateProjectAsync(id, dto);
                
                if (project == null)
                    return NotFound(ApiResponse<ProjectDto>.Error("Project not found"));

                return Ok(ApiResponse<ProjectDto>.Success(project, "Project updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ProjectDto>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// DELETE: api/project/{id}
        /// Delete project (Admin only)
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteProject(int id)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Admin")
                    return Forbid();

                var result = await _projectService.DeleteProjectAsync(id);
                
                if (!result)
                    return NotFound(ApiResponse<object>.Error("Project not found"));

                return Ok(ApiResponse<object>.Success(null, "Project deleted successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// GET: api/project/{projectId}/employees
        /// Get all employees assigned to a project (Admin only)
        /// </summary>
        [HttpGet("{projectId}/employees")]
        public async Task<ActionResult<ApiResponse<List<ProjectEmployeeDto>>>> GetProjectEmployees(int projectId)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Admin")
                    return Forbid();

                var employees = await _projectService.GetProjectEmployeesAsync(projectId);
                return Ok(ApiResponse<List<ProjectEmployeeDto>>.Success(employees, "Project employees retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<ProjectEmployeeDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// POST: api/project/assign
        /// Assign employee to project (Admin only)
        /// </summary>
        [HttpPost("assign")]
        public async Task<ActionResult<ApiResponse<ProjectEmployeeDto>>> AssignEmployee([FromBody] AssignEmployeeToProjectDto dto)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Admin")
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
        /// POST: api/project/unassign
        /// Remove employee from project (Admin only)
        /// </summary>
        [HttpPost("unassign")]
        public async Task<ActionResult<ApiResponse<object>>> UnassignEmployee([FromBody] RemoveEmployeeFromProjectDto dto)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Admin")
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
        /// GET: api/project/project-admins
        /// Get all project admins (Admin only)
        /// </summary>
        [HttpGet("project-admins")]
        public async Task<ActionResult<ApiResponse<List<ProjectAdminDto>>>> GetAllProjectAdmins()
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Admin")
                    return Forbid();

                var projectAdmins = await _projectAdminService.GetAllProjectAdminsAsync();
                return Ok(ApiResponse<List<ProjectAdminDto>>.Success(projectAdmins, "Project admins retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<ProjectAdminDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        /// <summary>
        /// POST: api/project/project-admins
        /// Create new project admin (Admin only)
        /// </summary>
        [HttpPost("project-admins")]
        public async Task<ActionResult<ApiResponse<ProjectAdminDto>>> CreateProjectAdmin([FromBody] CreateProjectAdminDto dto)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                if (userType != "Admin")
                    return Forbid();

                var projectAdmin = await _projectAdminService.CreateProjectAdminAsync(dto.Name, dto.Email, dto.Password);
                
                var result = new ProjectAdminDto
                {
                    Id = projectAdmin.Id,
                    Name = projectAdmin.Name,
                    Email = projectAdmin.Email,
                    Role = projectAdmin.Role,
                    ProfileImageUrl = projectAdmin.ProfileImageUrl,
                    IsActive = projectAdmin.IsActive,
                    CreatedAt = projectAdmin.CreatedAt,
                    UpdatedAt = projectAdmin.UpdatedAt,
                    ProjectCount = 0
                };

                return Ok(ApiResponse<ProjectAdminDto>.Success(result, "Project admin created successfully"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<ProjectAdminDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ProjectAdminDto>.Error($"An error occurred: {ex.Message}"));
            }
        }
    }
}
