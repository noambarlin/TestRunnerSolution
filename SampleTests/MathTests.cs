using System;
using SampleTests;

namespace SampleTests
{
    public class MathTests
    {
        private int _value;

        [MySetup]
        public void Setup()
        {
            _value = 10;
        }

        [MyTeardown]
        public void Teardown()
        {
            
        }

        // PASS
        [MyTest]
        public void Add_ShouldIncreaseValue()
        {
            _value += 5;
            if (_value != 15)
                throw new Exception($"Expected 15, got {_value}");
        }

        // FAIL
        [MyTest]
        public void Divide_ByZero_ShouldFail()
        {
            int zero = 0;
            var x = 1 / zero; // throws DivideByZeroException → FAIL (as intended)
        }

        // IGNORED: demonstrates skip with a reason
        [MyTest]
        [MyIgnore("Demonstrating ignored tests")]
        public void Ignored_Test()
        {
            throw new Exception("If you see this, ignore didn't work.");
        }
    }
}
