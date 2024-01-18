using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Bin
    {
        [Display(Name = "Bin #")]
        public string BinNo { get; set; }

        [Display(Name = "Bin Net Weight")]
        public decimal BinNetWeight { get; set; }

        [Display(Name = "Pallet #")]
        public string PalletNo { get; set; }

        [Display(Name = "Pallet Net Weight")]
        public decimal PalletNetWeight { get; set; }
    }
}
