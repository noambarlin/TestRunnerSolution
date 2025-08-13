using System;

namespace TestRunner
{
    public record TestCase(string ClassName, string MethodName, bool IsIgnored, string? IgnoreReason);
    public record TestResult(TestCase TestCase, bool Passed, string? ErrorMessage, TimeSpan Duration);
    public class TestRunSummary
    {
        public int Total { get; set; }
        public int Passed { get; set; }
        public int Failed { get; set; }
        public int Ignored { get; set; }
        public TimeSpan Duration { get; set; }
    }
}
