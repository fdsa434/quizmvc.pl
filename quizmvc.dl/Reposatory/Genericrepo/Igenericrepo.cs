using quizmvc.dl.models;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quizmvc.dl.Reposatory.Genericrepo
{
    public interface IGenericreposatory<tentity> where tentity:baseentity


    {
        public IQueryable<tentity> getall();
        public tentity getabyid(int id);
        public int update(tentity dept);
        public int add(tentity dept);
        public int delete(int id);
    }
}
