namespace StrategyDemo
{
    public class PaymentContext
    {
        private IPaymentStrategy? _strategy;


        public void SetStrategy(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }


        public void Pay(decimal amount)
        {
            if (_strategy == null) throw new System.InvalidOperationException("Payment strategy not set.");
            _strategy.Pay(amount);
        }
    }
}