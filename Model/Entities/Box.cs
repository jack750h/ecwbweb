using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Box
    {
        public int BoxID { get; set; }

        [Display(Name = "Type")]
        public string BoxName { get; set; }

        [Display(Name = "Box Weight in Lbs")]
        public decimal BoxWeightLB { get; set; }

        [Display(Name = "Box Weight in KGs")]
        public decimal BoxWeightKG { get; set; }

        public string Enabled { get; set; }
    }
}
