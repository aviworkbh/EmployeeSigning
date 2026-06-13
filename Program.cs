using System;
using System.Timers;

namespace FinalProject
{
    class Program
    {
        static void Main(string[] args)
        {


            Store store = new Store();
            string firstName, lastName, phoneNumber, email;
            int id;
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("wellcome to the store.\n");
            Console.ResetColor();

            Console.WriteLine("please  enter your first name");
            firstName = Console.ReadLine();

            Console.WriteLine("please  enter your last name");
            lastName = Console.ReadLine();

            Console.WriteLine("please  enter your phone number ");
            phoneNumber = Console.ReadLine();

            Console.WriteLine("please  enter your email address");
            email = Console.ReadLine();

            Console.WriteLine("please  enter your id");
            id = int.Parse(Console.ReadLine());

            bool running = true;
            while (running)
            {

                Console.WriteLine("\n enter te right number to choice your status. " + "\n" +
                "1 > manager.\n" +
                "2 > employee\n" +
                "3 > custumer ");
                int firstChoice = int.Parse(Console.ReadLine());

                switch (firstChoice)
                {
                    case 1:
                        Console.WriteLine("please enter your workerID");
                        string managerWorkID = Console.ReadLine();
                        Manager manager = Manager.Instance(managerWorkID, firstName, lastName, phoneNumber, email, id, store);
                        ManagerInterface(manager);
                        break;
                    case 2:
                        Console.WriteLine("please enter your workerID");
                        string employeeWorkID = Console.ReadLine();
                        Employee employee = new Employee(employeeWorkID, firstName, lastName, phoneNumber, email, id, store);
                        EmployeeInterface(employee);

                        break;
                    case 3:
                        Customer customer = new Customer(firstName, lastName, phoneNumber, email, id, store);
                        CustomerInterface(customer);
                        break;
                }

                Console.WriteLine("to continue in the store enter 1. to exit enter other number");
                int pres = int.Parse(Console.ReadLine());
                if (pres != 1)
                {
                    running = !running;
                }
            }




        }
        public static void ManagerInterface(Manager manager)
        {
            bool manageRunning = true;

            while (manageRunning)
            {
                Console.WriteLine("choice your option by chooce the right number.");

                Console.WriteLine("1 >add a category of products");
                Console.WriteLine("2 >add a product");
                Console.WriteLine("3 >remove a product");
                Console.WriteLine("4 >search a product");
                Console.WriteLine("5 >change price product");
                int selected = int.Parse(Console.ReadLine());


                switch (selected)
                {
                    case 1:
                        Console.WriteLine("enter your category");
                        string category = Console.ReadLine();
                        manager.AddCategory(category);
                        ManagerInterface(manager);

                        break;
                    case 2:
                        Console.WriteLine("please enter the name of product");
                        string nameProduct = Console.ReadLine();
                        Console.WriteLine("please enter the catalog number of product");
                        string catalog_umber = Console.ReadLine();
                        Console.WriteLine("please enter the desired price for product");
                        float priceOfProduct = float.Parse(Console.ReadLine());
                        Console.WriteLine("please enter the category name of product");
                        string categoryOfProduct = Console.ReadLine();
                        Product newProduct = new Product(nameProduct, catalog_umber, priceOfProduct, categoryOfProduct);
                        manager.AddProduct(newProduct);
                        break;
                    case 3:
                        Console.WriteLine("please enter the category name of product");
                        string _categoryOfProduct = Console.ReadLine();
                        Console.WriteLine("please enter the catalog number of product");
                        string _catalog_umber = Console.ReadLine();
                        manager.RemoveProduct(_categoryOfProduct, _catalog_umber);
                        break;
                    case 4:
                        manager.SearchForProduct();
                        break;
                    case 5:
                        Console.WriteLine("please add the catalog number");
                        string CatalogNumber = Console.ReadLine();
                        Console.WriteLine("please add the category of product");
                        string categoryNumber = Console.ReadLine();
                        Console.WriteLine("please add the new price");
                        float newPrice = float.Parse(Console.ReadLine());
                        manager.ChangePrice(CatalogNumber, categoryNumber, newPrice);
                        break;
                }
                Console.WriteLine("\nto continue as manager enter 1. to exit enter any other number");
                int pres = int.Parse(Console.ReadLine());
                if(pres != 1)
                {
                    manageRunning = !manageRunning;
                }
            }

        }

        public static void EmployeeInterface(Employee employee)
        {
            bool employyeRunning = true;
            while (employyeRunning)
            {
                Console.WriteLine("choice your option by chooce the right number.");
                Console.WriteLine("1 >add a product");
                Console.WriteLine("2 >search a product");
                int selected = int.Parse(Console.ReadLine());
                switch (selected)
                {
                    case 1:

                        Console.WriteLine("please enter the name of product");
                        string nameProduct = Console.ReadLine();
                        Console.WriteLine("please enter the catalog number of product");
                        string catalog_umber = Console.ReadLine();
                        Console.WriteLine("please enter the desired price for product");
                        float priceOfProduct = float.Parse(Console.ReadLine());
                        Console.WriteLine("please enter the category name of product");
                        string categoryOfProduct = Console.ReadLine();
                        Product newProduct = new Product(nameProduct, catalog_umber, priceOfProduct, categoryOfProduct);
                        employee.AddProduct(newProduct);
                        break;
                    case 2:
                        employee.SearchForProduct();
                        break;
                }
                Console.WriteLine("\nto continue as employye enter 1. to exit enter any other number");
                int pres = int.Parse(Console.ReadLine());
                if (pres != 1)
                {
                    employyeRunning = !employyeRunning;
                }
            }

        }
        public static void CustomerInterface(Customer customer)
        {
            bool customerRunning = true;
            while (customerRunning)
            {
                Console.WriteLine("choice your option by chooce the right number.");
                Console.WriteLine("1 >search a product");
                Console.WriteLine("2 >add a product to the cart");

                int selected = int.Parse(Console.ReadLine());
                switch (selected)
                {
                    case 1:
                        customer.SearchForProduct();
                        break;
                    case 2:
                        customer.AddToCart(customer);
                        break;
                }

                Console.WriteLine("\n to continue as customer enter 1. to exit enter any other number");
                int pres = int.Parse(Console.ReadLine());
                if (pres != 1)
                {
                    customerRunning = !customerRunning;
                }
            }
            
            
        }

    }
}
