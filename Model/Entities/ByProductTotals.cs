using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ByProductTotals
    {
        public decimal Gross { get; set; }

        public decimal Tare { get; set; }

        public decimal Net { get; set; }

        public int Amount { get; set; }

        public string ProductCode { get; set; }
    }
}
