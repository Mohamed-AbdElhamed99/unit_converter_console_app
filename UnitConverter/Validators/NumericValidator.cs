using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConverter.Validators
{
    public static class NumericValidator
    {
        public static bool Validate(string input, out double result)
        {
            return double.TryParse(input, out result);
        }
    }
}
