using Microsoft.EntityFrameworkCore;

namespace Api.Context;

public class HangfireDbContext : DbContext
{
    public HangfireDbContext(DbContextOptions<HangfireDbContext> opt) : base(opt) { }
    public HangfireDbContext() { }
}