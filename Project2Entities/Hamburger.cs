using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2Entities
{
    public class Hamburger:IEntitiy
    {
        public int HamburgerId { get; set; }
        public string HamburgerName { get; set; }
        public string HamburgerType { get; set; }
        public decimal Price { get; set; }  
    }
}
