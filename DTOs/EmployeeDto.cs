
namespace EmployeeManagement.API.DTOs
{
    public class EmployeeDto
    {
        public int EmployeeId { get; set; }

        public string EmployeeCode { get; set; } = string.Empty;

        public string EmployeeName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Mobile { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        public DateOnly JoiningDate { get; set; }

        public decimal Salary { get; set; }

        public bool IsActive { get; set; }
    }
}
