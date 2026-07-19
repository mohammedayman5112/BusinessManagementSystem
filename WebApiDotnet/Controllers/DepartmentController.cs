using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiDotnet.DTOs;
using WebApiDotnet.Models;

namespace WebApiDotnet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        Context _context;
        public DepartmentController(Context _Context)
        {
            _context = _Context;
        }
        [HttpGet("Count")]
        public IActionResult GetDepartmentDetails()
        {
            var data = _context.Departments.Include(d=>d.Emps).ToList();
            List<DeptWithEmpCountDTO> deptListDto = new List<DeptWithEmpCountDTO>();
            foreach (var dept in data)
            {
                DeptWithEmpCountDTO dto = new DeptWithEmpCountDTO
                {
                    Id = dept.Id,
                    Name = dept.name,
                    EmpCount = dept.Emps.Count
                };
                deptListDto.Add(dto);
            }
            return Ok(deptListDto);
        }
        [HttpGet]
        public IActionResult DisplayAllDepartment()
        {
            var data = _context.Departments.ToList();
            return Ok(data);
        }
        [HttpGet]
        [Route("{id:int}")]
        public IActionResult DisplayDepartmentById(int id)
        {
            var data = _context.Departments.FirstOrDefault(x => x.Id == id);
            if (data == null)
            {
                return NotFound();
            }
            return Ok(data);
        }
        [HttpPost]
        public IActionResult AddDepartment(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();
             return CreatedAtAction("DisplayDepartmentById", new { id = department.Id }, department);
        }
        [HttpPut("{id:int}")]
        public IActionResult UpdateDepartment(int id, Department department)
        {
            var data = _context.Departments.FirstOrDefault(x => x.Id == id);
            if (data == null)
            {
                return NotFound();
            }
            data.name = department.name;
            data.ManagerName = department.ManagerName;
            _context.SaveChanges();
            return NoContent();
        }


    }
}
