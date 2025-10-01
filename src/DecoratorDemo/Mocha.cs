namespace DecoratorDemo
{
    public class Mocha : CondimentDecorator
    {
        public Mocha(IBeverage beverage) : base(beverage) { }
        public override string GetDescription() => _beverage.GetDescription() + ", Mocha";
        public override double GetCost() => _beverage.GetCost() + 0.50;
    }
}