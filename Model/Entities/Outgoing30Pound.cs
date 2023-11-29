using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Outgoing30Pound
    {
        public string PalletNo { get; set; }

        public DateTime RecDateTime { get; set; }

        public List<string> LotNumbers { get; set; }

        public string TrailerNo { get; set; }

        public string OrderNo { get; set; }

        public int NumCases { get; set; }

        public int CustomerID { get; set; }

        public string CustomerName { get; set; }

        public int ProductCode { get; set; }

        public string ProductCodeName { get; set; }
    }
}
