
using EmployeeManagement.API.DapperRepositories;
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DapperEmployeesController : ControllerBase
    {
        private readonly DapperEmployeeRepository _repository;

        public DapperEmployeesController(
            DapperEmployeeRepository repository)
        {
            _repository = repository;
        }

        // 1. Get All Employees
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _repository.GetAllEmployeesAsync();

            return Ok(employees);
        }

        // 2. Get Employee By ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _repository.GetEmployeeByIdAsync(id);

            if (employee == null)
                return NotFound("Employee not found");

            return Ok(employee);
        }

        // 3. Create Employee
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(
            EmployeeCreateDto employeeDto)
        {
            var employee = new Employee
            {
                EmployeeCode = employeeDto.EmployeeCode,
                EmployeeName = employeeDto.EmployeeName,
                Email = employeeDto.Email,
                Mobile = employeeDto.Mobile,
                DepartmentId = employeeDto.DepartmentId,
                JoiningDate = employeeDto.JoiningDate,
                Salary = employeeDto.Salary,
                IsActive = employeeDto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                var employeeId =
                    await _repository.CreateEmployeeAsync(employee);

                return CreatedAtAction(
                    nameof(GetEmployeeById),
                    new { id = employeeId },
                    new
                    {
                        message = "Employee created successfully using Dapper.",
                        employeeId
                    });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 4. Update Employee
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(
            int id,
            EmployeeUpdateDto employeeDto)
        {
            var employee = new Employee
            {
                EmployeeCode = employeeDto.EmployeeCode,
                EmployeeName = employeeDto.EmployeeName,
                Email = employeeDto.Email,
                Mobile = employeeDto.Mobile,
                DepartmentId = employeeDto.DepartmentId,
                JoiningDate = employeeDto.JoiningDate,
                Salary = employeeDto.Salary,
                IsActive = employeeDto.IsActive
            };

            try
            {
                var updated =
                    await _repository.UpdateEmployeeAsync(id, employee);

                if (!updated)
                    return NotFound("Employee not found");

                return Ok("Employee updated successfully using Dapper.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 5. Delete Employee
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var deleted = await _repository.DeleteEmployeeAsync(id);

            if (!deleted)
                return NotFound("Employee not found");

            return Ok("Employee deleted successfully using Dapper.");
        }
    }
}





