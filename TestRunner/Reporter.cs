using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TestRunner
{
    public static class Reporter
    {
        public static void PrintToConsole(List<TestResult> results, TestRunSummary summary)
        {
            foreach (var r in results)
            {
                var status = r.TestCase.IsIgnored ? "IGNORED" : r.Passed ? "PASS" : "FAIL";
                Console.WriteLine($"[{status}] {r.TestCase.ClassName}.{r.TestCase.MethodName} ({r.Duration.TotalMilliseconds:0} ms)");
                if (!r.Passed && !r.TestCase.IsIgnored && !string.IsNullOrWhiteSpace(r.ErrorMessage))
                    Console.WriteLine($"   Error: {r.ErrorMessage}");
                if (r.TestCase.IsIgnored && !string.IsNullOrWhiteSpace(r.ErrorMessage))
                    Console.WriteLine($"   {r.ErrorMessage}");
            }

            Console.WriteLine();
            Console.WriteLine($"Total: {summary.Total}, Passed: {summary.Passed}, Failed: {summary.Failed}, Ignored: {summary.Ignored}, Duration: {summary.Duration.TotalMilliseconds:0} ms");
        }

        public static void WriteJson(string path, List<TestResult> results, TestRunSummary summary)
        {
            var payload = new
            {
                results,
                summary
            };
            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }
    }
}
