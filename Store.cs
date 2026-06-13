using System;
using System.Collections.Generic;
using System.Collections;
using System.Text;

namespace FinalProject
{
    class Store : GenericStore
    {
      
        private Hashtable categoryList = new Hashtable();
        private int sumEmoloyees = 0 ;

        
        public int SumEmoloyees { get => sumEmoloyees; }

        public override void openStore() { isOpen = true; }
        public override void closeStore() { isOpen = false; }
        public override int getTotalProductsCount() { return totalProducts; }
        public override float getTotalSumOfPurchase() { return totalSumPurchase; }

        public void AddEmployee()
        {
            this.sumEmoloyees++;
        }

        public void AddCategory(string categoryName)
        {
            if (this.categoryList.ContainsKey(categoryName))
            {
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Red;
                
                Console.WriteLine("you try to  add category that's already exist..");
                Console.ResetColor();

                return;
            }
           

            categoryList.Add(categoryName, new List<Product>());
            Console.WriteLine("category added succefully !");
        }
        public void AddProduct(Product product)
        {
            if (!this.categoryList.ContainsKey(product.Category))
                categoryList.Add(product.Category, new List<Product>());

            foreach (Product item in (List<Product>)categoryList[product.Category])
            {
                if (item.Catalog_number == product.Catalog_number)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.WriteLine("you try to  add product that's already exist..");
                    Console.ResetColor();
                    return;
                }

            }
            ((List<Product>)categoryList[product.Category]).Add(product);
            this.totalProducts++;
            Console.WriteLine($"product {product.NameProduct} added succefully!");
        }


        public void RemoveProduct(string category, string catalogNumber)
        {
            if (!this.categoryList.ContainsKey(category))
            {
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("this category does not exist");
                Console.ResetColor();

                return;
            }

            foreach (Product item in (List<Product>)categoryList[category])
            {
                if (item.Catalog_number == catalogNumber)
                {
                    ((List<Product>)categoryList[category]).Remove(item);
                    this.totalProducts--;
                    Console.WriteLine($"product {catalogNumber} removed succefully!");

                    return;
                }
            }
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"this product with catalog number: {catalogNumber} does not exist");
            Console.ResetColor();
        }

        public void ChangePrice(string CatalogNumber, string category, float newPrice)
        {
            foreach (Product item in (List<Product>)categoryList[category])
            {
                if (item.Catalog_number == CatalogNumber)
                {
                    item.Price = newPrice;

                    Console.WriteLine($"price of {item.NameProduct} Changed  succefully!");

                    return;
                }

            }
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"this product with catalog number: {CatalogNumber} does not exist");
            Console.ResetColor();
            
        }

        public bool ChekProduct(string category, string catalogNumber)
        {
            foreach (Product item in (List<Product>)categoryList[category])
            {
                if (item.Catalog_number == catalogNumber)

                    return true;


            }
            return false;
        }
        public void SearchProduct()
        {
            Hashtable categorys = new Hashtable();
            int count = 0;
            Console.WriteLine();
            if (categoryList.Count == 0)
            {
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Red;    
                Console.WriteLine("no products now, please try later!");
                Console.ResetColor();
                return;
            }
            foreach (string s in categoryList.Keys)
            {
                Console.WriteLine($"{++count}=> {s}");
//                categorys.Add(count, s);
            }
            Console.WriteLine();
            Console.WriteLine("enter number of category");
            Console.WriteLine();
            int num = int.Parse(Console.ReadLine());
            Hashtable products = new Hashtable();
            count = 0;
            foreach (Product item in (List<Product>)categoryList[categorys[num]])
            {
                Console.Write($"{++count}=> ");
                item.Print();
  //              products.Add(count, item);
            }
            Console.WriteLine();


        }
        public void AddToCart(Customer customer)
        {
            if (categoryList.Count == 0)
            {
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("no products now, please try later!");
                Console.ResetColor();
                return;
            }
            Hashtable categorys = new Hashtable();
            int count=0;
            Console.WriteLine();
            foreach (string s in categoryList.Keys)
            {
                Console.WriteLine($"{++count}=> {s}");
                categorys.Add(count, s);
            }
            Console.WriteLine();
            Console.WriteLine("enter number of category");
            Console.WriteLine();
            int num = int.Parse(Console.ReadLine());
            Hashtable products = new Hashtable();
            count = 0;
            foreach (Product item in (List<Product>)categoryList[categorys[num]])
            {
                Console.Write($"{++count}=> ");

                item.Print();
               products.Add(count, item );
            }
            
            Console.WriteLine();
            Console.WriteLine("\n for add product to your cart, enter number of product \n");
            num = int.Parse(Console.ReadLine());

            Console.WriteLine("enter sum of product");
            int sumProducts = int.Parse(Console.ReadLine());
            
            for (int i = 0; i < sumProducts; i++)
            {
                Product x = (Product)products[num];
                x.Print();
            }

        }
    }
}