using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using PracticaWebApiNet10.Models;

namespace PracticaWebApiNet10.Data;

public class PracticaDbContext : IdentityDbContext<ApplicationUser>
{
    public PracticaDbContext(DbContextOptions<PracticaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.Property(u => u.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.Property(p => p.Nombre).HasMaxLength(100);
            entity.Property(p => p.Telefono).HasMaxLength(20);
        });
    }
}
