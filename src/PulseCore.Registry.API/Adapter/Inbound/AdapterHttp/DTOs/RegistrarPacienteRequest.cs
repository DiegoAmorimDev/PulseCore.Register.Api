namespace Adapter.Inbound.AdapterHttp.DTOs;

public record RegistrarPacienteRequest(
    string Nome,
    string Cpf,
    DateTime DataNascimento,
    string Email);