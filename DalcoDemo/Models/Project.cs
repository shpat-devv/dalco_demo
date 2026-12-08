using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DalcoDemo.Models;

[Index(nameof(Name), IsUnique = true)]
public class Project
{
    public int Id { get; set; }
    [MaxLength(50)]
    public required string Name { get; set; }
    [MaxLength(400)]
    public required string Goal { get; set; }
    [MaxLength(50)]
    public required string Type { get; set; }
    public required bool AIintegration { get; set; }
    public required bool SupervisorVisable { get; set; }
    public required bool WorkerVisable { get; set; }
    public required DateTime UpdatedAt { get; set; }
    public required int UserId { get; set; }
}