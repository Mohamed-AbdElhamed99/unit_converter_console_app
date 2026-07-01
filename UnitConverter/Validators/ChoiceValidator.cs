using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConverter.Validators
{
    public static class ChoiceValidator
    {
        public static bool Validate(string input , string[] options)
        {
            return options.Contains(input);
        }
    }
}
