using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConverter.Operations
{
    public class VolumeOperation : Operation
    {
        public VolumeOperation()
        {
            this.Name = "Convert Volume";
            this.Key = "V";
            this.Parameters = new Dictionary<string, double>
            {
                ["ml"] = 0.001,           // milliliter
                ["l"] = 1.0,              // liter (base)
                ["cubic_meter"] = 1000.0, // 1 m³ = 1000 L

                ["teaspoon"] = 0.00492892,
                ["tablespoon"] = 0.0147868,
                ["fl_oz"] = 0.0295735,    // US fluid ounce
                ["cup"] = 0.236588,       // US cup
                ["pint"] = 0.473176,      // US pint
                ["quart"] = 0.946353,     // US quart
                ["gallon"] = 3.78541      // US gallon
            };
        }
    }
}