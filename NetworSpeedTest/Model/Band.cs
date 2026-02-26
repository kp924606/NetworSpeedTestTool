using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworSpeedTest.Model
{
    public class BandwidthResult
    {
        public long TotalBytes { get; set; }
        public double Seconds { get; set; }
        public double Mbps { get; set; }
    }

    //public class BandwidthProgress
    //{
    //    public long TotalBytes { get; set; }
    //    public double ElapsedSeconds { get; set; }
    //    public double Mbps { get; set; }
    //}
}
