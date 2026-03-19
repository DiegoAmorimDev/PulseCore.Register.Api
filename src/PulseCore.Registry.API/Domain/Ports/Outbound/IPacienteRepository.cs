using Domain.Core.Entities;

namespace Domain.Ports.Outbound;

public interface IPacienteRepository
{
    Task<Paciente?> GetByIdAsync(Guid id);
    Task<IEnumerable<Paciente>> GetAllAsync();
    Task AddAsync(Paciente paciente);
    Task UpdateAsync(Paciente paciente);
}