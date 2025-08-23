using GerenciamentoPadaria.AppService.Views;
using GerenciamentoPadaria.DataACess;
using GerenciamentoPadaria.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Reflection.Metadata;
using static System.Reflection.Metadata.BlobBuilder;

namespace GerenciamentoPadaria.AppService
{
    public class ClienteAppService : IClienteAppService
    {
        private readonly IClienteRepositoy _clienteRepositoy;
        private readonly IMemoryCache _memoryCache;
        public ClienteAppService(IClienteRepositoy clienteRepositoy, IMemoryCache memoryCache)
        {
            _clienteRepositoy = clienteRepositoy;
            _memoryCache = memoryCache;
        }

        public async Task Atualizar(Cliente cliente)
        {
            await _clienteRepositoy.Update(cliente);
        }

        public async Task Deletar(int id)
        {
            await _clienteRepositoy.Delete(await GetById(id));
        }

        public async Task<IEnumerable<Cliente>> GetAll()
        {
           return await _clienteRepositoy.GetAll();
        }

        public async Task<Cliente> GetById(int id)
        {
            var cliente = new Cliente();
            var cashekey = $"clientekey:{id}";

            var key = await _memoryCache.GetOrCreateAsync(cashekey, async entity =>
            {
                entity.SlidingExpiration = TimeSpan.FromMinutes(10);
                entity.AbsoluteExpiration = DateTime.UtcNow.AddHours(1);

                cliente =  await _clienteRepositoy.GetById(id);
                return cliente;
            });

            return cliente;
        }

        public async Task<GridClienteView> GridView(GridClienteView paremeteView)
        {
            var listaCliente = await _clienteRepositoy
                                      .ObterGrid(new GridParemetes
                                                {
                                                    Start = paremeteView.Start,
                                                    Length = paremeteView.Length,
                                                    RecordsTotal = paremeteView.RecordsTotal,
                                                    RecordsFiltered = paremeteView.RecordsFiltered
                                                });

            var clienteCount = listaCliente.ToList().Count();
            paremeteView.RecordsTotal = clienteCount;
            paremeteView.RecordsFiltered = clienteCount;
            paremeteView.Data = listaCliente.ToList();

            return paremeteView;
        }
        public async Task<IEnumerable<DropDownView>> GetProduto(string pesquisa)
        {
            var lista = new List<DropDownView>();
            lista.AddRange(new DropDownView { Key = "Produto", Valor = "1" }, 
                new DropDownView { Key = "Produto", Valor = "2" },
                new DropDownView { Key = "Produto", Valor = "3" });



            var query = from item in lista select item;
            return await query.AsQueryable().ToListAsync();

       
        }

        public async Task Salvar(Cliente cliente)
        {
             await _clienteRepositoy.Salvar(cliente);
        }
    }
}
