using AngularApp4.Server.Data;
using AngularApp4.Server.Models.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AngularApp4.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly MVCDemoDBContext mvcDemoDbContext;

        public EmployeesController(MVCDemoDBContext mvcDemoDbContext)
        {
            this.mvcDemoDbContext = mvcDemoDbContext;
        }

        [HttpGet(Name = "employees")]
        public IActionResult Index()
        {
            var employees = mvcDemoDbContext.Employees.ToArray();
            return Ok(employees);
        }
    }
}
