using EmployeeManagementPortal.Models;

namespace EmployeeManagementPortal.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        Task <Employee> GetByIdAsync(int employeeId);
        IQueryable<List<Employee>>  GetAllAsync();
        Task AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(int employeeId);
    }
}
