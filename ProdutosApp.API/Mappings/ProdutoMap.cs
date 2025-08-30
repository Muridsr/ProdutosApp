using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProdutosApp.API.Entities;

namespace ProdutosApp.API.Mappings
{
    public class ProdutoMap :IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            //Nome da Tabela
            builder.ToTable("PRODUTO");

            //Chave Primária
            builder.HasKey(p => p.Id);

            //Preenchendo o campos da tabela

            builder.Property(p => p.Id).HasColumnName("ID");
            builder.Property(p => p.Nome).HasColumnName("NOME").HasMaxLength(100).IsRequired();
            builder.Property(p => p.Preco).HasColumnName("PRECO").HasColumnType("decimal (10,2)").IsRequired();
            builder.Property(p => p.Quantidade).HasColumnName("QUANTIDADE").IsRequired();
            builder.Property(p => p.DataCriacao).HasColumnName("DATACRIACAO").IsRequired();
            builder.Property(p => p.Ativo).HasColumnName("ATIVO").IsRequired();
            builder.Property(p => p.CategoriaId).HasColumnName("QUANTIDADE_ID").IsRequired();

            //Mapeamento do relacionamento
            builder.HasOne(p => p.Categoria) //Produto tem 1 categoria
                   .WithMany(c => c.Produtos) //Categotia tem muitos produtos
                   .HasForeignKey(p => p.CategoriaId); //Chave estrangeira
        }
    }
}
