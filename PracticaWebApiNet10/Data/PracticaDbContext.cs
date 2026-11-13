using Microsoft.EntityFrameworkCore;
using PracticaWebApiNet10.Models;

namespace PracticaWebApiNet10.Data;

public class PracticaDbContext : DbContext
{
    public PracticaDbContext(DbContextOptions<PracticaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.Property(u => u.Name).HasMaxLength(100);
        });
    }
}
