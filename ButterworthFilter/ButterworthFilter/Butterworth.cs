using System.Collections.ObjectModel;
using WavlabFilterWinUI3Lib;
using WavlabMath.LinearAlgebra;

namespace FilterDesign
{
    public class Butterworth : IFilter
    {
        public ObservableCollection<double> NumCoefs { get; } = new();

        public ObservableCollection<double> DenCoefs { get; } = new();

        public int Delay { get; private set; }

        public int Length { get; }

        public static Butterworth Design(double fl, double fr)
        {
            double omega_l = 2 * Math.PI * fl;
            double omega_r = 2 * Math.PI * fr;
            double alpha = omega_l * omega_r;
            double beta = omega_r - omega_l;
            double gamma = 2;
            double a3 = Math.Pow(beta, 3); // アナログフィルタの分子の係数
            double[] b = new double[]
            {
                // アナログフィルタの分母の係数の算出
                Math.Pow(alpha, 3),
                2 * Math.Pow(alpha, 2) * beta,
                alpha * (3 * alpha + 2 * Math.Pow(beta, 2)),
                beta * (4 * alpha + Math.Pow(beta, 2)),
                3 * alpha + 2 * Math.Pow(beta, 2),
                2 * beta,
                1,
            };

            // ディジタルフィルタの分子の係数の算出
            double[] c = new double[]
            {
                a3 * Math.Pow(gamma, 3),
                0,
                -3 * a3 * Math.Pow(gamma, 3),
                0,
                3 * a3 * Math.Pow(gamma, 3),
                0,
                -a3 * Math.Pow(gamma, 3),
            };
            var A = new Matrix(7, 7);
            for (int col = 0; col < A.ColumnSize; col++)
            {
                A[0, col] = 1;
            }
            A[1, 0] = 6; A[1, 1] = 4; A[1, 2] = 2; A[1, 3] = 0; A[1, 4] = -2; A[1, 5] = -4; A[1, 6] = -6;
            A[2, 0] = 15; A[2, 1] = 5; A[2, 2] = -1; A[2, 3] = -3; A[2, 4] = -1; A[2, 5] = 5; A[2, 6] = 15;
            A[3, 0] = 20; A[3, 1] = 0; A[3, 2] = -4; A[3, 3] = 0; A[3, 4] = 4; A[3, 5] = 0; A[3, 6] = -20;
            A[4, 0] = 15; A[4, 1] = -5; A[4, 2] = -1; A[4, 3] = 3; A[4, 4] = -1; A[4, 5] = -5; A[4, 6] = 15;
            A[5, 0] = 6; A[5, 1] = -4; A[5, 2] = 2; A[5, 3] = 0; A[5, 4] = -2; A[5, 5] = 4; A[5, 6] = -6;
            A[6, 0] = 1; A[6, 1] = -1; A[6, 2] = 1; A[6, 3] = -1; A[6, 4] = 1; A[6, 5] = -1; A[6, 6] = 1;

            var B = new Matrix(7, 1);
            B[0, 0] = b[0] * Math.Pow(gamma, 6);
            B[1, 0] = b[1] * Math.Pow(gamma, 5);
            B[2, 0] = b[2] * Math.Pow(gamma, 4);
            B[3, 0] = b[3] * Math.Pow(gamma, 3);
            B[4, 0] = b[4] * Math.Pow(gamma, 2);
            B[5, 0] = b[5] * Math.Pow(gamma, 1);
            B[6, 0] = b[6] * Math.Pow(gamma, 0);

            var C = A * B;

            var numCoefs = new double[c.Length];
            for (int i = 0; i < numCoefs.Length; i++)
            {
                numCoefs[i] = c[i] / C[0, 0];
            }

            double c0 = C[0, 0];
            var denCoefs = new double[C.RowSize - 1];
            for (int i = 0; i < denCoefs.Length; i++)
            {
                denCoefs[i] = C[i + 1, 0] / c0;
            }

            var butterworth = new Butterworth();
            foreach (var coef in numCoefs)
            {
                butterworth.NumCoefs.Add(coef);
            }
            //butterworth.DenCoefs.Add(1.0);
            foreach (var coef in denCoefs)
            {
                butterworth.DenCoefs.Add(coef);
            }

            return butterworth;
        }
    }
}
