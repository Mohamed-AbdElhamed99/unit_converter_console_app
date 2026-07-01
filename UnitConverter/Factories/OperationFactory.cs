using System;
using System.Collections.Generic;
using System.Text;
using UnitConverter.Operations;

namespace UnitConverter.Factories
{
    public static class OperationFactory
    {
        public static Operation create(string operationKey)
        {
            switch(operationKey)
            {
                case "T": return new TemperatureOperation();
                case "W": return new WeightOperation();
                case "L": return new LengthOperation();
                case "P": return new PressureOperation();
                case "V": return new VolumeOperation();
                default: throw new Exception("Invalid Operation");
            }
        }
    }
}
