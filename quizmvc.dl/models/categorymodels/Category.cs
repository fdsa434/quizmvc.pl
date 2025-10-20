using quizmvc.dl.models.productlayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quizmvc.dl.models.categorymodels
{
    public class Category:baseentity
    {
        public string name { get; set; }
        public virtual ICollection<Product>? prod { get; set; } = new HashSet<Product>();
    }
}
