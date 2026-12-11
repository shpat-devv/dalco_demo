using System.ComponentModel.DataAnnotations;

namespace DalcoDemo.Models;

public class ProjectTask
{
    public int Id { get; set; }
    [Required]
    [MinLength(1)]
    [MaxLength(50)]
    public required string Name { get; set; }
    [Required]
    [MinLength(1)]
    [MaxLength(300)]
    public required string Goal { get; set; }
    [Required]
    public required int UpdateFrequency { get; set; }
    [Required]
    public required DateTime UpdatedAt { get; set; }
    [Required]
    public required int Progress { get; set; }
    [Required]
    public required bool Completed { get; set; }
    [Required]
    public required int ProjectId { get; set; }
    [Required]
    public required int SupervisorId { get; set; }
}