using System;
using System.Collections.Generic;
using System.Text;


namespace UnitConverter.Operations
{
    public abstract class Operation
    {
        public string Name { get; protected set; }

        public string Key { get; protected set; }
        public bool AllowNegative { get; protected set; } = false;

        public Dictionary<string , double> Parameters { get; protected set; }

        public void log(string message)
        {
            History.Log(message);
        }

        public virtual double Convert(double userInputValue, string fromUnit, string toUnit)
        {
            double valueInBase = userInputValue * this.Parameters[fromUnit];
            double result = valueInBase / this.Parameters[toUnit];
            return result;
        }
    }
}
