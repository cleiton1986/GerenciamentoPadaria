
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GerenciamentoPadaria.DataACess
{
    public class ClienteConfiguracao : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable(nameof(Cliente));
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Nome)
                .HasColumnName("Nome")
                .HasColumnType("VARCHAR(100)")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.Endereco)
                .HasColumnName("Endereco")
                .HasColumnType("VARCHAR(100)")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.ProdutoId)
                .HasColumnName("ProdutoId")
                .HasColumnType("INT");

            builder.Property(c => c.Cpf)
                .HasColumnName("Cpf")
                .HasColumnType("VARCHAR(11)")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.Email)
                .HasColumnName("Email")
                .HasColumnType("VARCHAR(50)")
                .IsRequired();

        }

    }


     
}
