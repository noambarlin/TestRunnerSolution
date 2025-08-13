using System;

namespace SampleTests
{
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class MyTestAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class MySetupAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class MyTeardownAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class MyIgnoreAttribute : Attribute
    {
        public string Reason { get; }
        public MyIgnoreAttribute(string reason) => Reason = reason;
    }
}
