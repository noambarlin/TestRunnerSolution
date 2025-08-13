using System;
using System.IO;
using System.Reflection;

namespace TestRunner
{
    internal class Program
    {
        static int Main(string[] args)
        {
            if (args.Length < 1)
            {
                Console.WriteLine("Usage: testrunner <path-to-test-assembly> [results.json]");
                return 2;
            }

            var asmPath = args[0];
            if (!File.Exists(asmPath))
            {
                Console.WriteLine($"Assembly not found: {asmPath}");
                return 3;
            }

            Assembly asm;
            try
            {
                asm = Assembly.LoadFrom(asmPath);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Failed to load assembly: {e.Message}");
                return 4;
            }

            var (classes, map) = Discovery.Discover(asm);
            var (results, summary) = Runner.Run(classes, map);

            Reporter.PrintToConsole(results, summary);

            if (args.Length >= 2)
            {
                var outPath = args[1];
                try
                {
                    Reporter.WriteJson(outPath, results, summary);
                    Console.WriteLine($"Results written to {outPath}");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Failed to write JSON: {e.Message}");
                }
            }

            return summary.Failed == 0 ? 0 : 1;
        }
    }
}
