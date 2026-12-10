
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private List<Employee> employees = new()
        {
            new Employee
            {
                Id = 1,
                Name = "Devaksh",
                Department = "IT",
                Designation = "Student",
                Salary = 1000000000
            },

            new Employee
            {
                Id = 2,
                Name = "Devakshi",
                Department = "IT",
                Designation = "Student",
                Salary = 1000000000
            },

            new Employee
            {
                Id = 3,
                Name = "Shreya",
                Department = "IT",
                Designation = "Student",
                Salary = 1000000000
            }
        };

        // Get all employees
        [HttpGet]
        public ActionResult<List<Employee>> GetAllEmployees()
        {
            return Ok(employees);
        }

        // Get employee by ID
        [HttpGet("{id}")]
        public ActionResult<Employee> GetEmployeeById(int id)
        {
            var employee = employees.FirstOrDefault(t => t.Id == id);

            if (employee == null)
            {
                return NotFound("Employee not Found");
            }

            return Ok(employee);
        }
    }
}