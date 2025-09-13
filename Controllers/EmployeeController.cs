using GoogleSignInDemo.Models;
using GoogleSignInDemo.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GoogleSignInDemo.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        [HttpGet("GetAllEmployee")]
        public async Task<IActionResult> GetAllEmployee()
        {
            var emp = await _employeeRepository.GetAllEmployeesAsync();
            return View(emp);
        }

        [HttpGet("GetEmployeeById")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            if (id == null)
            {
                return BadRequest("Employee ID cannot be null.");
            }
            var emp = await _employeeRepository.GetEmployeeByIdAsync(id);
            if (emp == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }
            return View(emp);
        }

        [HttpGet("AddEmployee")]
        public async Task<IActionResult> AddEmployee()
        {
            return View();
        }

        [HttpPost("AddEmployee")]
        public async Task<IActionResult> AddEmployee(Employee emp)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Invalid Model");
            }
            await _employeeRepository.AddEmployeeAsync(emp);
            return RedirectToAction("GetAllEmployee");
        }

        [HttpGet("UpdateEmployee")]
        public async Task<IActionResult> UpdateEmployee(int id)
        {
            var emp = await _employeeRepository.GetEmployeeByIdAsync(id);
            if (emp == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }
            return View(emp);
        }

        [HttpPost("UpdateEmployee")]
        public async Task<IActionResult> UpdateEmployee(Employee emp)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Invalid Model");
            }
            await _employeeRepository.UpdateEmployeeAsync(emp);
            return RedirectToAction("GetAllEmployee");

        }
    }
}
