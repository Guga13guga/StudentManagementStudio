using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementStudio.Models;

[Table("Teachers")]
public class Teacher
{
    [Key]
    public int Id { get; set; }

    public required string Name { get; set; } 

    public required string Surname { get; set; }

    public DateTime HireDate { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public decimal Wage { get; set; }
}
