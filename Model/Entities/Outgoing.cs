using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Outgoing
    {
        public int TransNo { get; set; }

        [DisplayFormat(DataFormatString = "{0:HH:mm:ss tt, MMMM dd, yyyy}")]
        public DateTime insDateTime { get; set; }

        public string SealNo { get; set; }

        public string TempNo { get; set; }

        public string BOLNo { get; set; }

        public decimal ContainerTareWeight { get; set; }

        public string PalletNo { get; set; }

        public string TrailerNo { get; set; }

        public int CustomerID { get; set; }

        public string Name { get; set; }

        public string LotNo { get; set; }

        public int TotalBox { get; set; }
    }
}