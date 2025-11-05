using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementStudio.Models;

[Table("Students")]
public class Student
{
    [Key]
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string Surname { get; set; }

    public int Age { get; set; }

    public string? PhoneNumber { get; set; }
}
