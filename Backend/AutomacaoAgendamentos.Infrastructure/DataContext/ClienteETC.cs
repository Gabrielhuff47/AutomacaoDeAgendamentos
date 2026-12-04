using AutomacaoAgendamentos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutomacaoAgendamentos.Infrastructure.DataContext;

public class ClienteETC : IEntityTypeConfiguration<ClienteEntity>
{
    public void Configure(EntityTypeBuilder<ClienteEntity> builder)
    {
        builder.ToTable("CLIENTES");
        builder.HasKey(x => x.IdCliente);

        builder.Property(x => x.IdCliente).HasColumnName("ID_CLIENTE").ValueGeneratedOnAdd();
        builder.Property(x => x.Nome).HasColumnName("NOME").HasMaxLength(60).IsUnicode(false).IsRequired();
        builder.Property(x => x.Telefone).HasColumnName("TELEFONE").HasMaxLength(20).IsUnicode(false).IsRequired();
        builder.Property(x => x.Cpf).HasColumnName("CPF").HasMaxLength(11).IsUnicode(false);
        builder.Property(x => x.Email).HasColumnName("EMAIL").HasMaxLength(150).IsUnicode(false);
        builder.Property(x => x.IdUsuario).HasColumnName("ID_USUARIO");
        builder.Property(x => x.UsuarioAtualizacao).HasColumnName("USUARIO_ATUALIZACAO").HasMaxLength(20).IsUnicode(false);
        builder.Property(x => x.DataAtualizacao).HasColumnName("DATA_ATUALIZACAO").HasColumnType("datetime").HasDefaultValueSql("GETDATE()");

        // Conta opcional: só existe quando o cliente se cadastra.
        builder.HasOne(x => x.Usuario)
            .WithOne()
            .HasForeignKey<ClienteEntity>(x => x.IdUsuario)
            .IsRequired(false);

        builder.HasIndex(x => x.Telefone).IsUnique();
    }
}
