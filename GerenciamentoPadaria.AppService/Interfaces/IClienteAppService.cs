using GerenciamentoPadaria.AppService.Views;
using GerenciamentoPadaria.DataACess;
using GerenciamentoPadaria.Repository;

namespace GerenciamentoPadaria.AppService
{
    public interface IClienteAppService
    {
        Task Salvar(Cliente cliente);
        Task Atualizar(Cliente cliente);
        Task Deletar(int id);
        Task<IEnumerable<Cliente>> GetAll();
        Task<Cliente> GetById(int id);
        Task<IEnumerable<DropDownView>> GetProduto(string pesquisa);
        Task<GridClienteView> GridView(GridClienteView paremeteView);
    }
}
