using System;


namespace ObserverDemo
{
    public class Investor : IInvestor
    {
        public string Name { get; }


            public Investor(string name)
            {
            Name = name ?? throw new System.ArgumentNullException(nameof(name));
            }


            public void Update(Stock stock)
            {
            Console.WriteLine($"[Investor: {Name}] Notified => {stock.Symbol} price changed to ${stock.Price}");
        }
    }
}