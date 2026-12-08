using DalcoDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace DalcoDemo.Data;

public class AppDbContext (DbContextOptions<AppDbContext> options) : DbContext (options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Project> Projects { get; set; }
}