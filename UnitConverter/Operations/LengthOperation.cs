using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConverter.Operations
{
    public class LengthOperation : Operation
    {
        public LengthOperation() 
        {
            this.Name = "Convert Length";
            this.Key = "L";
            this.Parameters = new Dictionary<string, double>
            {
                ["mm"] = 0.001,         // millimeter
                ["cm"] = 0.01,          // cen  timeter
                ["m"] = 1.0,            // meter (base)
                ["km"] = 1000.0,        // kilometer

                ["inch"] = 0.0254,      // inch
                ["foot"] = 0.3048,      // foot (12 inches)
                ["yard"] = 0.9144,      // yard (3 feet)
                ["mile"] = 1609.34      // mile (5280 feet)
            };
        }

    }
}
