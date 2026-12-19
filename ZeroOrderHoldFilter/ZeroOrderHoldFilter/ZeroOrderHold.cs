using System.Collections.ObjectModel;
using WavlabFilterWinUI3Lib;

namespace FilterDesign
{
    public class ZeroOrderHold : IFilter
    {
        public ObservableCollection<double> NumCoefs { get; } = [];

        public ObservableCollection<double> DenCoefs { get; } = [];

        public double Delay { get; private set; }

        public int Length { get; private set; }
        public static ZeroOrderHold Design(int division)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(division, 2);

            var zeroHold = new ZeroOrderHold();
            for (int i = 0; i < division; i++)
            {
                zeroHold.NumCoefs.Add((double)1.0 / division);
            }

            zeroHold.Delay = (division - 1.0) / 2.0;
            zeroHold.Length = division;

            return zeroHold;
        }
    }
}
