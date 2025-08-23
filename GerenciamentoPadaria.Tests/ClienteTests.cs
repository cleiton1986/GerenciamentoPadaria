using GerenciamentoPadaria.AppService;
using GerenciamentoPadaria.DataACess;
using GerenciamentoPadaria.Repository;
using Microsoft.Extensions.Caching.Memory;
using Moq;

namespace GerenciamentoPadaria.Tests
{
    public class ClienteTests
    {
        public readonly Mock<IClienteRepositoy> _clienteRepository;
        private readonly Mock<IMemoryCache> _memoryCache;
        public ClienteTests()
        {
            _clienteRepository = new Mock<IClienteRepositoy>();
            _memoryCache = new Mock<IMemoryCache>();
        }

        [Fact(DisplayName ="obtem_cliente_por_id")]
        public async Task Cliente_Obter_por_id_RotornarCliente()
        {
            // ArrangeW
            var _cliente = new Cliente
            {
                Id = 1,
                Nome = "João",
                Endereco = "Rua A, 123",
                Email = "joao@gmail.com",
                Cpf = "554.569.560-55",
            };


            _clienteRepository.Setup(x => x.GetById(1)).ReturnsAsync(_cliente);
            var cashekey = $"clientekey:{_cliente.Id}";
      
            var clienteAppService = new ClienteAppService(_clienteRepository.Object, _memoryCache.Object);
            _memoryCache.Setup(c => c.CreateEntry(cashekey)).Returns(new Mock<ICacheEntry>().Object);

            var resultado = await clienteAppService.GetById(1);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(_cliente.Id, resultado.Id);
            Assert.Equal(_cliente.Nome, resultado.Nome);
            Assert.Equal(_cliente.Endereco, resultado.Endereco);
            Assert.Equal(_cliente.Email, resultado.Email);
            Assert.Equal(_cliente.Cpf, resultado.Cpf);

            // Verificar se o método TryGetValue foi chamado com a chave correta
            //_memoryCache.Verify(c => c.TryGetValue(cashekey, out It.Ref<string>.IsAny), Times.Once);

            //// Verificar se o método CreateEntry foi chamado
            //_memoryCache.Verify(c => c.CreateEntry(cashekey), Times.Once);
        }

    }
}
