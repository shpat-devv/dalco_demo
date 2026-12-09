using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DalcoDemo.Models;

[Index(nameof(Name), IsUnique = true)]
public class Project
{
    public int Id { get; set; }
    [Required]
    [MinLength(1)]
    [MaxLength(50)]
    public required string Name { get; set; }
    [Required]
    [MinLength(1)]
    [MaxLength(400)]
    public required string Goal { get; set; }
    [Required]
    [MinLength(1)]
    [MaxLength(50)]
    public required string Type { get; set; }
    [Required]
    public required bool AIintegration { get; set; }
    [Required]
    public required bool SupervisorVisable { get; set; }
    [Required]
    public required bool WorkerVisable { get; set; }
    [Required]
    public required DateTime UpdatedAt { get; set; }
    [Required]
    public required int UserId { get; set; }
}