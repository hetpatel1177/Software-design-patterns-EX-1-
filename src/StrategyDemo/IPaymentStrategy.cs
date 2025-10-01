namespace StrategyDemo
{
    public interface IPaymentStrategy
    {
        void Pay(decimal amount);
    }
}