using System;
using System.Collections.Generic;

namespace IThubShop
{
    public class InsufficientStockException : Exception
    {
        public InsufficientStockException(string message) : base(message) { }
    }

    public class EmptyCartException : Exception
    {
        public EmptyCartException(string message) : base(message) { }
    }

    public class Product
    {
        public string Name;
        public double Price;
        public int Stock;

        public Product(string name, double price, int stock)
        {
            if (price < 0) throw new ArgumentException("Цена меньше 0!");
            if (stock < 0) throw new ArgumentException("Склад меньше 0!");

            Name = name;
            Price = price;
            Stock = stock;
        }
    }

    public class Cart
    {
        private List<Product> products = new List<Product>();
        private List<int> quantities = new List<int>();

        public void AddProduct(Product product, int quantity)
        {
            if (quantity > product.Stock)
            {
                throw new InsufficientStockException("Мало товара на складе!");
            }

            products.Add(product);
            quantities.Add(quantity);
            product.Stock -= quantity;

            Console.WriteLine("Товар добавлен в корзину");
        }

        public void Checkout()
        {
            if (products.Count == 0)
            {
                throw new EmptyCartException("Корзина пустая!");
            }

            Console.WriteLine("Заказ оформлен!");
            double total = 0;

            for (int i = 0; i < products.Count; i++)
            {
                double sum = products[i].Price * quantities[i];
                total += sum;
                Console.WriteLine(products[i].Name + " - " + quantities[i] + " шт.");
            }

            Console.WriteLine("Итого: " + total);
            products.Clear();
            quantities.Clear();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Product item1 = new Product("Клюшка", 25000, 5);
            Cart cart = new Cart();

            try
            {
                cart.Checkout();
            }
            catch (EmptyCartException ex)
            {
                Console.WriteLine(ex.Message);
            }

            try
            {
                cart.AddProduct(item1, 10);
            }
            catch (InsufficientStockException ex)
            {
                Console.WriteLine(ex.Message);
            }

            try
            {
                cart.AddProduct(item1, 2);
                cart.Checkout();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}
