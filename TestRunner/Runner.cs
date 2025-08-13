using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;

namespace TestRunner
{
    public static class Runner
    {
        public static (List<TestResult> results, TestRunSummary summary) Run(
            IReadOnlyList<Type> classes,
            IReadOnlyDictionary<Type, Methods> methodsByClass)
        {
            var results = new List<TestResult>();
            var swTotal = Stopwatch.StartNew();
            int passed = 0, failed = 0, ignored = 0;

            foreach (var cls in classes)
            {
                var methods = methodsByClass[cls];

                foreach (var test in methods.Tests)
                {
                    if (test.IsIgnored)
                    {
                        results.Add(new TestResult(test, true, $"IGNORED: {test.IgnoreReason}", TimeSpan.Zero));
                        ignored++;
                        continue;
                    }

                    object? instance;
                    try
                    {
                        instance = Activator.CreateInstance(cls)
                                   ?? throw new InvalidOperationException("Could not create instance.");
                    }
                    catch (Exception e)
                    {
                        results.Add(new TestResult(test, false, $"Failed to create instance: {e.Message}", TimeSpan.Zero));
                        failed++;
                        continue;
                    }

                    try
                    {
                        foreach (var setup in methods.SetupMethods)
                        {
                            EnsureParameterlessVoid(setup);
                            setup.Invoke(instance, null);
                        }
                    }
                    catch (TargetInvocationException tie)
                    {
                        results.Add(new TestResult(test, false, $"Setup failed: {tie.InnerException?.Message ?? tie.Message}", TimeSpan.Zero));
                        failed++;
                        continue;
                    }
                    catch (Exception e)
                    {
                        results.Add(new TestResult(test, false, $"Setup failed: {e.Message}", TimeSpan.Zero));
                        failed++;
                        continue;
                    }

                    var sw = Stopwatch.StartNew();
                    bool pass = true;
                    string? err = null;

                    try
                    {
                        var testMethod = cls.GetMethod(test.MethodName, BindingFlags.Instance | BindingFlags.Public);
                        if (testMethod == null)
                            throw new MissingMethodException($"Method {test.MethodName} not found.");

                        
                        EnsureParameterlessVoid(testMethod);
                        testMethod.Invoke(instance, null);

                    }
                    catch (TargetInvocationException tie)
                    {
                        pass = false;
                        err = tie.InnerException?.Message ?? tie.Message;
                    }
                    catch (Exception e)
                    {
                        pass = false;
                        err = e.Message;
                    }
                    sw.Stop();

                    try
                    {
                        foreach (var td in methods.TeardownMethods)
                        {
                            EnsureParameterlessVoid(td);
                            td.Invoke(instance, null);
                        }
                    }
                    catch (TargetInvocationException tie)
                    {
                        var msg = $"Teardown failed: {tie.InnerException?.Message ?? tie.Message}";
                        if (pass) { pass = false; err = msg; } else { err += $" | {msg}"; }
                    }
                    catch (Exception e)
                    {
                        var msg = $"Teardown failed: {e.Message}";
                        if (pass) { pass = false; err = msg; } else { err += $" | {msg}"; }
                    }

                    results.Add(new TestResult(test, pass, err, sw.Elapsed));
                    if (pass) passed++; else failed++;
                }
            }

            swTotal.Stop();
            var summary = new TestRunSummary
            {
                Total = passed + failed + ignored,
                Passed = passed,
                Failed = failed,
                Ignored = ignored,
                Duration = swTotal.Elapsed
            };
            return (results, summary);
        }

        private static void EnsureParameterlessVoid(MethodInfo m)
        {
            if (m.GetParameters().Length != 0 || m.ReturnType != typeof(void))
                throw new InvalidOperationException($"Method {m.DeclaringType?.Name}.{m.Name} must be parameterless and return void.");
        }
    }
}
