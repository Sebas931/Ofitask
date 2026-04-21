using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Data;

/// <summary>
/// Contexto de Entity Framework Core para OfiTask.
/// Configura el mapeo de <see cref="TaskItem"/> a la tabla <c>Tareas</c> en SQL Server
/// e impone las restricciones de longitud y conversiones de tipo definidas en el dominio.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>Tabla de tareas en la base de datos.</summary>
    public DbSet<TaskItem> Tareas => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.ToTable("Tareas");
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Titulo)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(t => t.Responsable)
                  .IsRequired()
                  .HasMaxLength(100);

            // Los enums se almacenan como int para eficiencia; la conversión a string
            // ocurre en la capa de serialización JSON, no en BD.
            entity.Property(t => t.Estado)
                  .HasConversion<int>();

            entity.Property(t => t.Prioridad)
                  .HasConversion<int>();

            entity.Property(t => t.FechaCreacion)
                  .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(t => t.Activa)
                  .HasDefaultValue(true);
        });
    }
}
