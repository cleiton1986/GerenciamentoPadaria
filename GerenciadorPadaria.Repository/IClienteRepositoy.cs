using GerenciamentoPadaria.DataACess;

namespace GerenciamentoPadaria.Repository
{
    public interface IClienteRepositoy
    {
        Task Salvar(Cliente cliente);
        Task Update(Cliente cliente);
        Task Delete(Cliente cliente);
        Task<IEnumerable<Cliente>> GetAll();
        Task<Cliente> GetById(int id);
        Task<IEnumerable<Cliente>> ObterGrid(GridParemetes paremetes);
    }
}
