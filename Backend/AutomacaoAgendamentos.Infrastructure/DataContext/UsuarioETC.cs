using AutomacaoAgendamentos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutomacaoAgendamentos.Infrastructure.DataContext;

public class UsuarioETC : IEntityTypeConfiguration<UsuarioEntity>
{
    public void Configure(EntityTypeBuilder<UsuarioEntity> builder)
    {
        builder.ToTable("USUARIOS");
        builder.HasKey(x => x.IdUsuario);

        builder.Property(x => x.IdUsuario).HasColumnName("ID_USUARIO").ValueGeneratedOnAdd();
        builder.Property(x => x.Login).HasColumnName("LOGIN").HasMaxLength(50).IsUnicode(false).IsRequired();
        builder.Property(x => x.SenhaHash).HasColumnName("SENHA_HASH").HasMaxLength(255).IsUnicode(false).IsRequired();
        builder.Property(x => x.Perfil).HasColumnName("PERFIL").HasConversion<string>().HasMaxLength(20).IsUnicode(false).IsRequired();
        builder.Property(x => x.Ativo).HasColumnName("ATIVO").IsRequired();
        builder.Property(x => x.UsuarioAtualizacao).HasColumnName("USUARIO_ATUALIZACAO").HasMaxLength(20).IsUnicode(false);
        builder.Property(x => x.DataAtualizacao).HasColumnName("DATA_ATUALIZACAO").HasColumnType("datetime").HasDefaultValueSql("GETDATE()");

        builder.HasIndex(x => x.Login).IsUnique();
    }
}
