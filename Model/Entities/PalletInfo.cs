using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PalletInfo
    {
        public long PalletNo { get; set; }
        public string BatchNo { get; set; }
        public string LotNo { get; set; }
        public decimal Tare { get; set; }
        public decimal Gross { get; set; }
        public decimal Net { get; set; }
        public string Unit { get; set; }
        public int NumCases { get; set; }
        public string OrderNo { get; set; }
        public int ProductID { get; set; }
        public int ProductCode { get; set; }
        public int ProductGrade { get; set; }
        public int BoxSize { get; set; }
        public DateTime RecDateTime { get; set; }
        public DateTime ShippedDate { get; set; }
        public DateTime  ScannedAt { get; set; }
        public string TrailerNumber { get; set; }
        public String  BolNumber { get; set; }
    }
}