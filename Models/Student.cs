using System.ComponentModel.DataAnnotations;

namespace Revision.Models;

public class Student
{
    public long Id { get; set; }
    [MinLength(5)]
    [MaxLength(20)]
    public string Name { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    public ICollection<Subject> Subjects { get; set; }
}