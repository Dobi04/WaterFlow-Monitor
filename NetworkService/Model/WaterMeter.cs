using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NetworkService.Model
{
    public class WaterMeter : ViewModelBase
    {
        private int _id;
        private string _name;
        private WaterMeterType _type;
        private double _flow;
        private string _status;

        public List<Measurement> Measurements { get; set; } = new List<Measurement>();

        public int Id
        {
            get => _id; set { _id = value; RaisePropertyChanged(); }
        }
        public string Name
        {
            get => _name; set { _name = value; RaisePropertyChanged(); }
        }

        public WaterMeterType Type
        {
            get => _type; set { _type = value; RaisePropertyChanged(); }
        }

        public double Flow
        {
            get => _flow;
            set
            {
                _flow = value;
                RaisePropertyChanged();

                Measurements.Add(new Measurement(value));

                if (_flow < 670 || _flow > 735)
                {
                    Status = "Critical";
                }
                else
                {
                    Status = "Ok";
                }
            }
        }

        public string Status
        {
            get => _status; set { _status = value; RaisePropertyChanged(); }
        }
    }
}