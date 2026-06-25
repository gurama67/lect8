using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8
{
    internal class produkti
    { 
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public bool Nuts { get; set; }
        public string Image { get; set; }
        public bool Vegeterian { get; set; }
        public int Spiciness { get; set; }
        public string Category { get; set; }

        public void ApplyDiscount(double percent)
        {
            Price = Price - (Price * percent / 100);
        }

        public void PrintInfo()
        {
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Price: " + Price);
            Console.WriteLine("Nuts: " + Nuts);
            Console.WriteLine("Vegeterian: " + Vegeterian);
            Console.WriteLine("Spiciness: " + Spiciness);
            Console.WriteLine("Category: " + Category);
        }

        
        public bool IsVegeterianProduct()
        {
            return Vegeterian == true;
        }
    }
}
