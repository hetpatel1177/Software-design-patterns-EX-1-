namespace DecoratorDemo
{
    public class Espresso : IBeverage
    {
        public string GetDescription() => "Espresso";
        public double GetCost() => 2.00;
    }
}