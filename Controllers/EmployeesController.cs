using EmployeeAdminPortal.Data;
using EmployeeAdminPortal.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAdminPortal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public EmployeesController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]   
        public IActionResult GetAllEmployees()
        {
            var allEmployees=dbContext.Employees.ToList();

            return Ok(allEmployees);
        }

        [HttpDelete("DeleteEmployees")]

        public async Task<IActionResult> DeleteEmployees(Guid Id)
        {
            var emp=await dbContext.Employees.FindAsync(Id);

            if (emp==null)
            {
                return BadRequest("emp is not present");
            }
            else
            {
                var a = 5;
                Console.WriteLine(a);
                dbContext.Employees.Remove(emp);

                await dbContext.SaveChangesAsync();

                return Ok(new {message="employee delete successfully"});
            }
        }

        [HttpPut("UpdateEmployee/{id}")]
        public async Task<IActionResult> UpdateEmployee(Guid id, [FromBody] Employee employee)
        {
            if (id != employee.Id)
            {
                return BadRequest(new { message = "Id mismatch" });
            }

            var existingEmployee = await dbContext.Employees
                .FirstOrDefaultAsync(e => e.Id == id);

            if (existingEmployee == null)
            {
                return NotFound(new { message = "Employee not found" });
            }

            existingEmployee.Name = employee.Name;
            existingEmployee.Email = employee.Email;
            existingEmployee.Phone = employee.Phone;
            existingEmployee.Salary = employee.Salary;

            await dbContext.SaveChangesAsync();

            return Ok(new { message = "Employee updated successfully" });
        }

        [HttpGet("GetEmployeesById")]

        public async Task<IActionResult> GetEmployeesById(Guid Id) {

            var empdata = await dbContext.Employees.FindAsync(Id);
            if (empdata == null)
            {
                return NotFound(new {message= "emp is not found" });
            }
            else
            {
                //my name is manish yadav
                return Ok(empdata);
            }
        }


    }
}
