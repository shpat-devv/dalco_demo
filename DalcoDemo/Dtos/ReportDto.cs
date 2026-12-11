using System.ComponentModel.DataAnnotations;

namespace DalcoDemo.Dtos;

public class ReportDto
{
    [Required]
    [MinLength(1)]
    [MaxLength(300)]
    public required string Message { get; set; }
    [MinLength(1)]
    [MaxLength(300)]
    [Required]
    public required string Difficulties { get; set; }
    [Required]
    public required int TaskId { get; set; }
}