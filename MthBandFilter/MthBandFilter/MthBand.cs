using System.Collections.ObjectModel;
using WavlabFilterWinUI3Lib;

namespace FilterDesign
{
    public class MthBand : IFilter
    {
        public ObservableCollection<double> NumCoefs { get; } = [];

        public ObservableCollection<double> DenCoefs { get; } = [];

        public double Delay { get; private set; } = 0;

        public int Length => NumCoefs.Count;

        public static MthBand Design(int regularity, int numberOfSubband, int delay, bool linearPhase)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual<int>(numberOfSubband, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan<int>(regularity, 0);
            if (!linearPhase)
            {
                ArgumentOutOfRangeException.ThrowIfLessThan(delay, 0);
                ArgumentOutOfRangeException.ThrowIfGreaterThan(delay, numberOfSubband * regularity - 1);
            }

            bool rOddMEvenLinerPhaseFlag = false;

            // フラグから群遅延を設定する
            if (linearPhase == true)
            {
                if (regularity % 2 == 1)
                {
                    // R奇数，M奇数
                    if (numberOfSubband % 2 == 1)
                    {
                        delay = (regularity * numberOfSubband - 1) / 2;
                        //N = M * R;
                    }
                    // R奇数，M偶数
                    else
                    {
                        delay = regularity * numberOfSubband / 2;
                        rOddMEvenLinerPhaseFlag = true;
                    }
                }
                else
                {
                    delay = regularity * numberOfSubband / 2 - 1;
                }
            }

            var coefs = FirstBlock(regularity, numberOfSubband, delay, linearPhase);
            int start_l = 0;
            for (int n = 1; n < regularity; n++)
            {
                if (rOddMEvenLinerPhaseFlag == true)
                {
                    double h = -(double)(regularity - 2 * (n - 1)) * (n - 1 - regularity) / (n * (2 * n - regularity)) * coefs[numberOfSubband * (n - 1)];
                    coefs.Add(h);
                    start_l = 1;
                }

                for (int l = start_l; l < numberOfSubband; l++)
                {
                    if (delay == numberOfSubband * n + l)
                    {
                        coefs.Add(1.0 / numberOfSubband);
                        continue;
                    }

                    double h = -(double)(numberOfSubband * (n - 1) + l - delay) / (numberOfSubband * n + l - delay) * (regularity - n) / n * coefs[numberOfSubband * (n - 1) + l];
                    coefs.Add(h);
                }
            }

            if ((regularity % 2 == 1) && (numberOfSubband % 2 == 0) && (linearPhase == true))
            {
                coefs.Add(coefs[0]);
            }

            if (coefs[^1] == 0.0)
            {
                coefs.RemoveAt(coefs.Count - 1);
            }

            var mthBand = new MthBand
            {
                Delay = delay,
            };
            foreach (var coef in coefs)
            {
                mthBand.NumCoefs.Add(coef);
            }
            return mthBand;
        }

        public static List<double> FirstBlock(int regularity, int numberOfSubband, int delay, bool linearPhase)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan<int>(numberOfSubband, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan<int>(regularity, 1);
            if (!linearPhase)
            {
                ArgumentOutOfRangeException.ThrowIfLessThan(delay, 0);
                ArgumentOutOfRangeException.ThrowIfGreaterThan(delay, numberOfSubband * regularity - 1);
            }

            var ret = new List<double>();

            for (int l = 0; l < numberOfSubband; l++)
            {
                double h = 1.0 / numberOfSubband;
                for (int i = 1; i < regularity; i++)
                {
                    h *= (double)(i * numberOfSubband + l - delay) / (numberOfSubband * i);
                }
                ret.Add(h);
            }

            if ((regularity % 2 == 1) && (numberOfSubband % 2 == 0) && (linearPhase == true))
            {   // R奇数M偶数K完全直線位相のとき
                double h0 = 1.0 / numberOfSubband;
                for (int i = 1; i <= regularity; i++)
                {
                    h0 *= (double)(i - regularity / 2.0) / i;
                }
                ret[0] = h0;
            }

            return ret;
        }
    }
}
