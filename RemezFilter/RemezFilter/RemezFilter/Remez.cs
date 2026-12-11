using System.Collections.ObjectModel;
using WavlabFilterWinUI3Lib;
using WavlabMath;
using WavlabMath.Algebra;
using static WavlabMath.Optimization.Remez;
using Opt = WavlabMath.Optimization;

namespace FilterDesign
{
    public class Remez : IFilter
    {
        public ObservableCollection<double> NumCoefs { get; } = new();

        public ObservableCollection<double> DenCoefs { get; } = new();

        public int Delay { get; private set; } = 0;

        public int Length { get; private set; } = 0;

        private static double Error(double[] numCoefs, double fp, double fs, double f)
        {
            var freqRes = Characteristics.Type1FrequencyResponse(numCoefs, f);
            return Desired(fp, fs, f) - freqRes;
        }

        private static double Desired(double fp, double fs, double f)
        {
            if ((0 <= f) && (f <= fp))
            {
                return 1.0;
            }

            if ((fs <= f) && (f <= 0.5))
            {
                return 0.0;
            }

            return 0.0;
        }

        public static RemezResponse Design(double fp, double fs, int delay, int length, double brentRelativeTolerance, double brentAbsoluteTolerance, double remezTolerance, int brentMaxIteration, int remezMaxIteration)
        {
            // 初期値の極値を見つけるために最小二乗フィルタを使う
            var lsm = LSM.Design(fp, fs, delay, length);
            var N = lsm.NumCoefs.Count;
            for (int i = lsm.NumCoefs.Count - 1; i >= (N + 1) / 2; i--)
            {
                lsm.NumCoefs.RemoveAt(i);
            }

            // 最小二乗フィルタの極値を見つけるための探索点の生成
            var passDomain = new List<double>();
            for (int i = 0; i < 101; i++)
            {
                passDomain.Add(fp * i / 100.0);
            }
            var stopDomain = new List<double>();
            for (int i = 0; i < 101; i++)
            {
                stopDomain.Add(fs + (0.5 - fs) * i / 100.0);
            }
            var domains = new List<List<double>>() { passDomain, stopDomain };

            var fixedPoints = new List<double>() { 0.0, fp, fs, 0.5 };

            // 極値を見つける
            var extrema = Opt.Remez.FindExtrema((f) => Error(lsm.NumCoefs.ToArray(), fp, fs, f), domains, brentRelativeTolerance, brentAbsoluteTolerance, brentMaxIteration);
            // 固定点を加える
            for (int i = 0; i < fixedPoints.Count; i++)
            {
                extrema.Add(new Data2D<double>(fixedPoints[i], Error(lsm.NumCoefs.ToArray(), fp, fs, fixedPoints[i])));
            }
            // ソート
            extrema = extrema.OrderBy(x => x.X).ToList();

            passDomain.Clear();
            stopDomain.Clear();
            for (int i = 0; i < extrema.Count; i++)
            {
                if ((0 <= extrema[i].X) && (extrema[i].X <= fp))
                {
                    passDomain.Add(extrema[i].X);
                }
                if ((fs <= extrema[i].X) && (extrema[i].X <= 0.5))
                {
                    stopDomain.Add(extrema[i].X);
                }
            }
            var initDomains = new List<List<double>>() { passDomain, stopDomain };

            var transfer = new TransferFunction();
            var response = Opt.Remez.Algorithm((f) => Desired(fp, fs, f), transfer, initDomains, 1001, fixedPoints, brentRelativeTolerance, brentAbsoluteTolerance, remezTolerance, brentMaxIteration, remezMaxIteration);

            return response;
        }
    }

    public class TransferFunction : IPolynomialBasis<double>
    {
        public List<double> Coefs { get; } = new();

        public double Basis(int n, double x)
        {
            return Math.Cos(n * 2 * Math.PI * x);
        }

        public double BasisDerivative(int n, double x)
        {
            throw new NotImplementedException();
        }

        public double Derivative(double x)
        {
            throw new NotImplementedException();
        }

        public double Value(double x)
        {
            double sum = 0;
            for (int i = 0; i < Coefs.Count; i++)
            {
                sum += Coefs[i] * Basis(i, x);
            }
            return sum;
        }
    }
}
