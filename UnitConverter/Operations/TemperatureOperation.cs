using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConverter.Operations
{
    public class TemperatureOperation : Operation
    {
        public TemperatureOperation()
        {
            this.Name = "Convert Temperature";
            this.Key = "T";
            this.AllowNegative = true;
        }

        public override double Convert(double userInputValue, string fromUnit, string toUnit)
        {
            double celsius = ToCelsius(userInputValue, fromUnit);
            return FromCelsius(celsius, toUnit);
        }

        private double ToCelsius(double value, string unit)
        {
            switch (unit)
            {
                case "celsius": return value;
                case "fahrenheit": return (value - 32) * 5.0 / 9.0;
                case "kelvin": return value - 273.15;
                default: throw new ArgumentException($"Unknown unit: {unit}");
            }
        }

        private double FromCelsius(double celsius, string unit)
        {
            switch (unit)
            {
                case "celsius": return celsius;
                case "fahrenheit": return celsius * 9.0 / 5.0 + 32;
                case "kelvin": return celsius + 273.15;
                default: throw new ArgumentException($"Unknown unit: {unit}");
            }
        }
    }
}