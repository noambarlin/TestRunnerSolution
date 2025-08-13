using System;

namespace SampleTests
{
    public class ParsingTests
    {
        [MyTest] // PASS
        public void IntParse_Valid_ShouldBe42()
        {
            var x = int.Parse("42");
            if (x != 42)
                throw new Exception($"Expected 42, got {x}");
        }

        [MyTest] // FAIL 
        public void IntParse_Invalid_ShouldFail()
        {
            var _ = int.Parse("hello"); 
        }
    }
}
