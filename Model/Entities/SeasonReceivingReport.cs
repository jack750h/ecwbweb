using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SeasonReceivingReport
    {
        public DateTime DateTime { get; set; }

        public string Supplier { get; set; }

        public string Field { get; set; }

        public string LotNo { get; set; }

        public string BlueTotesOrSmallBin { get; set; }

        public int QuantityTotesBins { get; set; }

        public decimal Tare { get; set; }

        public decimal Gross { get; set; }

        public decimal Net { get; set; }

        public string Date { get; set; }

        public string Time { get; set; }
    }
}
