using quizmvc.bl.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quizmvc.bl.Service
{
    public interface iproductservice
    {
        public IEnumerable<Getdata> getallservice();
        public getprodid getdetails(int id);
        public int addprod(addprod d);
        public int updateprod(editprod d);
        public int deleteprodt(int id);
    }
}
