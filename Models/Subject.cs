using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementStudio.Models;

[Table("Subjects")]
public class Subject
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Range(1, 10)]
    public int Credits { get; set; }

    [Required]
    [MaxLength(50)]
    public string? Department { get; set; } 

    [Required]
    [MaxLength(50)]
    public string TeacherName { get; set; }

    public bool IsActive { get; set; } = true;

    [MaxLength(50)]
    public string? RoomNumber { get; set; }

    public int MaxStudents { get; set; } = 30;
}
