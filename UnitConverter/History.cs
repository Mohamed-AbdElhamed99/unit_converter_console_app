using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConverter
{
    public static class History
    {
        public static List<string> sessionLog = new List<string>();

        public static void Log(string record)
        {
            sessionLog.Add(record);
        }

        public static void show()
        {
            foreach (var item in sessionLog)
            {
                Console.WriteLine(item);
            }
        }
    }
}
