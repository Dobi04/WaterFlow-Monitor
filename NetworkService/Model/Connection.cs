using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkService.Model
{
    public class Connection : ViewModelBase
    {
        private CanvasItem _from;
        private CanvasItem _to;

        public CanvasItem From
        {
            get => _from;
            set { _from = value; RaisePropertyChanged(); RaisePropertyChanged(nameof(X1)); RaisePropertyChanged(nameof(Y1)); }
        }

        public CanvasItem To
        {
            get => _to;
            set { _to = value; RaisePropertyChanged(); RaisePropertyChanged(nameof(X2)); RaisePropertyChanged(nameof(Y2)); }
        }

        public double X1 => From?.CenterX ?? 0;
        public double Y1 => From?.CenterY ?? 0;
        public double X2 => To?.CenterX ?? 0;
        public double Y2 => To?.CenterY ?? 0;
    } 
}
