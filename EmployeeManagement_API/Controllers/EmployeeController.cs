using EmployeeManagement_API.Models;
using EmployeeManagement_API.Repository;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement_API.Controllers
{
    [ApiController]
    [Route("Api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeController(IEmployeeRepository employeeRepository)
        {

            _employeeRepository = employeeRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetAllAsync()
        {
            var AllEmployees = await _employeeRepository.GetAllAsync();
            return Ok(AllEmployees);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetByIdAsync(int id)
        {

            var Employee = await _employeeRepository.GetByIdAsync(id);
            if (Employee == null)
            {
                return NotFound();
            }
            return Ok(Employee);
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee(Employee employee)
        {
            await _employeeRepository.AddEmployeeAsync(employee);
            //return Created();
            return CreatedAtAction(nameof(CreateEmployee), new { id = employee.Id }, employee);


        }

        [HttpPut]
        public async Task<ActionResult<Employee>> UpdateEmployee(Employee employee, int id)
        {
            if (id != employee.Id)
            {
                return BadRequest();
            }
            await _employeeRepository.UpdateEmployeeAsync(employee);

            return CreatedAtAction(nameof(CreateEmployee), new { id = employee.Id }, employee);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Employee>> UpdateEmployee(int id)
        {
            await _employeeRepository.DeleteEmployeeAsync(id);

            return Ok();
        }

    }
}
