using Infra.Configuration.Inbound;
using Infra.Configuration.Outbound;
using Adapter.Inbound.AdapterHttp.Routes;

var builder = WebApplication.CreateBuilder(args);

// Configurações delegadas para a Infra
builder.Services.AddInboundConfiguration();
builder.Services.AddOutboundConfiguration(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Mapeamento das rotas do Adaptador de Entrada
app.MapPacienteRoutes();

app.Run();