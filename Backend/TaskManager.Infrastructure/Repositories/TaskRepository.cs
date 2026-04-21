using Microsoft.EntityFrameworkCore;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories;

/// <summary>
/// Implementación de <see cref="ITaskRepository"/> con Entity Framework Core sobre SQL Server.
/// Todas las consultas filtran por <c>Activa = true</c> para respetar el soft-delete,
/// excepto <see cref="GetByIdAsync"/> que también devuelve tareas inactivas
/// (necesario para que el formulario de edición pueda reactivarlas).
/// </summary>
public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<TaskItem>> GetAllAsync(TaskItemStatus? estado = null)
    {
        var query = _context.Tareas.Where(t => t.Activa);

        if (estado.HasValue)
            query = query.Where(t => t.Estado == estado.Value);

        return await query.OrderByDescending(t => t.FechaCreacion).ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _context.Tareas.FindAsync(id);
    }

    /// <inheritdoc/>
    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        _context.Tareas.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    /// <inheritdoc/>
    public async Task<TaskItem> UpdateAsync(TaskItem task)
    {
        _context.Tareas.Update(task);
        await _context.SaveChangesAsync();
        return task;
    }

    /// <inheritdoc/>
    /// <remarks>
    /// La tendencia diaria se calcula en memoria (no en SQL) porque la lógica de
    /// rellenar los 30 días con ceros es más clara en C# que en LINQ-to-SQL.
    /// </remarks>
    public async Task<SummaryDto> GetSummaryAsync()
    {
        var tareas = await _context.Tareas.Where(t => t.Activa).ToListAsync();

        var hoy    = DateTime.UtcNow.Date;
        var inicio = hoy.AddDays(-29);

        var porFecha = tareas
            .Where(t => t.FechaCreacion.ToUniversalTime().Date >= inicio)
            .GroupBy(t => t.FechaCreacion.ToUniversalTime().Date)
            .ToDictionary(g => g.Key, g => g.Count());

        var tendencia = Enumerable.Range(0, 30)
            .Select(i => inicio.AddDays(i))
            .Select(d => new TendenciaDiariaDto
            {
                Fecha    = d.ToString("yyyy-MM-dd"),
                Cantidad = porFecha.TryGetValue(d, out var c) ? c : 0
            })
            .ToList();

        return new SummaryDto
        {
            TotalTareas   = tareas.Count,
            PorEstado     = tareas.GroupBy(t => t.Estado.ToString()).ToDictionary(g => g.Key, g => g.Count()),
            PorPrioridad  = tareas.GroupBy(t => t.Prioridad.ToString()).ToDictionary(g => g.Key, g => g.Count()),
            TendenciaDiaria = tendencia
        };
    }
}
