using EmployeeManagementPortal.Models;

namespace EmployeeManagementPortal.Repositories.Interfaces
{
    public class DepartmentRepository : IDepartmentRepository
    {
        public Task AddAsync(Department department)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(int departmentId)
        {
            throw new NotImplementedException();
        }

        public Task<List<Department>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Department> GetByIdAsync()
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Department department)
        {
            throw new NotImplementedException();
        }
    }
}
