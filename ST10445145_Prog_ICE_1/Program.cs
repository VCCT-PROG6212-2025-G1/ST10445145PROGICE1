using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ST10445145_Prog_ICE_1
{
    class Program
    {
        static void Main(string[] args)
        {
            NameList nameList = new NameList();

            // Add names using the indexer
            nameList[0] = "Alice";
            nameList[1] = "Bob";
            nameList[2] = "Charlie";

            Console.WriteLine("Initial names:");
            for (int i = 0; i < nameList.Count; i++)
            {
                Console.WriteLine($"Name at index {i}: {nameList[i]}");
            }

            // Add a name at the next available index
            nameList[nameList.Count] = "David";

            Console.WriteLine("\nAfter adding 'David':");
            for (int i = 0; i < nameList.Count; i++)
            {
                Console.WriteLine($"Name at index {i}: {nameList[i]}");
            }

            // Try to access an out-of-range index
            try
            {
                Console.WriteLine($"\nAttempting to access index 5: {nameList[5]}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
