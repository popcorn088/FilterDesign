using System.Collections.ObjectModel;
using WavlabFilterWinUI3Lib;
using WavlabMath.LinearAlgebra;

namespace FilterDesign
{
    public class LSM : IFilter
    {
        public ObservableCollection<double> NumCoefs { get; } = [];
        public ObservableCollection<double> DenCoefs { get; } = [];
        public double Delay { get; private set; } = 0;
        public int Length { get; private set; } = 0;

        public static LSM Design(double fp, double fs, int delay, int length)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(fp, 0.0);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(fp, fs);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(fp, 0.5);
            ArgumentOutOfRangeException.ThrowIfLessThan(delay, 0);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(delay, length);

            double omegaP = 2 * Math.PI * fp;
            double omegaS = 2 * Math.PI * fs;
            var S = new Matrix(length, length);
            var C = new Matrix(length, 1);

            for (int n = 0; n < S.RowSize; n++)
            {
                for (int k = 0; k < S.ColumnSize; k++)
                {
                    if (k - n != 0)
                    {
                        S[n, k] = (Math.Sin((k - n) * omegaP) - Math.Sin((k - n) * omegaS)) / (k - n);
                    }
                    else
                    {
                        S[n, k] = omegaP - omegaS + Math.PI;
                    }
                }

                if (delay - n != 0)
                {
                    C[n, 0] = Math.Sin((delay - n) * omegaP) / (delay - n);
                }
                else
                {
                    C[n, 0] = omegaP;
                }
            }

            Matrix a = S.Inverse() * C;

            LSM lsm = new()
            {
                Delay = delay,
                Length = length,
            };

            for (int n = 0; n < a.RowSize; n++)
            {
                lsm.NumCoefs.Add(a[n, 0]);
            }

            return lsm;
        }
    }
}
