using EmployeePortal.Data;
using EmployeePortal.Models;
using EmployeePortal.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeePortal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private ApplicationDbContext dbContext;
        public EmployeesController(ApplicationDbContext dbContext) {  //constructor which applications database is inserted
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetEmployees()
        {  // IActionResult is a generic return contract for ASP.NET Core controllers. It allows you to return different types of responses (e.g., Ok(list), NotFound(), BadRequest(), etc.).
            var allEmployess = dbContext.Employess.ToList();
            return Ok(allEmployess);  //Ok is an 200 response
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetSingleEmployee(Guid id) {
            var singleEmployee = dbContext.Employess.Find(id);
            if (singleEmployee is null) {   //we are checking the employee in this id is null
                return NotFound();                              
            }
            return Ok(singleEmployee);
        } 


        [HttpPost]
        public IActionResult AddEmployee(EmployeeDto AddEmployeeDto) //dto from frontend request body items and its types
        {
            var EmployeeEntity = new Employee()
            {
                Name = AddEmployeeDto.Name,
                Email = AddEmployeeDto.Email,
                Phone = AddEmployeeDto.Phone,
                Salary = AddEmployeeDto.Salary,
            };
            dbContext.Employess.Add(EmployeeEntity); //to add we need to convert dto into entities
            dbContext.SaveChanges();
            return Ok(EmployeeEntity);
        }

        [HttpPut]   //we are going to update an employee
        [Route("{id:guid}")]
        public IActionResult UpdateEmployee(Guid id, UpdateEmployeeDto employeeDto) {
            //we need to find which employee need to find
            var employeeToUpdate = dbContext.Employess.Find(id);
            if (employeeToUpdate is null)
            {   //we are checking the employee in this id is null
                return NotFound();
            }
            employeeToUpdate.Name = employeeDto.Name;
            employeeToUpdate.Email = employeeDto.Email;
            employeeToUpdate.Salary = employeeDto.Salary;
            employeeToUpdate.Phone = employeeDto.Phone;

            //to save the changes
            dbContext.SaveChanges();

            return Ok(employeeToUpdate);

        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteAnEmployee(Guid id) {
            var employeeToDelete = dbContext.Employess.Find(id);
            if (employeeToDelete is null)
            {   //we are checking the employee in this id is null
                return NotFound();
            }
            dbContext.Employess.Remove(employeeToDelete);
            //save changes
            dbContext.SaveChanges();
            return Ok();
        }

    }
}
