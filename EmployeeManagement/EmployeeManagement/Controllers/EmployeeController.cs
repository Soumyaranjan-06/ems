using EmployeeManagement.Models;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Require authentication for all endpoints
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                // Both Admin and Employees can view all employees
                var data = await _service.GetAllAsync();
                return Ok(ApiResponse<IEnumerable<EmployeeDto>>.Success(data, "Employees retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<EmployeeDto>>.Error($"An error occurred: {ex.Message}"));
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var emp = await _service.GetByIdAsync(id);
            if (emp == null) 
                return NotFound(ApiResponse<EmployeeDto>.Error("Employee not found"));
            
            return Ok(ApiResponse<EmployeeDto>.Success(emp, "Employee retrieved successfully"));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] Employee employee, IFormFile profileImage, List<IFormFile> documents)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;

                // Only Admins can create employees
                if (userType != "Admin")
                {
                    return Forbid();
                }

                var result = await _service.CreateAsync(employee, profileImage, documents);
                return Ok(ApiResponse<EmployeeDto>.Success(result, "Employee created successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<EmployeeDto>.Error(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] Employee employee, IFormFile profileImage, List<IFormFile> documents)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;

                // Only Admins can update employees
                if (userType != "Admin")
                {
                    return Forbid();
                }

                var result = await _service.UpdateAsync(id, employee, profileImage, documents);
                if (result == null) 
                    return NotFound(ApiResponse<EmployeeDto>.Error("Employee not found"));
                
                return Ok(ApiResponse<EmployeeDto>.Success(result, "Employee updated successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<EmployeeDto>.Error(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;

                // Only Admins can delete employees
                if (userType != "Admin")
                {
                    return Forbid();
                }

                var deleted = await _service.DeleteAsync(id);
                if (!deleted) 
                    return NotFound(ApiResponse.Error("Employee not found"));
                return Ok(ApiResponse.Success("Employee deleted successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.Error($"An error occurred: {ex.Message}"));
            }
        }

        [HttpGet("departments")]
        public async Task<IActionResult> GetDepartments()
        {
            // Both Admin and Employees can view departments
            var departments = await _service.DepartmentList();
            return Ok(ApiResponse<IEnumerable<Department>>.Success(departments, "Departments retrieved successfully"));
        }
    }
}
