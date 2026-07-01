using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConverter.Validators
{
    public static class ValueInputValidator
    {
        public static bool Validate(string value  , out double result, bool allowNegative = false)
        {
            if(!NumericValidator.Validate(value, out result)) return false;

            return RangeValidator.Validate(result, allowNegative);
        }
    }
}
