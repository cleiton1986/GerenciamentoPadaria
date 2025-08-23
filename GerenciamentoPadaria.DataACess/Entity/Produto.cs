using GerenciamentoPadaria.DataACess.Enum;
using Newtonsoft.Json.Linq;

namespace GerenciamentoPadaria.DataACess
{
    public class Produto
    {
        public Produto()
        {
            this.DataCadastro = DateTime.Now;
        }
        public int Id { get; set; }
        public string Nome { get; set; }
        public TipoProdutoEnum? TipoProduto { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public string Marca { get; set; }
        public DateTime DataCadastro { get; set; }

    }
}
