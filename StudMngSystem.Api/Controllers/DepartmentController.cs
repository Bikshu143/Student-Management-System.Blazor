using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudMngSystem.Api.Data;

namespace StudMngSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController(AppDbContext context) : ControllerBase
    {
        private readonly AppDbContext appDbContext=context;

        [HttpGet]
        public async Task<ActionResult<List<Department>>> GetAllDepartmentsAsync()
        {
            var data = await appDbContext.Department.ToListAsync();

            if (data == null)
            {
               return NotFound();
            }

            return Ok(data);
        }


        [HttpGet("{Id}")]
        public async Task<ActionResult<Department>> GetDepartmentAsync(int Id)
        {
            var data = await appDbContext.Department.FindAsync(Id);

            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult> CreateDepartmentAsync(Department department)
        {
            bool exists = await appDbContext.Department
                                                .AnyAsync(d => d.DepartmentName.ToLower() == department.DepartmentName.ToLower());

            if (exists)
            {
                return Conflict(new { message = "This department is already added." });
            }

            appDbContext.Department.Add(department);
            await appDbContext.SaveChangesAsync();

            return Ok(department);
        }


        [HttpPut("{Id}")]
        public async Task<ActionResult> UpdateDepartmentAsync(int Id,Department department)
        {
            var existingdata =  await appDbContext.Department.FindAsync(Id);

            if(existingdata == null)
            {
                return NotFound();
            }
           existingdata.DepartmentDetails=department.DepartmentDetails;
           existingdata.DepartmentName=department.DepartmentName;
            
          // appDbContext.Department.Update(existingdata);
            await appDbContext.SaveChangesAsync();
            return Ok(existingdata);
        }

        [HttpDelete("{Id}")]
        public async Task<ActionResult> DeleteDepartmentAsync(int Id)
        {
            var data = await appDbContext.Department.FindAsync(Id);

            if (data == null)
            {
                return NotFound();
            }

            appDbContext.Department.Remove(data);
            await appDbContext.SaveChangesAsync();
            return NoContent();
           
        }
    }
}
