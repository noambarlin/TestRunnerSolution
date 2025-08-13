using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace TestRunner
{
    public static class Discovery
    {
        public static (IReadOnlyList<Type> testClasses, IReadOnlyDictionary<Type, Methods> methodsByClass)
            Discover(Assembly asm)
        {
            var testAttributeName = "SampleTests.MyTestAttribute";
            var ignoreAttributeName = "SampleTests.MyIgnoreAttribute";
            var setupAttributeName = "SampleTests.MySetupAttribute";
            var teardownAttributeName = "SampleTests.MyTeardownAttribute";

            bool HasAttribute(MethodInfo m, string attrName) =>
                m.GetCustomAttributes().Any(a => a.GetType().FullName == attrName);

            string? GetIgnoreReason(MethodInfo m)
            {
                var attr = m.GetCustomAttributes().FirstOrDefault(a => a.GetType().FullName == ignoreAttributeName);
                if (attr == null) return null;
                var prop = attr.GetType().GetProperty("Reason");
                return prop?.GetValue(attr)?.ToString();
            }

            var testClasses = new List<Type>();
            var map = new Dictionary<Type, Methods>();

            foreach (var t in asm.GetTypes().Where(t => t.IsClass && !t.IsAbstract))
            {
                var methods = t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

                var tests = methods
                    .Where(m => HasAttribute(m, testAttributeName))
                    .Select(m => new TestCase(
                        ClassName: t.FullName ?? t.Name,
                        MethodName: m.Name,
                        IsIgnored: HasAttribute(m, ignoreAttributeName),
                        IgnoreReason: GetIgnoreReason(m)
                    ))
                    .ToList();

                if (tests.Count == 0) continue;

                var setups = methods.Where(m => HasAttribute(m, setupAttributeName)).ToList();
                var teardowns = methods.Where(m => HasAttribute(m, teardownAttributeName)).ToList();

                testClasses.Add(t);
                map[t] = new Methods
                {
                    Tests = tests,
                    SetupMethods = setups,
                    TeardownMethods = teardowns
                };
            }

            return (testClasses, map);
        }
    }

    public class Methods
    {
        public List<TestCase> Tests { get; set; } = new();
        public List<MethodInfo> SetupMethods { get; set; } = new();
        public List<MethodInfo> TeardownMethods { get; set; } = new();
    }
}
