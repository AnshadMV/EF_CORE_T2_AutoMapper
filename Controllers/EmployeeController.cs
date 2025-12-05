using AutoMapper;
using EF_CORE_T2_AutoMapper.Data;
using EF_CORE_T2_AutoMapper.DTOs;
using EF_CORE_T2_AutoMapper.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EF_CORE_T2_AutoMapper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public EmployeesController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // =======================
        // 1. Get ALL Employees
        // =======================
        // GET: api/employees
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees()
        {
            var employees = await _context.Employees.ToListAsync();

            // Lazy loading: Department will be loaded when mapped (Department.Name accessed)
            var employeeDtos = _mapper.Map<List<EmployeeDto>>(employees);

            return Ok(employeeDtos);
        }

        // =======================
        // 2. Get Employee by Id
        // =======================
        // GET: api/employees/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound(); // 404
            }

            var dto = _mapper.Map<EmployeeDto>(employee);
            return Ok(dto);   // 200
        }

        // =================================
        // 3. Filter Employees by Salary
        // =================================
        // GET: api/employees/by-salary?minSalary=30000&maxSalary=60000
        [HttpGet("by-salary")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployeesBySalary(
            [FromQuery] decimal? minSalary,
            [FromQuery] decimal? maxSalary)
        {
            var query = _context.Employees.AsQueryable();

            if (minSalary.HasValue)
            {
                query = query.Where(e => e.Salary >= minSalary.Value);
            }

            if (maxSalary.HasValue)
            {
                query = query.Where(e => e.Salary <= maxSalary.Value);
            }

            var employees = await query.ToListAsync();
            var result = _mapper.Map<List<EmployeeDto>>(employees);

            return Ok(result);
        }

        // =======================
        // 4. Add New Employee
        // =======================
        // POST: api/employees
        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> CreateEmployee(EmployeeCreateUpdateDto dto)
        {
            var employee = _mapper.Map<Employee>(dto);

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // 🔥 FIX: Load Department after save
            await _context.Entry(employee)
                          .Reference(e => e.Department)
                          .LoadAsync();

            var result = _mapper.Map<EmployeeDto>(employee);

            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, result);
        }


        // =======================
        // 5. Update Employee
        // =======================
        // PUT: api/employees/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeCreateUpdateDto dto)
        {
            var existingEmployee = await _context.Employees.FindAsync(id);

            if (existingEmployee == null)
            {
                return NotFound();
            }

            // Map DTO → existing entity
            _mapper.Map(dto, existingEmployee);

            await _context.SaveChangesAsync();

            return NoContent(); // 204
        }

        // =======================
        // 6. Delete Employee
        // =======================
        // DELETE: api/employees/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return NoContent();
        }



    }
}
