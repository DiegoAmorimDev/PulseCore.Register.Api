using Microsoft.EntityFrameworkCore;
using Domain.Core.Entities;

namespace Infra.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Paciente> Pacientes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configuração fluente (melhor que DataAnnotations para Clean Arch)
        modelBuilder.Entity<Paciente>(builder =>
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nome).IsRequired().HasMaxLength(150);
            builder.Property(p => p.Cpf).IsRequired().HasMaxLength(11);
            builder.Property(p => p.Email).IsRequired();
        });
    }
}