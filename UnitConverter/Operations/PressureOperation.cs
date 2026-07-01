using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConverter.Operations
{
    public class PressureOperation : Operation
    {
        public PressureOperation()
        {
            this.Name = "Convert Pressure";
            this.Key = "P";
            this.Parameters = new Dictionary<string, double>
            {
                ["pascal"] = 1.0,           // base
                ["kilopascal"] = 1000.0,
                ["bar"] = 100000.0,
                ["atm"] = 101325.0,         // standard atmosphere
                ["psi"] = 6894.76,          // pounds per square inch
                ["torr"] = 133.322,         // mmHg, roughly
                ["mmhg"] = 133.322
            };
        }
    }
}