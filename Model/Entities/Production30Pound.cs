using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Production30Pound
    {
        public int ID { get; set; }

        [Display(Name = "Lot Number")]
        public string LotNo { get; set; }

        [Display(Name = "Pallet Number")]
        public long PalletNo { get; set; }

        [Display(Name = "Order Number")]
        public string OrderNo { get; set; }

        [Display(Name = "Batch Number")]
        public string BatchNo { get; set; }

        public decimal Gross { get; set; }

        public decimal Tare { get; set; }

        public decimal Net { get; set; }

        [Display(Name = "Number of Cases")]
        public int NumCases { get; set; }

        public string Unit { get; set; }

        [Display(Name = "Record Date/Time")]
        public DateTime RecDateTime { get; set; }

        [Display(Name = "Insert Date/Time")]
        public DateTime InsDateTime { get; set; }

        [Display(Name = "State Code")]
        public int StateCode { get; set; }

        public string ProductCode { get; set; }

        public string BoxSize { get; set; }

        public List<string> Bins { get; set; }
    }
}
