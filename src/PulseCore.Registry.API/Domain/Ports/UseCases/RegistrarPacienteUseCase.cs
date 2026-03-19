using Domain.Core.Entities;
using Domain.Ports.Inbound;
using Domain.Ports.Outbound;

namespace Domain.Ports.UseCases;

public class RegistrarPacienteUseCase : IRegistrarPacienteUseCase
{
    private readonly IPacienteRepository _pacienteRepository;

    public RegistrarPacienteUseCase(IPacienteRepository pacienteRepository)
    {
        _pacienteRepository = pacienteRepository;
    }

    public async Task<Guid> ExecuteAsync(RegistrarPacienteInput input)
    {
        var paciente = new Paciente(
            input.Nome,
            input.Cpf,
            input.DataNascimento,
            input.Email);

        await _pacienteRepository.AddAsync(paciente);

        return paciente.Id;
    }
}