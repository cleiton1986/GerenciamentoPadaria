namespace GerenciamentoPadaria.AppService.Views
{
    public class GridParemetes<T> : Paremetes
    {
        public GridParemetes()
        {            
        }
        public virtual List<T> Data { get; set; }
    }
}
