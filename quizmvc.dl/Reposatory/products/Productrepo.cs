using quizmvc.dl.Context;
using quizmvc.dl.models.productlayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quizmvc.dl.Reposatory.products
{
    public class Productrepo:Genericrepo.GenericReposatory<Product>,Iproductrepo
    {
        private readonly DBcontextquiz c;

        public Productrepo(DBcontextquiz c):base(c)
        {
            this.c = c;
        }
    }
}
