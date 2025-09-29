using Project2Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2DataAccess
{
    public class BurgerKing : IHamburgerDal
    {
        List<Hamburger> _hamburgers;
        public BurgerKing()
        {
            _hamburgers = new List<Hamburger>
            {
                new Hamburger { HamburgerId = 1, HamburgerName = "Whooper", HamburgerType = "Meat", Price = 300 },
                new Hamburger { HamburgerId = 2, HamburgerName = "Texas Smokehouse", HamburgerType = "Meat", Price = 350 },
                new Hamburger { HamburgerId = 3, HamburgerName = "Classic Chicken", HamburgerType = "Chicken", Price = 200 },
                new Hamburger { HamburgerId = 4, HamburgerName = "Spicey Chicken", HamburgerType = "Chicken", Price = 250 },
                new Hamburger { HamburgerId = 5, HamburgerName = "Big King", HamburgerType = "Meat", Price = 400 }
            };
        }
        public void Add(Hamburger entitiy)
        {
            _hamburgers.Add(entitiy);
        }

        public void Delete(Hamburger entitiy)
        {
            _hamburgers.Remove(entitiy);
        }

        public List<Hamburger> GetAll()
        {
            return _hamburgers;
        }

        
    }
}
