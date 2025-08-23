using GerenciamentoPadaria.DataACess;

namespace GerenciamentoPadaria.Repository
{
    public class GridParemetes
    {
        public GridParemetes()
        {
         
        }
        public int Start { get; set; }
        public int Length { get; set; }
        public int RecordsTotal { get; set; }
        public int RecordsFiltered { get; set; }

    }
}
