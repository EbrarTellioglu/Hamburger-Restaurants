using Project2Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2DataAccess
{
    public class CustomerDalMacDonald_s : ICustomerDal
    {
        List<Customer> _customers2;
        public CustomerDalMacDonald_s()
        {
            _customers2 = new List<Customer>
            {
                new Customer { CustomerId = 1, CustomerName = "Tuğçe", HamburgerId = 3 ,TotalPrice = 1 },
                new Customer { CustomerId = 2, CustomerName = "Dilara", HamburgerId = 1 , TotalPrice = 1 },
                new Customer { CustomerId = 3, CustomerName = "Ebrar", HamburgerId = 3 , TotalPrice = 1 },
                new Customer { CustomerId = 4, CustomerName = "Melike", HamburgerId = 5 , TotalPrice = 1 },
                new Customer { CustomerId = 5, CustomerName = "Sümeyye", HamburgerId = 4 , TotalPrice = 1 },
            };
        }
        public void Add(Customer entitiy)
        {
            _customers2.Add(entitiy);
        }

        public void Delete(Customer entitiy)
        {
            _customers2.Remove(entitiy);
        }

        public List<Customer> GetAll()
        {
            return _customers2;
        }
    }
}
