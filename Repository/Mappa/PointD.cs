using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Mappa
{
    [Serializable()]
    public class PointD
    {
        
        public decimal X { get; set; }
        public decimal Y { get; set; }
        public PointD()
        {
        }

        public PointD(decimal x, decimal y)
        {
            this.X = x;
            this.Y = y;
        }
    }
}
