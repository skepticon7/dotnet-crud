using System.ComponentModel.DataAnnotations;

namespace Revision.Models;

public class Professor
{
    public long Id { get; set; }
    [MinLength(5)]
    [MaxLength(20)]
    public string Name { get; set; }
    public int Salary { get; set; }
}