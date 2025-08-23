using GerenciamentoPadaria.DataACess;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GerenciamentoPadaria.DataACess
{
    public class ProdutoConfiguracao: IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            builder.ToTable(nameof(Produto));

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nome)
                .HasColumnName("Nome")
                .HasColumnType("VARCHAR(100)")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(p => p.Marca)
                .HasColumnName("Marca")
                .HasColumnType("VARCHAR(100)")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(p => p.Quantidade)
                .HasColumnName("Quantidade")
                .HasColumnType("INT")
                .IsRequired();

            builder.Property(p => p.Preco)
                .HasColumnName("Preco")
                .HasColumnType("DECIMAL")
                .IsRequired();

            builder.Property(P => (int?)P.TipoProduto)
                .HasColumnName("TipoProduto")
                .HasColumnType("INT");


            builder.Property(p => p.DataCadastro)
                .HasColumnName("DataCadastro")
                .HasColumnType("DATETIME")
                .IsRequired();

            builder.Property(p => p.ClienteId)
                .HasColumnName("ClienteId")
                .HasColumnType("INT")
                .IsRequired();


            builder.HasOne(p => p.Cliente)
                 .WithMany(p => p.Produtos)
                 .HasForeignKey(p => p.ClienteId)
                 .OnDelete(DeleteBehavior.Cascade);


        }

    
    }
}
