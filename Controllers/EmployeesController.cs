using EmployeeAdminPortal.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using EmployeeAdminPortal.Models;
using EmployeeAdminPortal.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAdminPortal.Controllers
{
    //localhost:xxxx/api/employees
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        //type ctor and press tab to create a constructor
        // type ApplicationDbContext dbContext within the () 
        public EmployeesController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
                

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            //var allEmployees = dbContext.Employees.ToList();
            //return Ok(allEmployees);
            return Ok(dbContext.Employees.ToList());
        }

        //Get by id
        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetEmployeeById(Guid id)
        {
            var employee = dbContext.Employees.Find(id);

            if (employee is null)
            {
                return NotFound();
            }

            return Ok(employee);
        }

        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto addEmployeeDto)
        {
            var employeeEntity = new Employee()
            {
                Name = addEmployeeDto.Name,
                Email = addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salary = addEmployeeDto.Salary
            };

            dbContext.Employees.Add(employeeEntity); //This does not add the data yet

            dbContext.SaveChanges(); //Officially saved to database; you must call this method!

            return Ok(employeeEntity);
        }

        //use this to update an employee informatioon put means update
        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateEmployee(Guid id, UpdateEmployeeDto updateEmployeeDto)
        {
            var employeeEntity = dbContext.Employees.Find(id);

            if (employeeEntity is null)
            { 
                return NotFound();
            }

            employeeEntity.Name = updateEmployeeDto.Name;
            employeeEntity.Email = updateEmployeeDto.Email;
            employeeEntity.Phone = updateEmployeeDto.Phone;
            employeeEntity.Salary = updateEmployeeDto.Salary; //This does not add the data yet

            
            dbContext.SaveChanges(); //Officially saved to database; you must call this method!

            return Ok(employeeEntity);
        }

        //use this to update an employee informatioon put means update
        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult UpdateEmployee(Guid id)
        {
            var employeeEntity = dbContext.Employees.Find(id);

            if (employeeEntity is null)
            {
                return NotFound();
            }

            dbContext.Employees.Remove(employeeEntity);

            dbContext.SaveChanges(); //Officially saved to database; you must call this method!

            return Ok();
        }
    }
}
