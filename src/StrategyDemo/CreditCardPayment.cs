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
            Console.WriteLine($"Processing credit card payment of ${amount} using card {_cardNumber}...");
            Console.WriteLine("Credit card payment processed.");
        }
    }
}
