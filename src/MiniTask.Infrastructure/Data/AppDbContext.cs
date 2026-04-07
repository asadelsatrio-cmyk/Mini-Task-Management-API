using Microsoft.EntityFrameworkCore;
using MiniTask.Core.Entities;

namespace MiniTask.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TaskItem> Tasks { get; set; }
}
