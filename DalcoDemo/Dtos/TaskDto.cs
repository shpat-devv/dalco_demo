using System.ComponentModel.DataAnnotations;

namespace DalcoDemo.Dtos;

public class TaskCreateDto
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
    public required int[] UserIds { get; set; }
    
    public bool IsValid => !string.IsNullOrEmpty(Name) && !string.IsNullOrEmpty(Goal) && UserIds.Length > 0;

}

public class TaskSupervisorDto
{
    public int Id { get; set; }
    [Required]
    public required DateTime UpdatedAt { get; set; }
    [Required]
    public required int Progress { get; set; }
}