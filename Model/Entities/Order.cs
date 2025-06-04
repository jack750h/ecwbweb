using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Order
    {
        [Display(Name = "Order ID")]
        public int OrderID { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Order Number")]
        public string OrderNo { get; set; }

        [Display(Name = "Finished Lot Code")]
        public string OrderBatch { get; set; }

        [Display(Name = "Semi-Finished Lot Code")]
        public string SemiLotCode { get; set; }

        [Required]
        [Display(Name = "Customer ID")]
        public int CustomerID { get; set; }

        [Display(Name = "Customer")]
        public string Customer { get; set; }

        [Required]
        [Display(Name = "Production Date")]
        //[DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}")]
        [DataType(DataType.Date)]
        public DateTime? ProductionDate { get; set; }

        [Display(Name = "Best Before Date")]
        //[DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}")]
        [DataType(DataType.Date)]
        public DateTime BestBeforeDate { get; set; }

        [Display(Name = "Order Completed?")]
        public string OrderCompleted { get; set; }

        [Display(Name = "Date Created")]
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy hh:mm tt}")]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Notes")]
        public string? Notes { get; set; }

        [Display(Name = "Order Items")]
        public List<OrderItem> OrderItems { get; set; }
    }

    public class OrderItem
    {
        [Display(Name = "Item ID")]
        public int OrderItemsID { get; set; }

        [Display(Name = "Order Number")]
        public string OrderNo { get; set; }

        [Display(Name = "Order Batch")]
        public string OrderBatch { get; set; }

        [Required]
        [Display(Name = "Product ID")]
        public int ProductID { get; set; }

        [Display(Name = "Product")]
        public string Product { get; set; }

        [Required]
        [Display(Name = "Product Code ID")]
        public int ProductCode { get; set; }

        [Display(Name = "Product Code")]
        public string ProductCodeName { get; set; }

        [Required]
        [Display(Name = "Product Grade ID")]
        public int ProductGrade { get; set; }

        [Display(Name = "Box Size ID")]
        public int BoxSize { get; set; }

        [Display(Name = "Bag Size ID")]
        public int BagSize { get; set; }

        [Display(Name = "Box Size")]
        public string BoxSizeName { get; set; }

        [Display(Name = "Bag Size")]
        public string BagSizeName { get; set; }

        [Display(Name = "Product Grade")]
        public string ProductGradeName { get; set; }

        [Required]
        [Display(Name = "Cases Per Pallet")]
        public int CasesPerPallet { get; set; }

        [Required]
        [Display(Name = "Total Cases")]
        public int TotalCassesQty { get; set; }

        [Display(Name = "Item Completed?")]
        public string ItemCompleted { get; set; }

        [Display(Name = "Date Created")]
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy HH:mm tt}")]
        public DateTime CreatedDate { get; set; }

        [Required]
        [Display(Name = "Customer Item Code")]
        public string? CustomerItemCode { get; set; }

        [Required]
        [Display(Name = "Customer Material Description")]
        public string? CustomerMaterialDescription { get; set; }
    }
}
