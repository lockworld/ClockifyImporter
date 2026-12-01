using System;
using System.Collections.Generic;
using System.Text;

namespace ClockifyImport.ConsoleApp
{
    internal static class MenuHelper
    {
        internal static string WriteMenu(Dictionary<string,string> options)
        {
            Dictionary<string, string> mopts = new();
            int i = 1;
            foreach (KeyValuePair<string,string> option in options)
            {
                mopts.Add(i.ToString(), option.Key);
                Console.WriteLine($"{i}. {option.Value}");
                i++;
            }
            Console.WriteLine("Select an option from above or press [Enter] to continue.");
            string wmans = Console.ReadLine()!;
            if (string.IsNullOrWhiteSpace(wmans))
            {
                return "";
            }
            else if (mopts.Keys.Contains(wmans))
            {
                return mopts[wmans];
            }
            else
            {
                Console.WriteLine("Invalid entry. Press [Enter] to continue.");
                Console.ReadLine();
                return "";
            }
            
        }

        internal static bool GetYesNo(string message, bool multiline=false)
        {
            Console.Write(message + " (Y/N)");
            if (multiline)
            {
                Console.WriteLine();
            }
            else
            {
                Console.Write(" ");
            }
            string gynresp = Console.ReadLine()!;
            return gynresp.Equals("Y", StringComparison.OrdinalIgnoreCase);
        }

        internal static void Continue(string message="", bool multiline=false)
        {
            Console.Write(message);
            if (multiline)
            {
                Console.WriteLine();
            }
            else if (!string.IsNullOrWhiteSpace(message))
            {
                Console.Write(" ");
            }
            Console.WriteLine("Press [Enter] to continue...");
            Console.ReadLine();
        }
    }
}
