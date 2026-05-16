using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using practice_project.DAta;
using practice_project.Model;
using System.Net;

namespace practice_project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpController : ControllerBase
    {
        private readonly EmpDbcontext _dbContext;
        public EmpController(EmpDbcontext dbclass)
        {
            _dbContext = dbclass;
        }
        [HttpPost]
        public IActionResult insert( Employee emp)
        {
             _dbContext.EmployeeTbl.Add(emp);
            _dbContext.SaveChanges();
            return Ok("succesfully");
        }
        [HttpGet]
        public IActionResult getData(int id)
        {
            var result = _dbContext.EmployeeTbl.FirstOrDefault(Emp => Emp.id == id);
            return Ok(result);
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var result = _dbContext.EmployeeTbl.FirstOrDefault(Emp => Emp.id == id);
            _dbContext.EmployeeTbl.Remove(result);
            _dbContext.SaveChanges();
            return Ok(result);
        }
        [HttpPut]
        public IActionResult update(int id,Employee emp)
        {
            var result = _dbContext.EmployeeTbl.FirstOrDefault(x => x.id == id);

            if (result == null)
            {
                return NotFound();
            }

            // Sirf address update hoga
            result.address = emp.address;

            _dbContext.SaveChanges();

            return Ok(result);
        }
    }
}
