using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ProductCode
    {
        public int ID { get; set; }

        [Display(Name = "Product ID")]
        public int ProductID { get; set; }

        [Display(Name = "Product")]
        public string ProductName { get; set; }

        [Display(Name = "Product Code")]
        public string ProductCodeName { get; set; }

        [Display(Name = "Enabled")]
        public string Enabledd { get; set; }

        [Display(Name = "Used In")]
        public int UsedIn { get; set; }

        [Display(Name = "Used In")]
        public string UsedInName { get; set; }

        [Display(Name = "Box ID")]
        public int BoxID { get; set; }

        [Display(Name = "Box Code")]
        public string BoxCodeName { get; set; }

        [Display(Name = "Bag ID")]
        public int BagID { get; set; }

        [Display(Name = "Bag Code")]
        public string BagCodeName { get; set; }

    }
}

