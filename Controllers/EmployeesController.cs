using Employee_API.Data;
using Employee_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext db;
        public EmployeesController(AppDbContext _db)
        {
            db = _db;
        }
        [HttpGet("GetEmployees")]
        public async Task<ActionResult<IEnumerable<Employees>>> GetAllEmployees()
        {
            return await db.Employee.
                         OrderByDescending(x => x.EmployeeId).ToListAsync();
        }
        [HttpGet("GetEmployees/{id}")]
        public async Task<ActionResult<Employees>> GetEmpById(int? id)
        {
            if (id == null)
            {
                return BadRequest(string.Empty);
            }
            var data = await db.Employee.FindAsync(id);
            if (data == null)
            {
                return NotFound();
            }
            return Ok(data);
        }
        [HttpPost("AddEmployee")]
        public async Task<ActionResult<Employees>> AddEmployee(Employees employee)
        {
            if (employee == null)
            {
                return BadRequest();
            }
            if (ModelState.IsValid)
            {
                db.Employee.Add(employee);
            }
            await db.SaveChangesAsync();
            return Ok();
        }
        [HttpPut("EditEmployee/{id}")]
        public async Task<ActionResult<Employees>> EditEmployee(Employees employee, int? id)
        {
            if (employee == null)
            {
                return BadRequest();
            }
            if (ModelState.IsValid)
            {
                if (id == null)
                {
                    return BadRequest();
                }
                var data = db.Employee.AsNoTracking().Where(x => x.EmployeeId == id).SingleOrDefault();
                if (data == null)
                {
                    return NotFound();
                }
                if (id == employee.EmployeeId)
                {
                    try
                    {
                        db.Employee.Update(employee);
                    }
                    catch (Exception ex)
                    {
                        string msg = ex.Message;
                        return BadRequest(msg);
                    }
                    await db.SaveChangesAsync();
                    return NoContent();
                }
                return BadRequest();
            }
            return BadRequest();
        }
        [HttpDelete("DeleteEmployee/{id}")]
        public async Task<ActionResult<Employees>> DeleteEmployee(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var data = db.Employee.AsNoTracking().Where(x=>x.EmployeeId == id).SingleOrDefault();
            if (data != null)
            {
                try
                {
                    db.Employee.Remove(data);
                }
                catch(Exception ex)
                {
                    string msg = ex.Message;
                    return BadRequest(msg);
                }
                await db.SaveChangesAsync();
                return NoContent();
            }
            return NotFound();
        }
    }
}
