using Microsoft.EntityFrameworkCore;

using Tark.Domain.Entities;

namespace Tark.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects { get; set; }
}
