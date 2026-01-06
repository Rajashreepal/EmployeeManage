using EmployeeApi.Data;
using EmployeeManage.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Employees.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var emp = _context.Employees.Find(id);
            return emp == null ? NotFound() : Ok(emp);
        }

        //[HttpPost]
        //public IActionResult Create(Employee emp)
        //{
        //    _context.Employees.Add(emp);
        //    _context.SaveChanges();
        //    return Ok(emp);
        //}


        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] Employee emp)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Employees.Add(emp);
            await _context.SaveChangesAsync();

            return Ok(emp);
        }



        [HttpPut("{id}")]
        public IActionResult Update(int id, Employee emp)
        {
            var existing = _context.Employees.Find(id);
            if (existing == null) return NotFound();

            existing.Name = emp.Name;
            existing.Email = emp.Email;
            existing.Mobile = emp.Mobile;
            existing.Department = emp.Department;
            existing.Salary = emp.Salary;

            _context.SaveChanges();
            return Ok(existing);
        }



        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound();

            _context.Employees.Remove(emp);
            _context.SaveChanges();
            return Ok();
        }
    }
}

