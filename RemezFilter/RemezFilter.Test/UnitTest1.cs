using FilterDesign;

namespace RemezFilter.Test
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            var remez = Remez.Design(0.2, 0.3, 10, 21, 1e-6, 1e-8, 1e-5, 100, 100);
        }
    }
}