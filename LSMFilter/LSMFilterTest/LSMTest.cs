using FilterDesign;

namespace LSMFilterTest
{
    public class LSMTest
    {
        [Fact]
        public void Properties()
        {
            var lsm = new LSM();
            Assert.Empty(lsm.NumCoefs);
            Assert.Empty(lsm.DenCoefs);
            Assert.Equal(0.0, lsm.Delay);
            Assert.Equal(0.0, lsm.Length);
        }

        [Fact]
        public void Design()
        {
            _ = LSM.Design(0.1, 0.2, 2, 5);
        }

        [Fact]
        public async Task Design_ExceptionWithFpFs()
        {
            _ = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            {
                _ = LSM.Design(0.0, 0.2, 2, 5);
                return Task.CompletedTask;
            });

            _ = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            {
                _ = LSM.Design(0.1, 0.1, 2, 5);
                return Task.CompletedTask;
            });

            _ = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            {
                _ = LSM.Design(0.5, 0.6, 2, 5);
                return Task.CompletedTask;
            });
        }

        [Fact]
        public async Task Design_ExceptionWithDelay()
        {
            _ = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            {
                _ = LSM.Design(0.1, 0.2, -1, 5);
                return Task.CompletedTask;
            });
        }

        [Fact]
        public async Task Design_ExceptionWithLength()
        {
            _ = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            {
                _ = LSM.Design(0.1, 0.2, 2, 2);
                return Task.CompletedTask;
            });
        }
    }
}
