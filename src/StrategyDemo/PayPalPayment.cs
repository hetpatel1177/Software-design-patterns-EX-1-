using System;


namespace StrategyDemo
{
    public class PayPalPayment : IPaymentStrategy
    {
        private readonly string _email;
        public PayPalPayment(string email) { _email = email; }


        public void Pay(decimal amount)
        {
            Console.WriteLine($"Processing PayPal payment of ${amount} from {_email}...");
            Console.WriteLine("PayPal payment processed.");
        }
    }
}