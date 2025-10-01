namespace AdapterDemo
{
// Adapter
    public class CelsiusToFahrenheitAdapter : ITemperatureProvider
    {
        private readonly CelsiusSensor _sensor;
        public CelsiusToFahrenheitAdapter(CelsiusSensor sensor) { _sensor = sensor; }


        public double GetTemperatureFahrenheit()
        {
            var c = _sensor.ReadTemperatureCelsius();
            return c * 9.0 / 5.0 + 32.0;
        }
    }
}