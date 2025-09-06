using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Context;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; } = null!;
    public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }
    public AppDbContext() { }
}