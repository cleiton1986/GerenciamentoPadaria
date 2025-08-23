using GerenciamentoPadaria.DataACess;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace GerenciamentoPadaria.Repository
{
    public class ClienteRepositoy : IClienteRepositoy
    {
        private readonly Contexto _contexto;
        public ClienteRepositoy(Contexto contexto)
        {
            _contexto = contexto;
        }

        public async Task Delete(Cliente cliente)
        {
             _contexto.Cliente.Remove(cliente);
            await _contexto.SaveChangesAsync();
        }

        public async Task<IEnumerable<Cliente>> GetAll()
        {
            return await _contexto.Cliente.AsNoTracking().ToListAsync();
        }

        public async Task<Cliente> GetById(int id)
        {
            return await _contexto.Cliente.FindAsync(id);
        }

        public async Task Salvar(Cliente cliente)
        {
            _contexto.Cliente.Add(cliente);
            await _contexto.SaveChangesAsync();
        }

        public async Task Update(Cliente cliente)
        {
            _contexto.Cliente.Update(cliente);
            await _contexto.SaveChangesAsync();
        }
        public async Task<IEnumerable<Cliente>> ObterGrid(GridParemetes paremetes)
        {
            var grid = _contexto.Cliente
                                .Skip(paremetes.Start).Take(paremetes.Length);
        
            return await grid.ToListAsync();
           
        }
    }
}
