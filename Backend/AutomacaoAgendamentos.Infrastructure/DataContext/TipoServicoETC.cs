using AutomacaoAgendamentos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutomacaoAgendamentos.Infrastructure.DataContext;

public class TipoServicoETC : IEntityTypeConfiguration<TipoServicoEntity>
{
    public void Configure(EntityTypeBuilder<TipoServicoEntity> builder)
    {
        builder.ToTable("TIPO_SERVICOS");

        builder.HasKey(x => x.IdTipoServico);

        builder.Property(x => x.IdTipoServico)
            .HasColumnName("ID_TIPO_SERVICO")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Nome)
            .HasColumnName("NOME")
            .IsRequired()
            .HasMaxLength(30)
            .IsUnicode(false);

        builder.Property(x => x.IdCategoriaServico)
            .HasColumnName("ID_CATEGORIA_SERVICO");
    }
}
