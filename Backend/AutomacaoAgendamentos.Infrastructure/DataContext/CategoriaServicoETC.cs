using AutomacaoAgendamentos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutomacaoAgendamentos.Infrastructure.DataContext;

public class CategoriaServicoETC : IEntityTypeConfiguration<CategoriaServicoEntity>
{
    public void Configure(EntityTypeBuilder<CategoriaServicoEntity> builder)
    {
        builder.ToTable("CATEGORIA_SERVICOS");

        builder.HasKey(x => x.IdCategoriaServico);

        builder.Property(x => x.IdCategoriaServico)
            .HasColumnName("ID_CATEGORIA_SERVICO")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Nome)
            .HasColumnName("NOME")
            .IsRequired()
            .HasMaxLength(30)
            .IsUnicode(false);

        builder.Property(x => x.IdProfissional)
            .HasColumnName("ID_PROFISSIONAL");
    }
}
