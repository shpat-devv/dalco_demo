using System.ComponentModel.DataAnnotations;

namespace DalcoDemo.Dtos;

public class ProjectCreateDto
{
    [MaxLength(50)] public required string Name { get; set; }
    [MaxLength(400)] public required string Goal { get; set; }
    [MaxLength(50)] public required string Type { get; set; }
    public required bool AIintegration { get; set; }
    public required bool SupervisorVisable { get; set; }
    public required bool WorkerVisable { get; set; }
    
    public bool IsValid => !string.IsNullOrEmpty(Name) && !string.IsNullOrEmpty(Goal) && !string.IsNullOrEmpty(Type);
}