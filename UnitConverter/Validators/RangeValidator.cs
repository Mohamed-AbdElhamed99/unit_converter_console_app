using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConverter.Validators
{
    public static class RangeValidator
    {
        public static bool Validate(double value , bool allowNegative = false)
        {
            return allowNegative || value >= 0;
        }
    }
}
