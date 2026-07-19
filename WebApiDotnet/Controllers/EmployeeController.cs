using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiDotnet.DTOs;
using WebApiDotnet.Models;

namespace WebApiDotnet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        Context _context;
        public EmployeeController(Context _Context)
        {
            _context = _Context;
        }
        [HttpGet("{id:int}")]
        public IActionResult DisplayEmployeeById(int id)
        {
            Employee emp = _context.Employees.FirstOrDefault(x => x.Id == id);
            generalResponse generalResponse = new generalResponse();
            if (emp != null)
            {
               generalResponse.IsSuccess = true;
                generalResponse.Data = emp;
            }
            else
            {
                generalResponse.IsSuccess = false;
                generalResponse.Data = "Employee not found";
            }
            return Ok(generalResponse);

        }
    }
}
