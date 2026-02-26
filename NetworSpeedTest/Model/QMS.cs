using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworSpeedTest.Model
{
    public class QMS
    {
        public string Action { get; set; }
        public long Bytes { set; get; }
        public double Seconds { set; get; }

        public int Index { set; get; }

        public QMS(string a, long b, double s, int i = 0) 
        {
            this.Action = a;
            this.Bytes = b;
            this.Seconds = s;
        }
    }
}
