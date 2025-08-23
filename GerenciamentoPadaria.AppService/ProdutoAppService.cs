using GerenciamentoPadaria.DataACess;
using GerenciamentoPadaria.Repository;

namespace GerenciamentoPadaria.AppService
{
    public class ProdutoAppService : IProdutoAppService
    {
        private readonly IProdutoRepositoy _produtoRepositoy;
        public ProdutoAppService(IProdutoRepositoy produtoRepositoy)
        {
            _produtoRepositoy = produtoRepositoy;
        }

        public async Task Atualizar(Produto produto)
        {
           await _produtoRepositoy.Update(produto);
        }

        public async Task Deletar(Produto produto)
        {
            await _produtoRepositoy.Delete(produto);
        }

        public async Task<IEnumerable<Produto>> GetAll()
        {
           return await _produtoRepositoy.GetAll();
        }

        public async Task<Produto> GetById(int id)
        {
            return await _produtoRepositoy.GetById(id);
        }

        public async Task Salvar(Produto produto)
        {
             await _produtoRepositoy.Salvar(produto);
        }
    }
}
