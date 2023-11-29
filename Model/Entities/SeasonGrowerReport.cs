using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SeasonGrowerReport
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public decimal VolumeDelivered { get; set; }

        public decimal Percentage { get; set; }

        public decimal VolumeProduced { get; set; }

        public decimal Shrinkage { get; set; }
    }
}
