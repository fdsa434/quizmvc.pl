using quizmvc.bl.Dtos;
using quizmvc.dl.models.productlayer;
using quizmvc.dl.Reposatory.products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quizmvc.bl.Service
{
    public class productservice : iproductservice
    {
        private readonly Iproductrepo r;

        public productservice(Iproductrepo r)
        {
            this.r = r;
        }

        public int addprod(addprod prod)
        {
            var res = new Product()
            {
                name = prod.name,
                Quantity = prod.Quantity,
                catid = prod.catid,
                price=prod.price

            };
          return  r.add(res);
        }

        public int deleteprodt(int id)
        {
           return r.delete(id);
        }

        public int updateprod(editprod prod)
        {
            var existing = r.getabyid(prod.id); 
            if (existing == null) return 0;

            existing.name = prod.name;
            existing.price = prod.price;
            existing.Quantity = prod.Quantity;
            existing.catid = prod.catid;

            return r.update(existing);
        }


        public IEnumerable<Getdata> getallservice()
        {
            var res = r.getall();
            if (res is not null)
            {
                List<Getdata> result = new List<Getdata>();
                foreach (var item in res)
                {
                    var prod = new Getdata()
                    {
                        id=item.Id,
                        name = item.name,
                        catid = item.catid,
                        catname = item.cat != null ? item.cat.name : "n/a"
                    };
                    result.Add(prod);
                }
                return result;
            }
            else
            {
                return null;
            }


        }

        public getprodid getdetails(int id)
        {
            var res = r.getabyid(id);
            if(res is not null)
            {
                var prod = new getprodid()
                {
                    id=res.Id,
                    name = res.name,
                    catid = res.catid,
                    catname = res.cat!=null ? res.cat.name:"n/a",
                    price=res.price,
                    Quantity=res.Quantity
                    
                    
                };
                return prod;
            }
            else
            {
                return null;
            }
        }
    }
}
