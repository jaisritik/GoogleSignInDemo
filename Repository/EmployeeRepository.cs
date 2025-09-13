using GoogleSignInDemo.ApplicationDb;
using GoogleSignInDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace GoogleSignInDemo.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        public EmployeeRepository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }
        public async Task AddEmployeeAsync(Employee employee)
        {
            await _applicationDbContext.Employees.AddAsync(employee);
            await _applicationDbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            var employees = await _applicationDbContext.Employees.ToListAsync();
            return employees;
        }

        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            var employee = await _applicationDbContext.Employees.Where(a=> a.Id == id).FirstOrDefaultAsync();
            return employee!;
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            var emp = await GetEmployeeByIdAsync(employee.Id);
            if(emp != null)
            {
                emp.Name = employee.Name;
                emp.Email = employee.Email;
                emp.DOB = employee.DOB;
                _applicationDbContext.Employees.Update(emp);
                await _applicationDbContext.SaveChangesAsync();
            }
            else
            {
                throw new Exception("Employee not found");
            }
        }
    }
}
