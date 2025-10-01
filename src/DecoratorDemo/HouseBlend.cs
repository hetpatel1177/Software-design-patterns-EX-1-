namespace DecoratorDemo
{
    public class HouseBlend : IBeverage
    {
        public string GetDescription() => "House Blend Coffee";
        public double GetCost() => 1.50;
    }
}