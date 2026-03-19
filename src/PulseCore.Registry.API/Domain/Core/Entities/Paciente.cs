using Domain.Core.Base;

namespace Domain.Core.Entities;

public class Paciente : EntityBase
{
    public string Nome { get; private set; }
    public string Cpf { get; private set; }
    public DateTime DataNascimento { get; private set; }
    public string Email { get; private set; }
    public bool Ativo { get; private set; }

   
    protected Paciente() { }

    public Paciente(string nome, string cpf, DateTime dataNascimento, string email)
    {
        // Aqui podemos injetar validações de domínio depois
        Nome = nome;
        Cpf = cpf;
        DataNascimento = dataNascimento;
        Email = email;
        Ativo = true;
    }

    public void AtualizarDados(string nome, string email)
    {
        Nome = nome;
        Email = email;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Inativar() => Ativo = false;
}