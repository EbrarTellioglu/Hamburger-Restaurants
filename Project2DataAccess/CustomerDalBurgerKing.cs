using Project2Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2DataAccess
{
    public class CustomerDalBurgerKing : ICustomerDal
    {
        List<Customer> _customers;
        public CustomerDalBurgerKing()
        {
            _customers = new List<Customer>
            {
                new Customer { CustomerId = 100, CustomerName = "Tuğçe", HamburgerId = 3, TotalPrice = 1 },
                new Customer { CustomerId = 200, CustomerName = "Dilara", HamburgerId = 3, TotalPrice = 1 },
                new Customer { CustomerId = 300, CustomerName = "Ebrar", HamburgerId = 5, TotalPrice = 1 },
                new Customer { CustomerId = 400, CustomerName = "Melike", HamburgerId = 2, TotalPrice = 1 },
                new Customer { CustomerId = 500, CustomerName = "Sümeyye", HamburgerId = 1,TotalPrice = 1 },
            };
        }
        public void Add(Customer entitiy)
        {
            _customers.Add(entitiy);
        }

        public void Delete(Customer entitiy)
        {
            _customers.Remove(entitiy);
        }

        public List<Customer> GetAll()
        {
            return _customers;
        }
    }
}
