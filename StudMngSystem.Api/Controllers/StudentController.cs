using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudMngSystem.Api.Data;

namespace StudMngSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController(AppDbContext appDbContext) : ControllerBase
    {
        private readonly AppDbContext Context=appDbContext;

        [HttpGet]

        public async Task<ActionResult<List<Student>>>GetAllStudentsAsync()
        {
            return await Context.Student.ToListAsync();
        }

        [HttpGet("{Id}")]
        public async Task<ActionResult<Student>> GetStudentAsync(int Id)
        {
            return await Context.Student.FindAsync(Id)?? new Student();
        }


       
        [HttpGet("by-department/{DepartmentName}")]

        public async Task<ActionResult<Student>> GetDepartmentAsync(string DepartmentName)
        {
            return await Context.Student.FirstOrDefaultAsync(c=>c.DepartmentName==DepartmentName)??new Student();
        }

        [HttpPost]
        public async Task<ActionResult> CreateStudentAsync(Student student)
        {
            Context.Student.Add(student);
            await Context.SaveChangesAsync();
            return Ok(student);
        }

        [HttpPut("{Id}")]
        public async Task<ActionResult> UpdateStudentAsync(int Id,Student student)
        {
            var data = await Context.Student.FindAsync(Id);
            if(data == null)
            {
                return NotFound();
            }
            data.StudName=student.StudName;
            data.Address=student.Address;
            data.City=student.City;
            data.Phone=student.Phone;
            data.DepartmentName=student.DepartmentName.Trim();
            data.Gender=student.Gender;

            await Context.SaveChangesAsync();
            return Ok(data);
        }

        [HttpDelete("{Id:int}")]
        public async Task<ActionResult> DeleteStudentAsync(int Id)
        {
            var data = await Context.Student.FindAsync(Id);
            if (data == null)
            {
                return NotFound();
            }
            Context.Student.Remove(data);
            await Context.SaveChangesAsync();
            return NoContent();
        }
    }
}
