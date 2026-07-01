using System.Runtime.InteropServices.Swift;
using UnitConverter.Services;

namespace UnitConverter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true) {
                Console.WriteLine("Choose your action");
                Console.WriteLine("h history");
                Console.WriteLine("o convert operation");
                Console.WriteLine("e exit");

                var input = Console.ReadLine();
                if (input == "e")
                {
                    break;
                }

                if (input == "h")
                {
                    History.show();
                }

                else if(input == "o")
                {
                    var service = new OperationOrchestrator();
                    service.handle();
                }

                else Console.WriteLine("please choose valid operation");
                
            }
            
        }
    }
}
