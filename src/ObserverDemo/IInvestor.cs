namespace ObserverDemo
{
    public interface IInvestor
    {
        string Name { get; }
        void Update(Stock stock);
    }
}