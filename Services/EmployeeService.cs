
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Repositories;

namespace EmployeeManagement.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
        {
            var employees = await _repository.GetAllEmployeesAsync();

            return employees.Select(e => MapToDto(e)).ToList();
        }

        public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _repository.GetEmployeeByIdAsync(id);

            return employee == null ? null : MapToDto(employee);
        }

        public async Task<EmployeeDto> CreateEmployeeAsync(EmployeeCreateDto employeeDto)
        {
            if (!await _repository.DepartmentExistsAsync(employeeDto.DepartmentId))
                throw new InvalidOperationException("Department does not exist.");

            if (await _repository.EmployeeCodeExistsAsync(employeeDto.EmployeeCode))
                throw new InvalidOperationException("Employee code already exists.");

            if (await _repository.EmailExistsAsync(employeeDto.Email))
                throw new InvalidOperationException("Email address already exists.");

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

            var created = await _repository.AddEmployeeAsync(employee);

            return MapToDto(created);
        }

        public async Task<EmployeeDto?> UpdateEmployeeAsync(int id, EmployeeUpdateDto employeeDto)
        {
            var existingEmployee = await _repository.GetEmployeeByIdAsync(id);

            if (existingEmployee == null)
                return null;

            if (!await _repository.DepartmentExistsAsync(employeeDto.DepartmentId))
                throw new InvalidOperationException("Department does not exist.");

            if (await _repository.EmployeeCodeExistsAsync(employeeDto.EmployeeCode)
                && existingEmployee.EmployeeCode != employeeDto.EmployeeCode)
                throw new InvalidOperationException("Employee code already exists.");

            if (await _repository.EmailExistsAsync(employeeDto.Email)
                && existingEmployee.Email != employeeDto.Email)
                throw new InvalidOperationException("Email address already exists.");

            existingEmployee.EmployeeCode = employeeDto.EmployeeCode;
            existingEmployee.EmployeeName = employeeDto.EmployeeName;
            existingEmployee.Email = employeeDto.Email;
            existingEmployee.Mobile = employeeDto.Mobile;
            existingEmployee.DepartmentId = employeeDto.DepartmentId;
            existingEmployee.JoiningDate = employeeDto.JoiningDate;
            existingEmployee.Salary = employeeDto.Salary;
            existingEmployee.IsActive = employeeDto.IsActive;

            var updated = await _repository.UpdateEmployeeAsync(id, existingEmployee);

            return updated == null ? null : MapToDto(updated);
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            return await _repository.DeleteEmployeeAsync(id);
        }

        private static EmployeeDto MapToDto(Employee employee)
        {
            return new EmployeeDto
            {
                EmployeeId = employee.EmployeeId,
                EmployeeCode = employee.EmployeeCode,
                EmployeeName = employee.EmployeeName,
                Email = employee.Email,
                Mobile = employee.Mobile,
                DepartmentId = employee.DepartmentId,
                JoiningDate = employee.JoiningDate,
                Salary = employee.Salary,
                IsActive = employee.IsActive
            };
        }
    }
}

