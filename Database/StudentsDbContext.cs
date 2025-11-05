using Microsoft.EntityFrameworkCore;
using StudentManagementStudio.Models;

namespace StudentManagementStudio.Database;

public class StudentsDbContext:DbContext
{
    public StudentsDbContext(DbContextOptions<StudentsDbContext> ops):base(ops)
    {
    }

    public DbSet<Student> Students { get; set; }

    public DbSet<Subject> Subjects { get; set; }

    public DbSet<Teacher> Teachers { get; set; }
}
