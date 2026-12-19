using FilterDesign;

namespace ZeroOrderHoldFilterTest
{
    public class ZeroOrderHoldTest
    {
        [Fact]
        public void Properties()
        {
            var zeroHold = new ZeroOrderHold();

            // NumCoefs
            Assert.Empty(zeroHold.NumCoefs);
            zeroHold.NumCoefs.Add(1.0);
            Assert.Single(zeroHold.NumCoefs);

            // DenCoefs
            Assert.Empty(zeroHold.DenCoefs);
            zeroHold.DenCoefs.Add(1.0);
            Assert.Single(zeroHold.DenCoefs);

            // Delay
            Assert.Equal(0, zeroHold.Delay);

            // Length
            Assert.Equal(0, zeroHold.Length);
        }

        [Fact]
        public void Design()
        {
            var zeroHold = ZeroOrderHold.Design(2);

            Assert.Equal(2, zeroHold.NumCoefs.Count);
            Assert.Empty(zeroHold.DenCoefs);
            Assert.Equal(0.5, zeroHold.NumCoefs[0]);
            Assert.Equal(0.5, zeroHold.NumCoefs[1]);
            Assert.Equal(0.5, zeroHold.Delay);
            Assert.Equal(2, zeroHold.Length);
        }

        [Fact]
        public void Design_Exception()
        {
            _ = Assert.Throws<ArgumentOutOfRangeException>(() => ZeroOrderHold.Design(1));
        }
    }
}