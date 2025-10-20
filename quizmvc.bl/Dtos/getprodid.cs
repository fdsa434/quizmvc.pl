using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quizmvc.bl.Dtos
{
    public class getprodid
    {
        public int id { get; set; }
        public string name { get; set; }
        public double price { get; set; }
        public int Quantity { get; set; }
        public int catid { get; set; }
        public string? catname { get; set; }
    }
}
