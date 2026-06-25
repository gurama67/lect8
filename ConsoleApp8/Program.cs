namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            produkti p = new produkti();

            p.Id = 1;
            p.Name = "Pizza";
            p.Price = 20;
            p.Nuts = false;
            p.Vegeterian = false;
            p.Spiciness = 3;
            p.Category = "Food";

            p.PrintInfo();

            Console.WriteLine("Vegeterian? " + p.IsVegeterianProduct());

            p.ApplyDiscount(10);
            Console.WriteLine("New price: " + p.Price);
        }
    }
}
