using System;


namespace StrategyDemo
{
    public class UpiPayment : IPaymentStrategy
    {
        private readonly string _upiId;
        public UpiPayment(string upiId) { _upiId = upiId; }


        public void Pay(decimal amount)
        {
            Console.WriteLine($"Processing UPI payment of ${amount} from {_upiId}...");
            Console.WriteLine("UPI payment processed.");
        }
    }
}