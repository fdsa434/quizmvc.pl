using quizmvc.dl.Context;
using quizmvc.dl.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quizmvc.dl.Reposatory.Genericrepo
{
    public class GenericReposatory<tentity> : IGenericreposatory<tentity> where tentity :baseentity
    {
        private readonly DBcontextquiz d;

        public GenericReposatory(DBcontextquiz _d)
        {
            this.d = _d;
        }
        public int add(tentity dept)
        {
            d.Set<tentity>().Add(dept);
            return d.SaveChanges();
        }

        public int delete(int id)
        {
            var res = d.Set<tentity>().Find(id);
            d.Set<tentity>().Remove(res);
            return d.SaveChanges();
        }

        public tentity getabyid(int id)
        {
            var res = d.Set<tentity>().Find(id);
            return res;
        }

        public IQueryable<tentity> getall()
        {
            return d.Set<tentity>();
        }

        public int update(tentity dept)
        {
            var x = d.Set<tentity>().Find(dept.Id);

            if(x is not null)
            {
                d.Set<tentity>().Update(dept); ;
                return d.SaveChanges();
            }
           
            return 0;
        }

    }
}
