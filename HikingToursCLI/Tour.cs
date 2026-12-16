using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace HikingToursCLI
{
    internal class Tour
    {
        public string Name { get; set; }
        public string Mountain { get; set; }
        public DateTime Date { get; set; }
        public double Km { get; set; }
        public int Meter { get; set; }
        public int Number { get; set; }
        public string Leader {  get; set; }

        public Tour(string line)
        {
            string[] parts = line.Split(',');
            Name = parts[0];
            Mountain = parts[1];
            Date = DateTime.Parse(parts[2]);
            Km=double.Parse(parts[3], CultureInfo.InvariantCulture);
            Meter = int.Parse(parts[4]);
            Number = int.Parse(parts[5]);
            Leader = parts[6];
        }

        public override string ToString()
        {
            return $"{Name},{Mountain},{Date:yyyy-MM-dd},{Km},{Meter},{Number},{Leader}";
        }
    }
}
