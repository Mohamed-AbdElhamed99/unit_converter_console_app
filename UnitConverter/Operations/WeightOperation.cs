using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConverter.Operations
{
    public class WeightOperation : Operation
    {
        public WeightOperation() 
        {
            this.Name = "Convert Weights";
            this.Key = "W";
            this.Parameters = new Dictionary<string, double>
            {
                ["mg"] = 0.001,           // milligram
                ["g"] = 1.0,               // gram (base)
                ["kg"] = 1000.0,           // kilogram
                ["metric_ton"] = 1_000_000.0,  // tonne

                ["ounce"] = 28.3495,       // avoirdupois ounce
                ["pound"] = 453.592,       // avoirdupois pound
                ["stone"] = 6350.29,       // 14 pounds
                ["us_ton"] = 907_185.0,    // short ton (2000 lb)
                ["uk_ton"] = 1_016_047.0   // long ton (2240 lb)
            };
        }

    }
}
