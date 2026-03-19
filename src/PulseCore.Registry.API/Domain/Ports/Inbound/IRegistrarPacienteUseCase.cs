namespace Domain.Ports.Inbound;

public record RegistrarPacienteInput(
    string Nome,
    string Cpf,
    DateTime DataNascimento,
    string Email);

public interface IRegistrarPacienteUseCase
{
    Task<Guid> ExecuteAsync(RegistrarPacienteInput input);
}