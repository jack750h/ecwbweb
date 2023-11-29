using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Bag
    {
        public int BagID { get; set; }

        [Display(Name = "Type")]
        public string BagName { get; set; }

        [Display(Name = "Bag Weight in Lbs")]
        public decimal BagWeightLB { get; set; }

        [Display(Name = "Bag Weight in KGs")]
        public decimal BagWeightKG { get; set; }

        public string Enabled { get; set; }
    }
}