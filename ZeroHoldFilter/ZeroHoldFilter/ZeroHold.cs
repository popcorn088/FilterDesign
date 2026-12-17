using System.Collections.ObjectModel;
using WavlabFilterWinUI3Lib;

namespace FilterDesign
{
    public class ZeroHold : IFilter
    {
        public ObservableCollection<double> NumCoefs { get; } = new();

        public ObservableCollection<double> DenCoefs { get; } = new();

        public int Delay { get; }

        public int Length { get; }
        public static ZeroHold Design(int division)
        {
            var zeroHold = new ZeroHold();
            for (int i = 0; i < division; i++)
            {
                zeroHold.NumCoefs.Add((double)1.0 / division);
            }

            return zeroHold;
        }
    }
}
