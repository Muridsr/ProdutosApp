using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProdutosApp.API.Entities;

namespace ProdutosApp.API.Mappings
{
    public class CategoriaMap : IEntityTypeConfiguration <Categoria>
    {
        public void Configure(EntityTypeBuilder<Categoria> builder)
        {
            //Nome da tabela
            builder.ToTable("CATEGORIA");

            //Definindo a chave primária
            builder.HasKey(c => c.Id);

            //Preechando os campos da tabela

            builder.Property(c => c.Id).HasColumnName("ID");

            builder.Property(c => c.Nome)
            .HasColumnName("NOME").HasMaxLength(50).IsRequired();

            //Mapeamento de campo único

            builder.HasIndex(c => c.Nome).IsUnique();
        }
    }
}
