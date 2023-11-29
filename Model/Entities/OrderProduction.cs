using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class OrderProduction
    {
        [Display(Name = "Production Date")]
        public DateTime ProductionDate { get; set; }

        [Display(Name = "Customer")]
        public string Customer { get; set; }

        [Display(Name = "Shipped Date")]
        public string ShippedDate { get; set; }

        [Display(Name = "Finished Lot Code")]
        public string FinishedLotCode { get; set; }

        [Display(Name = "Semi-Finished Lot Code")]
        public string SemiFinishedLotCode { get; set; }

        [Display(Name = "Cases Per Pallet")]
        public int CasesPerPallet { get; set; }

        [Display(Name = "Total Cases")]
        public int TotalCases { get; set; }

        [Display(Name = "Order Number")]
        public string OrderNo { get; set; }

        [Display(Name = "Lbs of Semi or First Pass Out")]
        public double TotalOut { get; set; }

        [Display(Name = "Lbs of IQF Clumps")]
        public double Clumps { get; set; }

        [Display(Name = "Lbs of IQF Juice Berries")]
        public double JuiceBerries { get; set; }

        [Display(Name = "Lbs of IQF Puree")]
        public double Puree { get; set; }

        [Display(Name = "Lbs of IQF CS Rejects")]
        public double Rejects { get; set; }

        [Display(Name = "Lbs of IQF Culls")]
        public double Culls { get; set; }

        [Display(Name = "Lbs of IQF Totes")]
        public double Totes { get; set; }

        [Display(Name = "Lbs of IQF First Pass")]
        public double FirstPass { get; set; }

        [Display(Name = "Packed Lbs")]
        public double Packed { get; set; }

        [Display(Name = "% of IQF Clumps")]
        public double ClumpsPerc { get; set; }

        [Display(Name = "% of IQF Juice Beries")]
        public double JuiceBerriesPerc { get; set; }

        [Display(Name = "% of IQF Puree")]
        public double PureePerc { get; set; }

        [Display(Name = "% of IQF CS Rejects")]
        public double RejectsPerc { get; set; }

        [Display(Name = "% of IQF Culls")]
        public double CullsPerc { get; set; }

        [Display(Name = "% of IQF Totes")]
        public double TotesPerc { get; set; }

        [Display(Name = "% of IQF First Pass")]
        public double FirstPassPerc { get; set; }

        [Display(Name = "Packed %")]
        public double PackedPerc { get; set; }

        [Display(Name = "Total")]
        public double Total { get; set; }

        [Display(Name = "Difference")]
        public double Difference { get; set; }

        [Display(Name = "Yield")]
        public double Yield { get; set; }

        [Display(Name = "Shrink")]
        public double Shrink { get; set; }
    }
}