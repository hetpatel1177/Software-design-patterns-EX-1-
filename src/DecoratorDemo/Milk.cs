namespace DecoratorDemo
{
    public class Milk : CondimentDecorator
    {
        public Milk(IBeverage beverage) : base(beverage) { }
        public override string GetDescription() => _beverage.GetDescription() + ", Milk";
        public override double GetCost() => _beverage.GetCost() + 0.30;
    }
}