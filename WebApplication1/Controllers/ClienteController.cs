using GerenciamentoPadaria.AppService;
using GerenciamentoPadaria.DataACess;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorPadaria.View
{
    //[Route("api/[controller]")]
    //[ApiController]

    public class ClienteController : Controller
    {
        private readonly IClienteAppService _clienteAppService;
   
        public ClienteController(IClienteAppService clienteAppService)
        {
            _clienteAppService = clienteAppService;
        }

        public  ActionResult Index()
        {
            return View();
        }

        public async Task<ActionResult> Editar(int id)
        {
            var cliente = await _clienteAppService.GetById(id);
            return View(cliente);
        }
        //[HttpPost]
        //public ActionResult Cadastrar([FromBody] ClienteView view)
        //{

        //    return Ok(new { mensagem = "Cliente cadastrado com sucesso!" });
        //}

        [HttpGet]
        public async Task<ActionResult> Grid([FromQuery] GridClienteView data)
        {

            var result = await _clienteAppService.GridView(data);
            return Ok(result);
        }


        [HttpPost]
        public async Task<ActionResult> Cadastrar([FromBody] Cliente view)
        {
            await _clienteAppService.Salvar(view);
            return Ok(new { mensagem = "Cliente cadastrado com sucesso!" });
        }


        [HttpPut]
        public async Task<ActionResult> Editar(Cliente cliente)
        {
            await _clienteAppService.Atualizar(cliente);
            return Ok(new { mensagem = "Cliente editado com sucesso!" });
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetAsync()
        {
            var  cliente = await _clienteAppService.GetAll();

            return Ok(cliente);
        }

        [HttpGet]
        public ActionResult<DropDownView> ObterProdutos(string dados)
        {
            //var produtos = await _clienteAppService.GetProduto(dados);
            //   return Json(produtos);

            var lista = new List<DropDownView>();
            lista.AddRange(new DropDownView { Key = "Bolos", Valor = "1" },
                new DropDownView { Key = "Queijo", Valor = "2" },
                new DropDownView { Key = "Pãoes", Valor = "3" });

            return Json(lista);

        }

        [HttpGet]
        public async Task<ActionResult<Cliente>> GetById(int id)
        {
            var cliente = await _clienteAppService.GetById(id);
            return Ok(cliente);
        }

        [HttpDelete]
        public async Task<ActionResult> Deletar(int id)
        {
            await _clienteAppService.Deletar(id);
            return Ok(new { mensagem = "Cliente deletado com sucesso!" });
        }
    }
}
