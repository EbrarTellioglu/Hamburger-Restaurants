using Project2DataAccess;
using Project2Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2Buisness
{
    public class HamburgerManager
    {
        IHamburgerDal _hamburgerdal;
        public HamburgerManager(IHamburgerDal hamburgerDal)
        {
            _hamburgerdal = hamburgerDal;
        }
        public List<Hamburger> GetAll()
        {
            return _hamburgerdal.GetAll();
        }
    }
}
