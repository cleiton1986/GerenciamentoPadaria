

namespace GerenciamentoPadaria.DataACess
{
    public class Cliente
    {
        public Cliente()
        {
            Produtos = new List<Produto>();
        }
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Endereco { get; set; }
        public string Email { get; set; }
        public string Cpf { get; set; }
        public int? ProdutoId { get; set; }
        public IEnumerable<Produto> Produtos { get; set; }
    }
}
