using Microsoft.AspNetCore.Mvc;
using StudentManagementStudio.Database;
using StudentManagementStudio.Models;

namespace StudentManagementStudio.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{

    private readonly StudentsDbContext _db;

    public StudentsController(StudentsDbContext db)
    {
        _db = db;
    }

    [HttpGet("AllStudents")]
    public IActionResult GetAllStudents()
    {
        var res = _db.Students.ToList();
        if (res.Any())
        {
            return Ok(res);
        }
        return NotFound("Student not found in db");
    }

    [HttpPost("AddNewStudent")]
    public IActionResult AddNewStudent([FromBody] Student student)
    {
        _db.Students.Add(student);
        _db.SaveChanges();
        return Ok();
    }

    [HttpDelete("DeleteStudent/{Id:int}")]
    public IActionResult DeleteStudent(int Id)
    {
        var student = _db.Students.Find(Id);
        if (student != null)
        {
            _db.Students.Remove(student);
            _db.SaveChanges();
            return StatusCode(200);
        }
        return StatusCode(404,"msgavsi studenti ar arsebobs");
    }

    [HttpGet("GetStudentbyId/{Id:int}")]
    public IActionResult GetStudentById(int Id)
    {
        var student = _db.Students.Find(Id);
        if (student != null)
        {
            return Ok(student);
        }
        return NotFound("Studenti ar arsebobs");
    }
    
}
