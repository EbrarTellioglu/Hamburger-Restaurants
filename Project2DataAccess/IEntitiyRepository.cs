using Project2Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2DataAccess
{
    public interface IEntitiyRepository<T> where T : class, IEntitiy, new()
    {
        List<T> GetAll();
        void Add(T entitiy);
        
        void Delete(T entitiy);
    }
}
