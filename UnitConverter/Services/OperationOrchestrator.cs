using System;
using System.Collections.Generic;
using System.Text;
using UnitConverter.Factories;
using UnitConverter.Operations;
using UnitConverter.Validators;

namespace UnitConverter.Services
{
    public class OperationOrchestrator 
    {
        public void handle()
        { 
            var operationKey = getOperationKey();
            var selectedOperation = OperationFactory.create(operationKey);
            var fromUnit = getUnit(selectedOperation , $"Choose {selectedOperation.Name} From Unit : ");
            var toUnit = getUnit(selectedOperation , $"Choose {selectedOperation.Name} To Unit : ");
            var value = getValue( selectedOperation );
            var result = selectedOperation.Convert(value, fromUnit, toUnit);
            var record = $"{value} {fromUnit} = {result} {toUnit}";
            selectedOperation.log(record);
            Console.WriteLine(record);
        }

        private string getOperationKey()
        {
            Console.WriteLine("Choose Operation needed : ");
            displayOperationsOptions();
            string input = Console.ReadLine();

            while (!ChoiceValidator.Validate(input, ["W", "L", "V", "T", "P"]))
            {
                Console.WriteLine("Wrong input please choose valid operation : ");
                displayOperationsOptions();
                input = Console.ReadLine();
            }
            return input;
        }

        private string getUnit(Operation operation , string message)
        {
            Console.WriteLine(message);

            foreach (var key in operation.Parameters.Keys) Console.WriteLine(key);
            Console.WriteLine();

            var unit = Console.ReadLine();
            ChoiceValidator.Validate(unit, operation.Parameters.Keys.ToArray());

            while (!ChoiceValidator.Validate(unit, operation.Parameters.Keys.ToArray()))
            {
                Console.WriteLine("Wrong input please choose valid unit : ");
                unit = Console.ReadLine();
            }

            return unit;
        }

        private void displayOperationsOptions()
        {
            Console.WriteLine("(W)  Convert Weights");
            Console.WriteLine("(L)  Convert Length");
            Console.WriteLine("(V)  Convert Volume");
            Console.WriteLine("(T)  Convert Temperature");
            Console.WriteLine("(P)  Convert Pressure");
        }

        private double getValue(Operation operation)
        {
            Console.WriteLine("Enter value to convert: ");
            var input = Console.ReadLine();
            double result;

            while (!ValueInputValidator.Validate(input, out result, operation.AllowNegative))
            {
                Console.WriteLine("Invalid value, enter value again: ");
                input = Console.ReadLine();
            }

            return result;
        }
    }
}
