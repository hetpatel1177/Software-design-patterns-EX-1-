using System;


namespace ObserverDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            var apple = new Stock("AAPL", 150.00m);


            var investor1 = new Investor("Alice");
            var investor2 = new Investor("Bob");


            apple.Attach(investor1);
            apple.Attach(investor2);


            Console.WriteLine("Initial price: $" + apple.Price);


            apple.SetPrice(155.25m);
            apple.SetPrice(149.80m);


            apple.Detach(investor2);


            apple.SetPrice(160.00m);


            Console.WriteLine("Observer demo finished.");
        }
    }
}