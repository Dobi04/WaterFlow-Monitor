using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkService.Model
{
    public class WaterMeter : ViewModelBase
    {
        private int _id;
        private string _name;
        private string _type;
        private double _flow;
        private string _status;

        public int Id
        {
            get => _id; set { _id = value; RaisePropertyChanged(); }
        }
        public string Name
        {
            get => _name; set { _name = value; RaisePropertyChanged(); }
        }

        public string Type 
        { 
            get => _type; set { _type = value; RaisePropertyChanged(); } 
        }

        public double Flow 
        { 
            get => _flow; set { _flow = value; RaisePropertyChanged(); } 
        }
        public string Status 
        { 
            get => _status; set { _status = value; RaisePropertyChanged(); }
        }
    }
}
