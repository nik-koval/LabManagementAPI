using APIproject.Models;
using Microsoft.EntityFrameworkCore;

namespace APIproject.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<LabWork> LabWorks => Set<LabWork>();

    public DbSet<Report> Reports => Set<Report>();
}