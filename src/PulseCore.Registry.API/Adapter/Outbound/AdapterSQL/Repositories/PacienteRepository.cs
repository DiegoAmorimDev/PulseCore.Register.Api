using Domain.Core.Entities;
using Domain.Ports.Outbound;
using Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace Adapter.Outbound.AdapterSQL.Repositories;

public class PacienteRepository : IPacienteRepository
{
    private readonly ApplicationDbContext _context;

    public PacienteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Paciente paciente)
    {
        await _context.Pacientes.AddAsync(paciente);
        await _context.SaveChangesAsync(); // Simples para o CRUD inicial
    }

    public async Task<IEnumerable<Paciente>> GetAllAsync()
        => await _context.Pacientes.ToListAsync();

    public async Task<Paciente?> GetByIdAsync(Guid id)
        => await _context.Pacientes.FindAsync(id);

    public async Task UpdateAsync(Paciente paciente)
    {
        _context.Pacientes.Update(paciente);
        await _context.SaveChangesAsync();
    }
}