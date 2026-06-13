using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject
{
    class Cart
    {

        private List<Product> products;
        public void AddProduct(Product singleProduct)
        {
            products.Add(singleProduct);
        }
        public void RemoveProduct(Product singleProduct)
        {
            products.Remove(singleProduct);
        }
    }
    class Customer: Person
    {
        Cart cart;

        public Customer(string firstName, string lastName, string phoneNumber, string email, int id, Store store)
            :base(firstName, lastName, phoneNumber, email, id,store)
        {
            this.Cart = new Cart();
        }

        internal Cart Cart { get => cart; set => cart = value; }

        public void AddToCart(Customer customer)
        {
            this.store.AddToCart(customer);
        }
    }
}
