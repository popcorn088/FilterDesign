using FilterDesign;

namespace MthBandFilterTest
{
    public class MthBandTest
    {
        [Fact]
        public void Properties()
        {
            var mthBand = new MthBand();

            Assert.Empty(mthBand.NumCoefs);
            Assert.Empty(mthBand.DenCoefs);
            Assert.Equal(0, mthBand.Delay);
            Assert.Equal(0, mthBand.Length);
        }

        [Fact]
        public void FirstBlock_NonLinearPhase()
        {
            int m = 3;
            int r = 4;
            int delay = 1;
            var firstBlockCoefs = MthBand.FirstBlock(r, m, delay, false);

            Assert.Equal(1.0 / m, firstBlockCoefs[delay]);
        }

        [Fact]
        public void FirstBlock_LinearPhaseWithROddMEven()
        {
            int m = 4;
            int r = 5;
            int delay = 1;
            var firstBlockCoefs = MthBand.FirstBlock(r, m, delay, true);

            Assert.Equal(m, firstBlockCoefs.Count);

        }

        [Fact]
        public async Task FirstBlock_ArgumentOutOfRangeException_WithR()
        {
            _ = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            {
                _ = MthBand.FirstBlock(0, 10, 10, false);
                return Task.CompletedTask;
            });

            _ = MthBand.FirstBlock(1, 10, 10, false);
        }

        [Fact]
        public async Task FirstBlock_ArgumentOutOfRangeException_WithM()
        {
            _ = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            {
                _ = MthBand.FirstBlock(1, 0, 1, false);
                return Task.CompletedTask;
            });

            _ = MthBand.FirstBlock(1, 1, 1, false);
        }

        [Fact]
        public async Task FirstBlock_ArgumentOutOfRangeException_WithDelay()
        {
            _ = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            {
                _ = MthBand.FirstBlock(1, 1, -1, false);
                return Task.CompletedTask;
            });

            _ = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            {
                _ = MthBand.FirstBlock(1, 1, 2, false);
                return Task.CompletedTask;
            });
        }

        [Fact]
        public void Design_NonLinearPhase()
        {
            int m = 5;
            int r = 5;
            int delay = 10;
            var mthBand = MthBand.Design(r, m, delay, false);

            Assert.Equal(0, mthBand.NumCoefs[0]);
            Assert.Equal(-11.0 / 3125, mthBand.NumCoefs[1], 1E-10);
            Assert.Equal(-21.0 / 3125, mthBand.NumCoefs[2], 1E-10);
            Assert.Equal(-26.0 / 3125, mthBand.NumCoefs[3], 1E-10);
            Assert.Equal(-21.0 / 3125, mthBand.NumCoefs[4], 1E-10);

            Assert.Equal(0, mthBand.NumCoefs[5]);
            Assert.Equal(99.0 / 3125, mthBand.NumCoefs[6], 1E-10);
            Assert.Equal(224.0 / 3125, mthBand.NumCoefs[7], 1E-10);
            Assert.Equal(364.0 / 3125, mthBand.NumCoefs[8], 1E-10);
            Assert.Equal(504.0 / 3125, mthBand.NumCoefs[9], 1E-10);

            Assert.Equal(1.0 / 5, mthBand.NumCoefs[10], 1E-10);
            Assert.Equal(594.0 / 3125, mthBand.NumCoefs[11], 1E-10);
            Assert.Equal(504.0 / 3125, mthBand.NumCoefs[12], 1E-10);
            Assert.Equal(364.0 / 3125, mthBand.NumCoefs[13], 1E-10);
            Assert.Equal(189.0 / 3125, mthBand.NumCoefs[14], 1E-10);

            Assert.Equal(0, mthBand.NumCoefs[15]);
            Assert.Equal(-66.0 / 3125, mthBand.NumCoefs[16], 1E-10);
            Assert.Equal(-96.0 / 3125, mthBand.NumCoefs[17], 1E-10);
            Assert.Equal(-91.0 / 3125, mthBand.NumCoefs[18], 1E-10);
            Assert.Equal(-56.0 / 3125, mthBand.NumCoefs[19], 1E-10);

            Assert.Equal(0, mthBand.NumCoefs[20]);
            Assert.Equal(9.0 / 3125, mthBand.NumCoefs[21], 1E-10);
            Assert.Equal(14.0 / 3125, mthBand.NumCoefs[22], 1E-10);
            Assert.Equal(14.0 / 3125, mthBand.NumCoefs[23], 1E-10);
            Assert.Equal(9.0 / 3125, mthBand.NumCoefs[24], 1E-10);
        }

        [Fact]
        public void Design_LinearPhaseWithROddMOddCase()
        {
            int m = 3;
            int r = 5;
            int delay = 0;
            _ = MthBand.Design(m, r, delay, true);
        }

        [Fact]
        public void Design_LinearPhaseWithROddMEvenCase()
        {
            int m = 4;
            int r = 5;
            int delay = 0;
            _ = MthBand.Design(m, r, delay, true);
        }

        [Fact]
        public void Design_LinearPhaseWithREvenCase()
        {
            int m = 3;
            int r = 6;
            int delay = 0;
            _ = MthBand.Design(m, r, delay, true);
        }

        [Fact]
        public async Task Design_ArgumentOutOfRangeException_WithR()
        {
            _ = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            {
                _ = MthBand.Design(0, 10, 10, false);
                return Task.CompletedTask;
            });

            _ = MthBand.FirstBlock(1, 10, 10, false);
        }

        [Fact]
        public async Task Design_ArgumentOutOfRangeException_WithM()
        {
            _ = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            {
                _ = MthBand.FirstBlock(1, 0, 1, false);
                return Task.CompletedTask;
            });

            _ = MthBand.FirstBlock(1, 1, 1, false);
        }

        [Fact]
        public async Task Design_ArgumentOutOfRangeException_WithDelay()
        {
            _ = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            {
                _ = MthBand.FirstBlock(1, 1, -1, false);
                return Task.CompletedTask;
            });

            _ = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            {
                _ = MthBand.FirstBlock(1, 1, 2, false);
                return Task.CompletedTask;
            });
        }
    }
}
