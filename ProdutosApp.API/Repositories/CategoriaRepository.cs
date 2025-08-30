using ProdutosApp.API.Contexts;
using ProdutosApp.API.Entities;

namespace ProdutosApp.API.Repositories
{
    public class CategoriaRepository
    {
        public List<Categoria> ObterTodos()
        {
            using (var dataContext = new DataContext())
            {
                return dataContext.Set<Categoria>() //tabela de categoria
                .OrderBy(c => c.Nome) //ordem alfabetica
                .ToList(); //retorna lista
            }
        }
    }
}
