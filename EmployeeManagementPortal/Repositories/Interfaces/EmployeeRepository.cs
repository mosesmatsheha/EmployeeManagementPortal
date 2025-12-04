using EmployeeManagementPortal.Data;
using EmployeeManagementPortal.Models;

namespace EmployeeManagementPortal.Repositories.Interfaces
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;
        public EmployeeRepository(AppDbContext context) 
        {
            _context = context;
        
        }
        public async Task AddAsync(Employee employee)
        {
            await _context.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int employeeId)
        {
            Employee employee = await _context.Employee.FindAsync(employeeId);
            _context.Employee.Remove(employee);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            await _context.Employee.ToListAsync();
            return new List<Employee>();
        }

        public Task<Employee> GetByIdAsync(int employeeId)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Employee employee)
        {
            throw new NotImplementedException();
        }
    }
}
