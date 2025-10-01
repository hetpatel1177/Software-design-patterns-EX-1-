using System;


namespace AdapterDemo
{
    class Program
    {
        static void Main(string[] args)
        {
        // external sensor (adaptee) returns Celsius
            var celsiusSensor = new CelsiusSensor();


            // our system needs Fahrenheit via ITemperatureProvider
            ITemperatureProvider sensorAdapter = new CelsiusToFahrenheitAdapter(celsiusSensor);


            double tempF = sensorAdapter.GetTemperatureFahrenheit();
            Console.WriteLine($"Temperature from adapter: {tempF:F2} °F");


            Console.WriteLine("Adapter demo finished.");
        }
    }
}