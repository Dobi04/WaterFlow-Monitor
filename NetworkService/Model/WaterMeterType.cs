using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkService.Model
{
    public class WaterMeterType
    {

        public string Name { get; set; }
        public string ImagePath { get; set; }

        public WaterMeterType(string name, string imagePath)
        {
            Name = name;
            ImagePath = imagePath;
        }

        public static WaterMeterType Volumetric = new WaterMeterType("Volumetric", "pack://application:,,,/Resources/Images/Volumetric.png");
        public static WaterMeterType Turbine = new WaterMeterType("Turbine", "pack://application:,,,/Resources/Images/Turbine.png");
        public static WaterMeterType Electrical = new WaterMeterType("Electrical", "pack://application:,,,/Resources/Images/Electrical.png");

        public static WaterMeterType[] All =>
            new[] { Volumetric, Turbine, Electrical };
        public override string ToString() => Name;
    }
}
