using Domain.Ports.Inbound;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Adapter.Inbound.AdapterHttp.DTOs;


namespace Adapter.Inbound.AdapterHttp.Routes;

public static class PacienteRoutes
{
    public static void MapPacienteRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/v1/pacientes")
                       .WithTags("Pacientes");

        group.MapPost("/", async (RegistrarPacienteRequest request, IRegistrarPacienteUseCase useCase) =>
        {
            // Mapeamento simples do Request para o Input do UseCase
            var input = new RegistrarPacienteInput(
                request.Nome,
                request.Cpf,
                request.DataNascimento,
                request.Email);

            var id = await useCase.ExecuteAsync(input);

            return Results.Created($"/api/v1/pacientes/{id}", new { id });
        })
        .WithName("RegistrarPaciente")
        .WithOpenApi();
    }
}