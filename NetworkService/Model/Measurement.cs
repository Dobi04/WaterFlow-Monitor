using System;

namespace NetworkService.Model
{
    public class Measurement
    {
        public DateTime Time { get; set; }
        public double Value { get; set; }

        public Measurement(double value)
        {
            Time = DateTime.Now;
            Value = value;
        }
    }
}