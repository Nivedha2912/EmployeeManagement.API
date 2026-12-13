
using Dapper;
using EmployeeManagement.API.DataAccess;
using EmployeeManagement.API.Models;

namespace EmployeeManagement.API.DapperRepositories
{
    public class DapperEmployeeRepository
    {
        private readonly DapperContext _context;

        public DapperEmployeeRepository(DapperContext context)
        {
            _context = context;
        }

        // 1. Get All Employees
        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            const string sql = @"
                SELECT
                    ""EmployeeId"",
                    ""EmployeeCode"",
                    ""EmployeeName"",
                    ""Email"",
                    ""Mobile"",
                    ""DepartmentId"",
                    ""JoiningDate"",
                    ""Salary"",
                    ""IsActive"",
                    ""CreatedAt""
                FROM ""Employees""
                ORDER BY ""EmployeeId"";";

            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<Employee>(sql);
        }

        // 2. Get Employee By ID
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            const string sql = @"
                SELECT
                    ""EmployeeId"",
                    ""EmployeeCode"",
                    ""EmployeeName"",
                    ""Email"",
                    ""Mobile"",
                    ""DepartmentId"",
                    ""JoiningDate"",
                    ""Salary"",
                    ""IsActive"",
                    ""CreatedAt""
                FROM ""Employees""
                WHERE ""EmployeeId"" = @Id;";

            using var connection = _context.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<Employee>(
                sql,
                new { Id = id });
        }

        // 3. Check Department Exists
        private async Task<bool> DepartmentExistsAsync(
            int departmentId,
            Npgsql.NpgsqlConnection connection)
        {
            const string sql = @"
                SELECT EXISTS (
                    SELECT 1
                    FROM ""Departments""
                    WHERE ""DepartmentId"" = @DepartmentId
                );";

            return await connection.ExecuteScalarAsync<bool>(
                sql,
                new { DepartmentId = departmentId });
        }

        // 4. Create Employee
        public async Task<int> CreateEmployeeAsync(Employee employee)
        {
            using var connection = _context.CreateConnection();

            await connection.OpenAsync();

            // Check department
            if (!await DepartmentExistsAsync(
                employee.DepartmentId, connection))
            {
                throw new InvalidOperationException(
                    "Department does not exist.");
            }

            // Check duplicate employee code
            const string checkCodeSql = @"
                SELECT EXISTS (
                    SELECT 1
                    FROM ""Employees""
                    WHERE ""EmployeeCode"" = @EmployeeCode
                );";

            bool codeExists = await connection.ExecuteScalarAsync<bool>(
                checkCodeSql,
                new { employee.EmployeeCode });

            if (codeExists)
            {
                throw new InvalidOperationException(
                    "Employee code already exists.");
            }

            // Check duplicate email
            const string checkEmailSql = @"
                SELECT EXISTS (
                    SELECT 1
                    FROM ""Employees""
                    WHERE ""Email"" = @Email
                );";

            bool emailExists = await connection.ExecuteScalarAsync<bool>(
                checkEmailSql,
                new { employee.Email });

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "Email already exists.");
            }

            // Insert employee
            const string insertSql = @"
                INSERT INTO ""Employees""
                (
                    ""EmployeeCode"",
                    ""EmployeeName"",
                    ""Email"",
                    ""Mobile"",
                    ""DepartmentId"",
                    ""JoiningDate"",
                    ""Salary"",
                    ""IsActive"",
                    ""CreatedAt""
                )
                VALUES
                (
                    @EmployeeCode,
                    @EmployeeName,
                    @Email,
                    @Mobile,
                    @DepartmentId,
                    @JoiningDate,
                    @Salary,
                    @IsActive,
                    @CreatedAt
                )
                RETURNING ""EmployeeId"";";

            return await connection.ExecuteScalarAsync<int>(
                insertSql,
                employee);
        }

        // 5. Update Employee
        public async Task<bool> UpdateEmployeeAsync(
            int id,
            Employee employee)
        {
            using var connection = _context.CreateConnection();

            await connection.OpenAsync();

            // Check whether employee exists
            const string checkEmployeeSql = @"
                SELECT EXISTS (
                    SELECT 1
                    FROM ""Employees""
                    WHERE ""EmployeeId"" = @Id
                );";

            bool employeeExists = await connection.ExecuteScalarAsync<bool>(
                checkEmployeeSql,
                new { Id = id });

            if (!employeeExists)
                return false;

            // Check department
            if (!await DepartmentExistsAsync(
                employee.DepartmentId, connection))
            {
                throw new InvalidOperationException(
                    "Department does not exist.");
            }

            // Check duplicate employee code excluding current employee
            const string checkCodeSql = @"
                SELECT EXISTS (
                    SELECT 1
                    FROM ""Employees""
                    WHERE ""EmployeeCode"" = @EmployeeCode
                    AND ""EmployeeId"" <> @Id
                );";

            bool codeExists = await connection.ExecuteScalarAsync<bool>(
                checkCodeSql,
                new
                {
                    Id = id,
                    employee.EmployeeCode
                });

            if (codeExists)
            {
                throw new InvalidOperationException(
                    "Employee code already exists.");
            }

            // Check duplicate email excluding current employee
            const string checkEmailSql = @"
                SELECT EXISTS (
                    SELECT 1
                    FROM ""Employees""
                    WHERE ""Email"" = @Email
                    AND ""EmployeeId"" <> @Id
                );";

            bool emailExists = await connection.ExecuteScalarAsync<bool>(
                checkEmailSql,
                new
                {
                    Id = id,
                    employee.Email
                });

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "Email already exists.");
            }

            // Update employee
            const string updateSql = @"
                UPDATE ""Employees""
                SET
                    ""EmployeeCode"" = @EmployeeCode,
                    ""EmployeeName"" = @EmployeeName,
                    ""Email"" = @Email,
                    ""Mobile"" = @Mobile,
                    ""DepartmentId"" = @DepartmentId,
                    ""JoiningDate"" = @JoiningDate,
                    ""Salary"" = @Salary,
                    ""IsActive"" = @IsActive
                WHERE ""EmployeeId"" = @Id;";

            var rowsAffected = await connection.ExecuteAsync(
                updateSql,
                new
                {
                    Id = id,
                    employee.EmployeeCode,
                    employee.EmployeeName,
                    employee.Email,
                    employee.Mobile,
                    employee.DepartmentId,
                    employee.JoiningDate,
                    employee.Salary,
                    employee.IsActive
                });

            return rowsAffected > 0;
        }

        // 6. Delete Employee
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            const string sql = @"
                DELETE FROM ""Employees""
                WHERE ""EmployeeId"" = @Id;";

            using var connection = _context.CreateConnection();

            var rowsAffected = await connection.ExecuteAsync(
                sql,
                new { Id = id });

            return rowsAffected > 0;
        }
    }
}






