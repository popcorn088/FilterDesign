using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WavlabMath.LinearAlgebra;

namespace FilterDesign
{
    public interface IFilter
    {
        ObservableCollection<double> NumCoefs { get; }
        ObservableCollection<double> DenCoefs { get; }
        int Delay { get; }
        int Length { get; }
    }
}
