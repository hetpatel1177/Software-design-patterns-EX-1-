using System;


namespace StrategyDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            var context = new PaymentContext();


            context.SetStrategy(new CreditCardPayment("4111-xxxx-xxxx-1111"));
            context.Pay(49.99m);


            context.SetStrategy(new UpiPayment("het@upi"));
            context.Pay(19.50m);


            context.SetStrategy(new PayPalPayment("user@example.com"));
            context.Pay(99.00m);


            Console.WriteLine("Strategy demo finished.");
        }
    }
}