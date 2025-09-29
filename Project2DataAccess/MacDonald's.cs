using Project2Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2DataAccess
{
    public class MacDonald_s : IHamburgerDal
    {
        List<Hamburger> _hamburgers2;
        public MacDonald_s()
        {
            _hamburgers2 = new List<Hamburger>
            {
                new Hamburger { HamburgerId = 1, HamburgerName = "Big Tasty Classic", HamburgerType = "Meat", Price = 400 },
                new Hamburger { HamburgerId = 2, HamburgerName = "Triple Cheeseburger", HamburgerType = "Meat", Price = 350 },
                new Hamburger { HamburgerId = 3, HamburgerName = "Big Tasty Chicken", HamburgerType = "Chicken", Price = 200 },
                new Hamburger { HamburgerId = 4, HamburgerName = "McChicken", HamburgerType = "Chicken", Price = 150 },
                new Hamburger { HamburgerId = 5, HamburgerName = "Big Mac", HamburgerType = "Meat", Price = 450 }
            };
        }
        public void Add(Hamburger entitiy)
        {
            _hamburgers2.Add(entitiy);
        }

        public void Delete(Hamburger entitiy)
        {
            _hamburgers2.Remove(entitiy);
        }

        public List<Hamburger> GetAll()
        {
            return _hamburgers2;
        }
    }
}
