using System.Collections.ObjectModel;
using WavlabFilterWinUI3Lib;

namespace MthBandFilter
{
    public class MthBand : IFilter
    {
        public ObservableCollection<double> NumCoefs { get; } = new();

        public ObservableCollection<double> DenCoefs { get; } = new();

        public int Delay { get; private set; } = 0;

        public int Length => NumCoefs.Count;

        public static MthBand Design(int m, int regularity, int delay, bool linearPhase)
        {
            bool RoddMevenLinerPhaseFlag = false;

            // フラグから群遅延を設定する
            if (linearPhase == true)
            {
                if (regularity % 2 == 1)
                {
                    // R奇数，M奇数
                    if (m % 2 == 1)
                    {
                        delay = (regularity * m - 1) / 2;
                        //N = M * R;
                    }
                    // R奇数，M偶数
                    else
                    {
                        delay = regularity * m / 2;
                        RoddMevenLinerPhaseFlag = true;
                    }
                }
                else
                {
                    delay = regularity * m / 2 - 1;
                }
            }

            var coefs = FirstBlock(regularity, m, delay, linearPhase);
            int start_l = 0;
            for (int n = 1; n < regularity; n++)
            {
                if (RoddMevenLinerPhaseFlag == true)
                {
                    double h = -(double)(regularity - 2 * (n - 1)) * (n - 1 - regularity) / (n * (2 * n - regularity)) * coefs[m * (n - 1)];
                    coefs.Add(h);
                    start_l = 1;
                }

                for (int l = start_l; l < m; l++)
                {
                    if (delay == m * n + l)
                    {
                        coefs.Add(1.0 / m);
                        continue;
                    }

                    double h = -(double)(m * (n - 1) + l - delay) / (m * n + l - delay) * (regularity - n) / n * coefs[m * (n - 1) + l];
                    coefs.Add(h);
                }
            }

            if ((regularity % 2 == 1) && (m % 2 == 0) && (linearPhase == true))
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

        private static List<double> FirstBlock(int R, int M, int K, bool LinearPhase)
        {
            var ret = new List<double>();

            for (int l = 0; l < M; l++)
            {
                double h = 1.0 / M;
                for (int i = 1; i < R; i++)
                {
                    h *= (double)(i * M + l - K) / (M * i);
                }
                ret.Add(h);
            }

            if ((R % 2 == 1) && (M % 2 == 0) && (LinearPhase == true))
            {   // R奇数M偶数K完全直線位相のとき
                double h0 = 1.0 / M;
                for (int i = 1; i <= R; i++)
                {
                    h0 *= (double)(i - R / 2.0) / i;
                }
                ret[0] = h0;
            }

            return ret;
        }
    }
}
