namespace DecoratorDemo
{
    public abstract class CondimentDecorator : IBeverage
    {
        protected readonly IBeverage _beverage;
        protected CondimentDecorator(IBeverage beverage) { _beverage = beverage; }
        public abstract string GetDescription();
        public abstract double GetCost();
    }
}