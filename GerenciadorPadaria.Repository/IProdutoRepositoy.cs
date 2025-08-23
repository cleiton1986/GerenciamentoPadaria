

using GerenciamentoPadaria.DataACess;

namespace GerenciamentoPadaria.Repository
{
    public interface IProdutoRepositoy: IRepositoryBase<Produto>
    {
        Task Salvar(Produto produto);
        Task Update(Produto produto);
        Task Delete(Produto produto);
        Task<IEnumerable<Produto>> GetAll();
        Task<Produto> GetById(int id);
    }
}
