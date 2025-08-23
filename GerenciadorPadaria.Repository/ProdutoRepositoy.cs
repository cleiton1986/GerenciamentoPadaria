using GerenciamentoPadaria.DataACess;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoPadaria.Repository
{
    //Exemplo do construtor com o uso de um repositorio base
    public class ProdutoRepositoy: RepositoryBase<Produto>, IProdutoRepositoy
    {
        private readonly Contexto _contexto;
        public ProdutoRepositoy(Contexto contexto): base(contexto) {}


        public async Task Delete(Produto produto)
        {
            Delete(produto);
            await _contexto.SaveChangesAsync();
        }

        public async Task<IEnumerable<Produto>> GetAll()
        {
          return await GetAll();
        }

        public async Task<Produto> GetById(int id)
        {
            return await GetById(id);
        }

        public async Task Salvar(Produto produto)
        {
            Salvar(produto);
            await _contexto.SaveChangesAsync();
        }

        public async Task Update(Produto produto)
        {   
            Update(produto);
            await _contexto.SaveChangesAsync();
        }
    }
}
