using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DalcoDemo.Models;

[Index(nameof(Username), IsUnique = true)]
[Index(nameof(Email), IsUnique = true)]
public class User
{
    public int Id { get; set; }
    [Required]
    [MinLength(1)]
    [MaxLength(20)]
    public required string Username { get; set; }
    [Required]
    [MinLength(1)]
    [MaxLength(50)]
    public required string Email { get; set; }
    [Required]
    [MinLength(1)]
    [MaxLength(300)]
    public required string HashedPass { get; set; }
    [Required]
    [MinLength(1)]
    [MaxLength(20)]
    public required string Role { get; set; }
}