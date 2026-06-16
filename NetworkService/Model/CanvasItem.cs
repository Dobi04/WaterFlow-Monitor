using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkService.Model
{
    public class CanvasItem : ViewModelBase
    {
        public WaterMeter WaterMeter { get; set; }

        private double _x;
        public double X
        {
            get => _x;
            set { _x = value; RaisePropertyChanged(); }
        }

        private double _y;
        public double Y
        {
            get => _y;
            set { _y = value; RaisePropertyChanged(); }
        }

        public double CenterX => X + 75;
        public double CenterY => Y + 50;
    }
}
