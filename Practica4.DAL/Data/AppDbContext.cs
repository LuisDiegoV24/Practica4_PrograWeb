using Microsoft.EntityFrameworkCore;
using Practica4.DAL.Entidades;

namespace Practica4.DAL.Data;

public class AppDbContext : DbContext
{
    public DbSet<Entidades.Estudiante> Estudiantes => Set<Entidades.Estudiante>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Entidades.Estudiante>(entity =>
        {
            entity.HasIndex(e => e.Identificacion).IsUnique();
        });
    }
}