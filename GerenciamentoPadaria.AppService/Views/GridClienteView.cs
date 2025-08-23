using GerenciamentoPadaria.AppService.Views;
using GerenciamentoPadaria.DataACess;

namespace GerenciamentoPadaria.AppService
{
    public class GridClienteView : GridParemetes<Cliente>
    {
        public GridClienteView()
        {
           this.Data = new List<Cliente>();
        }

        public override List<Cliente> Data { get; set; } 
    }
}
