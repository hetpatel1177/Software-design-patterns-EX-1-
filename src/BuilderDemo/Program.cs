using System;


namespace BuilderDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            var builder = new UserBuilder("Het.patel@example.com", "Het Patel");


            var user = builder
            .WithPhone("+91-9876543210")
            .WithAddress("Ahmedabad, Gujarat, India")
            .WithAge(21)
            .WithPreference("newsletter", "weekly")
            .Build();


            Console.WriteLine(user);
            Console.WriteLine("Builder demo finished.");
        }
    }
}