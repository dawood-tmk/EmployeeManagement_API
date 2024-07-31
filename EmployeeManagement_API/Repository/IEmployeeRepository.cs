using EmployeeManagement_API.Models;

namespace EmployeeManagement_API.Repository
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee?>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);

        Task AddEmployeeAsync(Employee employee);
        Task UpdateEmployeeAsync(Employee employee);

        Task DeleteEmployeeAsync(int id);

    }
}
