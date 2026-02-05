using System.ComponentModel.DataAnnotations;

namespace Revision.Models;

public class Subject
{
    public long Id { get; set; }
    [MinLength(5)]
    [MaxLength(20)]
    public string Name { get; set; }
    public ICollection<Student> Students { get; set; }
    [Required]
    public Professor Professor { get; set; }
}