using Ahmad_web_api.Models.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication_WebApi.Data;

namespace Ahmad_web_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {

            _context = context;
        }

        [HttpGet (Name = "GetStudentData")]

        public async Task<List<Student>> GetStudent()
        {
            var result = await _context.Students.ToListAsync();

            return result;
        }



        [HttpGet("Id", Name = "GetStudentById")]

        public async Task<Student> GetStudent(Guid Id)
        {
            var result = await _context.Students.FindAsync(Id);
            if (result == null)
            {
                NotFound("User not found");
            }

            return result;
        }

        [HttpPost(Name ="Create Student")]

        public async Task<Student> Createstudent(Student student)
        {
            var result = await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            return student;
        }


        [HttpDelete("{Id}", Name = "DeleteStudentById")]

        public async Task<Student> DeleteStudentById(Guid Id)
        {
            var result = await _context.Students.FindAsync(Id);
            if (result == null)
            {
                NotFound("User Not found");
            }

            _context.Students.Remove(result);

            await _context.SaveChangesAsync();

            return result;
        }

    }
}
    