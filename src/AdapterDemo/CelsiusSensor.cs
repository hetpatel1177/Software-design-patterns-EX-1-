using System;


namespace AdapterDemo
{
// Adaptee (third-party)
    public class CelsiusSensor
    {
        private readonly Random _rnd = new();
        public double ReadTemperatureCelsius()
        {
            // simulate a sensor reading
            return 20.0 + _rnd.NextDouble() * 15.0; // 20..35°C
        }
    }
}