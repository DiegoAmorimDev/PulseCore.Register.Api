namespace Domain.Core.ValueObjects;

public record Endereco
{
    public string Logradouro { get; init; }
    public string Bairro { get; init; }
    public string Cidade { get; init; }

    public Endereco(string logradouro, string bairro, string cidade = "Belém")
    {
        if (string.IsNullOrWhiteSpace(logradouro))
            throw new ArgumentException("O logradouro não pode ser vazio.");

        Logradouro = logradouro;
        Bairro = bairro;
        Cidade = cidade;
    }

    public override string ToString() => $"{Logradouro}, {Bairro} - {Cidade}";
}