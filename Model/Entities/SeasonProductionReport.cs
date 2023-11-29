using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SeasonProductionReport
    {
        public DateTime DTDate { get; set; }

        public DateTime DTTime { get; set; }

        public string Supplier { get; set; }

        public string Grade { get; set; }

        public string Date { get; set; }

        public string Time { get; set; }

        public decimal Gross { get; set; }

        public decimal Net { get; set; }

        public string LotNo { get; set; }

        public string BinId { get; set; }

        public string TransNo { get; set; }
    }
}
