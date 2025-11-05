using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementStudio.Database;
using StudentManagementStudio.Models;

namespace StudentManagementStudio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly StudentsDbContext _db;

        public TeacherController(StudentsDbContext db)
        {
            _db = db;
        }

        [HttpGet("AllTeachers")]
        public IActionResult GetAllStudents()
        {
            var res = _db.Teachers.ToList();
            if (res.Any())
            {
                return Ok(res);
            }
            return NotFound("Teacher not found in db");
        }

        [HttpPost("AddNewTeacher")]
        public IActionResult AddNewTeacher([FromBody] Teacher student)
        {
            _db.Teachers.Add(student);
            _db.SaveChanges();
            return Ok();
        }

        [HttpDelete("DeleteTeaacher/{Id:int}")]
        public IActionResult DeleteTeaacher(int Id)
        {
            var teacher = _db.Teachers.Find(Id);
            if (teacher != null)
            {
                _db.Teachers.Remove(teacher);
                _db.SaveChanges();
                return StatusCode(200);
            }
            return StatusCode(404, "msgavsi teacher ar arsebobs");
        }

        [HttpGet("GetTeacherbyId/{Id:int}")]
        public IActionResult GetTeacherbyId(int Id)
        {
            var teacher = _db.Teachers.Find(Id);
            if (teacher != null)
            {
                return Ok(teacher);
            }
            return NotFound("teacher ar arsebobs");
        }
    }
}
