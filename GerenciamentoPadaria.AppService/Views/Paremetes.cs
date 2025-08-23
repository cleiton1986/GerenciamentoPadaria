namespace GerenciamentoPadaria.AppService
{
    public class Paremetes
    {
        public int Draw { get; set; }
        public int Start { get; set; }
        public int Length { get; set; }
        public Search Search { get; set; }
        public Order[] Order { get; set; }
        public Column[] Columns { get; set; }
        public string ExtraSearch { get; set; } // Your custom parameter

        public int RecordsFiltered { get; set; }
        public int RecordsTotal { get; set; }
        
    }

    public class Search
    {
        public string Value { get; set; }
        public bool Regex { get; set; }
    }

    public class Order
    {
        public int Column { get; set; }
        public string Dir { get; set; }
    }

    public class Column
    {
        public Search Search { get; set; }
    }
}
