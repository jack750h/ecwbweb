using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ReceivingScale
    {
        [Display(Name = "Device ID")]
        public int DeviceID { get; set; }

        [Display(Name = "Lot Number")]
        public string LotNo { get; set; }

        [Display(Name = "Serial Number")]
        public string SerialNo { get; set; }

        [Display(Name = "Carrier ID")]
        public int CarrierID { get; set; }

        [Display(Name = "Carrier Name")]
        public string CarrierName { get; set; }

        [Display(Name = "Supplier ID")]
        public int SupplierID { get; set; }

        [Display(Name = "Supplier Name")]
        public string SupplierName { get; set; }

        [Display(Name = "Product ID")]
        public int ProductID { get; set; }

        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        public decimal Gross { get; set; }

        public decimal Tare { get; set; }

        public decimal Net { get; set; }

        [Display(Name = "Blue Totes or Small Bins")]
        public string BlueTotesOrSmallBins { get; set; }

        [Display(Name = "Quantity Totes/Bins")]
        public int QuantityTotesBins { get; set; }

        public int Status { get; set; }

        [Display(Name = "Record Date/Time")]
        public DateTime RecDateTime { get; set; }

        [Display(Name = "Insert Date/Time")]
        public DateTime InsDateTime { get; set; }

        [Display(Name = "Pallet Weight")]
        public decimal PalletWeight { get; set; }

        [Display(Name = "Receiver ID")]
        public int ReceiverID { get; set; }

        [Display(Name = "Receiver Name")]
        public string ReceiverName { get; set; }

        public decimal TotalNet { get; set; }
    }
}
