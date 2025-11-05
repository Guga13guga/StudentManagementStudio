using Microsoft.AspNetCore.Mvc;
using StudentManagementStudio.Database;
using StudentManagementStudio.Models;

namespace StudentManagementStudio.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SubjectController : ControllerBase
{
    private readonly StudentsDbContext _db;

    public SubjectController(StudentsDbContext db)
    {
        _db = db;
    }

    [HttpGet("GetAllSubjects")]
    public IActionResult GetAll()
    {
        var all = _db.Subjects.ToList();
        if (all.Any())
        {
            return Ok(all);
        }
        return NotFound("No subject in DB");
    }

    [HttpGet("GetSubjectById/{Id:int}")]
    public IActionResult Get(int Id)
    {
        var subject = _db.Subjects.Find(Id);
        if(subject == null)
        {
            return NotFound("No subject found");
        }
        return Ok(subject);
    }

    [HttpPost("AddSubject")]
    public IActionResult AddNewSubject([FromBody]Subject subject)
    {
        _db.Subjects.Add(subject);
        _db.SaveChanges();
        return Ok("warmatebit chaiwera");
    }

    [HttpDelete("DeleteSubject/{Id:int}")]
    public IActionResult DeleteSubject(int Id)
    {
        var subject = _db.Subjects.Find(Id);
        if (subject == null)
        {
            return NotFound("no subject found");
        }
        _db.Subjects.Remove(subject);
        _db.SaveChanges();
        return Ok(subject);
    }

    [HttpPut("updateSubject/{Id:int}")]
    public IActionResult UpdateSubject(int Id, [FromBody] Subject subject)
    {
        var subjectExist = _db.Subjects.Find(Id);
        if (subjectExist == null)
        {
            return NotFound("msgavsi sagani ar arsebobs");
        }
        subjectExist.RoomNumber = subject.RoomNumber;
        subjectExist.TeacherName = subject.TeacherName;
        subjectExist.Department = subject.Department;
        _db.SaveChanges();
        return Ok(subjectExist);
    }
}
