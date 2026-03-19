using Domain.Core.ValueObjects;

namespace Domain.Core.Entities;

public class Ubs
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public Endereco Endereco { get; private set; } 
    public Localizacao Localizacao { get; private set; } 
    public List<string> ServicosDisponiveis { get; private set; }
    public string HorarioFuncionamento { get; private set; }

    public Ubs(string nome, Endereco endereco, Localizacao localizacao, List<string> servicos, string horario)
    {
        // Validações de domínio
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome da UBS é obrigatório.");
        if (servicos == null || !servicos.Any()) throw new ArgumentException("A UBS deve ter ao menos um serviço.");

        Id = Guid.NewGuid();
        Nome = nome;
        Endereco = endereco;
        Localizacao = localizacao;
        ServicosDisponiveis = servicos;
        HorarioFuncionamento = horario;
    }
}