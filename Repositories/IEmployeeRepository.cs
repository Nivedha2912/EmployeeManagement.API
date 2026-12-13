
using EmployeeManagement.API.Models;

namespace EmployeeManagement.API.Repositories
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllEmployeesAsync();
        Task<Employee?> GetEmployeeByIdAsync(int id);
        Task<Employee> AddEmployeeAsync(Employee employee);
        Task<Employee?> UpdateEmployeeAsync(int id, Employee employee);
        Task<bool> DeleteEmployeeAsync(int id);

        // Business logic checks
        Task<bool> DepartmentExistsAsync(int departmentId);
        Task<bool> EmployeeCodeExistsAsync(string employeeCode);
        Task<bool> EmailExistsAsync(string email);
    }
}


