
using EmployeeManagement.API.Data;
using EmployeeManagement.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DepartmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Departments
        // Retrieve all departments
        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await _context.Departments.ToListAsync();

            return Ok(departments);
        }

        // GET: api/Departments/4
        // Retrieve department by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            var department = await _context.Departments.FindAsync(id);

            if (department == null)
            {
                return NotFound("Department not found");
            }

            return Ok(department);
        }

        // POST: api/Departments
        // Create a new department
        [HttpPost]
        public async Task<IActionResult> CreateDepartment(Department department)
        {
            _context.Departments.Add(department);

            await _context.SaveChangesAsync();

            return Ok(department);
        }

        // PUT: api/Departments/4
        // Update existing department
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(int id, Department department)
        {
            var existingDepartment = await _context.Departments.FindAsync(id);

            if (existingDepartment == null)
            {
                return NotFound("Department not found");
            }

            existingDepartment.DepartmentName = department.DepartmentName;
            existingDepartment.IsActive = department.IsActive;

            await _context.SaveChangesAsync();

            return Ok(existingDepartment);
        }

        // DELETE: api/Departments/4
        // Delete department
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.DepartmentId == id);

            if (department == null)
            {
                return NotFound("Department not found");
            }

            if (department.Employees.Any())
            {
                return BadRequest(
                    "Cannot delete this department because employees are assigned to it.");
            }

            _context.Departments.Remove(department);

            await _context.SaveChangesAsync();

            return Ok("Department deleted successfully");
        }
    }
}


