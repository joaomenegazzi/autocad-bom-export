namespace AutocadBomExport.Models
{
    public class PartItem
    {
        public int Id { get; set; } // usado no SQLite
        public string Code { get; set; }
        public string Desc { get; set; }
        public int Qty { get; set; }
        public string Layer { get; set; }
        public string Space { get; set; } // MODEL / layout name

        public PartItem() { }

        public PartItem(string code, string desc, int qty, string layer = "", string space = "")
        {
            Code = code;
            Desc = desc;
            Qty = qty;
            Layer = layer;
            Space = space;
        }
    }
}
