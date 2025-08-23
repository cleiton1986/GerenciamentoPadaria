using GerenciamentoPadaria.DataACess;

namespace GerenciamentoPadaria.AppService
{
    public interface IProdutoAppService
    {
        Task Salvar(Produto produto);
        Task Atualizar(Produto produto);
        Task Deletar(Produto produto);
        Task<IEnumerable<Produto>> GetAll();
        Task<Produto> GetById(int id);
    }
}
