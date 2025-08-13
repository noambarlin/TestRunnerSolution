using System;

namespace SampleTests
{
    public class StringTests
    {
        private string _text = string.Empty;

        [MySetup]
        public void Setup()
        {
            _text = "hello world";
        }

        [MyTeardown]
        public void Teardown()
        {
            _text = string.Empty;
        }

        [MyTest] // PASS
        public void ToUpper_ShouldBeHELLOWORLD()
        {
            var actual = _text.ToUpperInvariant();
            if (actual != "HELLO WORLD")
                throw new Exception($"Expected 'HELLO WORLD', got '{actual}'");
        }

        [MyTest] // FAIL 
        public void Contains_Goodbye_ShouldFail()
        {
            if (!_text.Contains("goodbye"))
                throw new Exception("Expected to find 'goodbye' in text.");
        }

        [MyTest]
        [MyIgnore("Demonstrating ignored string test")]
        public void Ignored_Demo()
        {
            // won't run
        }
    }
}
