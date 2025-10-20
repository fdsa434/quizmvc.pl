using quizmvc.dl.models.categorymodels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quizmvc.dl.models.productlayer
{
    public class Product:baseentity
    {
        public string name { get; set; }
        public double price { get; set; }
        public int Quantity { get; set; }
        [ForeignKey("cat")]
        public int catid { get; set; }
        [InverseProperty("prod")]
        public virtual Category cat { get; set; }
    }
}
