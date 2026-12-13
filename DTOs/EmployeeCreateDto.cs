
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.DTOs
{
    public class EmployeeCreateDto
    {
        [Required(ErrorMessage = "Employee code is required.")]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Employee name is required.")]
        [StringLength(150, MinimumLength = 2,
            ErrorMessage = "Employee name must be between 2 and 150 characters.")]
        public string EmployeeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile number is required.")]
        [RegularExpression(@"^[0-9]{10}$",
            ErrorMessage = "Mobile number must contain exactly 10 digits.")]
        public string Mobile { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a valid department.")]
        public int DepartmentId { get; set; }

        public DateOnly JoiningDate { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999.99",
            ErrorMessage = "Salary must be greater than zero.")]
        public decimal Salary { get; set; }

        public bool IsActive { get; set; } = true;
    }
}


