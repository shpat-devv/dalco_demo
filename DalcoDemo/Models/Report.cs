using System.ComponentModel.DataAnnotations;

namespace DalcoDemo.Models;

public class Report
{
    public int Id { get; set; }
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
    [Required]
    public required int ProjectId { get; set; }
    [Required]
    public required int UserId { get; set; }
}