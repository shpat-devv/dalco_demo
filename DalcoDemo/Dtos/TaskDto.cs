using System.ComponentModel.DataAnnotations;

namespace DalcoDemo.Dtos;

public class TaskCreateDto
{
    [Required]
    [MinLength(1)]
    [MaxLength(50)]
    public required string Name { get; set; }
    [Required]
    [MinLength(1)]
    [MaxLength(300)]
    public required string Goal { get; set; }
    [Required]
    [Range(1, int.MaxValue)]
    public required int UpdateFrequency { get; set; }
    [Required]
    [Range(0, 100)]
    public required int Progress { get; set; }
    [Required]
    public required bool Completed { get; set; }
    [Required]
    [Range(1, int.MaxValue)]
    public required int ProjectId { get; set; }
    [Required]
    [Range(1, int.MaxValue)]
    public required int SupervisorId { get; set; }
    [Required]
    public required int[] WorkerIds { get; set; }
    
    public bool IsValid =>
        !string.IsNullOrWhiteSpace(Name) && Name.Length <= 50 &&
        !string.IsNullOrWhiteSpace(Goal) && Goal.Length <= 300 &&
        UpdateFrequency > 0 && Progress is >= 0 and <= 100 &&
        ProjectId > 0 && SupervisorId > 0 &&
        WorkerIds is { Length: > 0 } &&
        WorkerIds.All(id => id > 0) && WorkerIds.Distinct().Count() == WorkerIds.Length;

}

public class TaskSupervisorDto
{
    public int Id { get; set; }
    [Required]
    public required DateTime UpdatedAt { get; set; }
    [Required]
    public required int Progress { get; set; }
}