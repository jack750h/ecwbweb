using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ProductionTracker
    {
        [Display(Name = "Production ID")]
        public int ProductionID { get; set; }

        [Display(Name = "Record Number")]
        public int RecNo { get; set; }

        [Display(Name = "Product ID")]
        public int ProductID { get; set; }

        [Display(Name = "Product Code")]
        public string ProductCode { get; set; }

        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        [Display(Name = "Customer ID")]
        public int CustomerID { get; set; }

        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; }

        [Display(Name = "Supplier ID")]
        public int SupplierID { get; set; }

        [Display(Name = "Supplier Name")]
        public string SupplierName { get; set; }

        public decimal Gross { get; set; }

        public decimal Net { get; set; }

        public decimal Tare { get; set; }

        public string Unit { get; set; }

        [Display(Name = "Total Box")]
        public int TotalBox { get; set; }

        [Display(Name = "Total Weight")]
        public int TotalWeight { get; set; }

        [Display(Name = "Transaction Number")]
        public string TransNo { get; set; }

        public int Station { get; set; }

        [Display(Name = "Lot Number")]
        public string LotNo { get; set; }

        [Display(Name = "Bin ID")]
        public string BinID { get; set; }

        [Display(Name = "Date")]
        public string rDate { get; set; }

        [Display(Name = "Time")]
        public string rTime { get; set; }

        [Display(Name = "Shipped?")]
        public bool Shipped { get; set; }

        public DateTime RecDateTime { get; set; }

        [Display(Name = "Shipped To")]
        public string Name { get; set; }

        public string OrderNo { get; set; }

        public string OrderLotNo { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ShippedDate { get; set; }

        public string TrailerNumber { get; set; }
    }
}

