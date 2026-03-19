namespace Adapter.Inbound.AdapterHttp.DTOs;

public record UbsRequest(
    string Nome,
    string Logradouro,
    string Bairro,
    string Cidade,
    double Latitude,
    double Longitude,
    List<string> Servicos,
    string Horario);