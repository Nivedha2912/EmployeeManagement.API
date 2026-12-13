
using EmployeeManagement.API.DTOs;

namespace EmployeeManagement.API.Services
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetAllEmployeesAsync();

        Task<EmployeeDto?> GetEmployeeByIdAsync(int id);

        Task<EmployeeDto> CreateEmployeeAsync(EmployeeCreateDto employeeDto);

        Task<EmployeeDto?> UpdateEmployeeAsync(int id, EmployeeUpdateDto employeeDto);

        Task<bool> DeleteEmployeeAsync(int id);
    }
}
