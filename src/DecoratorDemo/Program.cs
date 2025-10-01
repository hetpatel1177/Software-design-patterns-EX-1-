using System;


namespace DecoratorDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            IBeverage beverage = new Espresso();
            Console.WriteLine($"{beverage.GetDescription()} - ${beverage.GetCost():F2}");


            beverage = new Milk(beverage);
            Console.WriteLine($"{beverage.GetDescription()} - ${beverage.GetCost():F2}");


            beverage = new Mocha(beverage);
            Console.WriteLine($"{beverage.GetDescription()} - ${beverage.GetCost():F2}");


            Console.WriteLine("Decorator demo finished.");
        }
    }
}