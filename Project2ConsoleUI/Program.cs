using Project2Buisness;
using Project2DataAccess;

namespace Project2ConsoleUI
{
    class Program
    {
        static void Main(string[] args)
        {
            HamburgerManager hamburgerManager = new HamburgerManager(new BurgerKing());
            foreach(var hamburger in hamburgerManager.GetAll())
            {
                Console.WriteLine("Hamburger No: " +hamburger.HamburgerId+ " -Hamburger Name: "+hamburger.HamburgerName+" -Hamburger Type: "+hamburger.HamburgerType+" -Price: "+hamburger.Price);
            }

            Console.WriteLine("-------------------------------------------------------------------------");

            CustomerManager customerManager = new CustomerManager(new CustomerDalBurgerKing());
            foreach (var customer in customerManager.GetAll())
            {
                Console.WriteLine("Order No: "+customer.CustomerId+ " -Customer Name: " + customer.CustomerName + " -Hamburger No: " + customer.HamburgerId);
            }
        }
    }
}
