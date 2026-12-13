
using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmployeeService _employeeService;

        public EmployeesController(
            ApplicationDbContext context,
            IEmployeeService employeeService)
        {
            _context = context;
            _employeeService = employeeService;
        }

        // GET: api/Employees
        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            return Ok(employees);
        }

        // GET: api/Employees/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
                return NotFound("Employee not found");

            return Ok(employee);
        }

        // GET: api/Employees/search?name=Arun
        [HttpGet("search")]
        public async Task<IActionResult> SearchEmployees(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Please provide an employee name to search.");

            var employees = await _context.Employees
                .Where(e => e.EmployeeName.Contains(name))
                .ToListAsync();

            return Ok(employees);
        }

        // GET: api/Employees/department/1
        [HttpGet("department/{departmentId:int}")]
        public async Task<IActionResult> GetEmployeesByDepartment(int departmentId)
        {
            var employees = await _context.Employees
                .Where(e => e.DepartmentId == departmentId)
                .ToListAsync();

            return Ok(employees);
        }

        // GET: api/Employees/status/true
        [HttpGet("status/{isActive:bool}")]
        public async Task<IActionResult> GetEmployeesByStatus(bool isActive)
        {
            var employees = await _context.Employees
                .Where(e => e.IsActive == isActive)
                .ToListAsync();

            return Ok(employees);
        }

        // GET: api/Employees/sort/name?descending=false
        [HttpGet("sort/name")]
        public async Task<IActionResult> SortEmployeesByName(bool descending = false)
        {
            var employees = descending
                ? await _context.Employees
                    .OrderByDescending(e => e.EmployeeName).ToListAsync()
                : await _context.Employees
                    .OrderBy(e => e.EmployeeName).ToListAsync();

            return Ok(employees);
        }

        // GET: api/Employees/sort/salary?descending=false
        [HttpGet("sort/salary")]
        public async Task<IActionResult> SortEmployeesBySalary(bool descending = false)
        {
            var employees = descending
                ? await _context.Employees
                    .OrderByDescending(e => e.Salary).ToListAsync()
                : await _context.Employees
                    .OrderBy(e => e.Salary).ToListAsync();

            return Ok(employees);
        }

        // GET: api/Employees/pagination?pageNumber=1&pageSize=10
        [HttpGet("pagination")]
        public async Task<IActionResult> GetEmployeesWithPagination(
            int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
                return BadRequest(
                    "Page number must be positive and page size must be between 1 and 100.");

            var totalRecords = await _context.Employees.CountAsync();

            var employees = await _context.Employees
                .OrderBy(e => e.EmployeeId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var response = new
            {
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(
                    (double)totalRecords / pageSize),
                Employees = employees
            };

            return Ok(response);
        }

        // POST: api/Employees
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(EmployeeCreateDto employeeDto)
        {
            try
            {
                var employee = await _employeeService
                    .CreateEmployeeAsync(employeeDto);

                return Ok(employee);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/Employees/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(
            int id, EmployeeUpdateDto employeeDto)
        {
            try
            {
                var employee = await _employeeService
                    .UpdateEmployeeAsync(id, employeeDto);

                if (employee == null)
                    return NotFound("Employee not found");

                return Ok(employee);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/Employees/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var deleted = await _employeeService.DeleteEmployeeAsync(id);

            if (!deleted)
                return NotFound("Employee not found");

            return Ok("Employee deleted successfully");
        }
    }
}







