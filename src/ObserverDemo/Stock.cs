using System.Collections.Generic;


namespace ObserverDemo
{
    public class Stock
    {
        private readonly List<IInvestor> _investors = new();


        public string Symbol { get; }
        public decimal Price { get; private set; }


        public Stock(string symbol, decimal initialPrice)
        {
            Symbol = symbol;
            Price = initialPrice;
        }


        public void Attach(IInvestor inv)
        {
            if (!_investors.Contains(inv)) _investors.Add(inv);
        }


        public void Detach(IInvestor inv)
        {
            if (_investors.Contains(inv)) _investors.Remove(inv);
        }


        public void SetPrice(decimal newPrice)
        {
            Price = newPrice;
            Notify();
        }


        private void Notify()
        {
            foreach (var inv in _investors)
            {
                inv.Update(this);
            }
        }
    }
}