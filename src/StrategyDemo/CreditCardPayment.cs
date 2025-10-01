using System;


namespace StrategyDemo
{
    public class CreditCardPayment : IPaymentStrategy
    {
        private readonly string _cardNumber;


        public CreditCardPayment(string cardNumber)
        {
            _cardNumber = cardNumber;
        }


        public void Pay(decimal amount)
        {
            // here you would integrate with CC gateway; this is a demo
            Console.WriteLine($"Processing credit card payment of ${amount} using card {_cardNumber}...");
            Console.WriteLine("Credit card payment processed.");
        }
    }
}