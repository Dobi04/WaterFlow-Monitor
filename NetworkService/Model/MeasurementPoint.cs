using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkService.Model
{
    public class MeasurementPoint
    {
        public string Timestamp { get; set; }
        public double Value { get; set; }
        public bool IsCritical { get; set; }

        public double CircleDiameter
        {
            get
            {
                double normalized = (Value - 650) / 100.0;
                double size = 20 + (normalized * 100);
                if (size < 20) return 20;
                if (size > 120) return 120;
                return size;
            }
        }

        public double CircleRadius => CircleDiameter / 2;
    }
}