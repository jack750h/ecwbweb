using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.DTO
{
    public class ProductCodeSelectionDTO
    {
        public int ProductCodeID { get; set; }
        public int ProductID { get; set; }
        public int BoxCodeID { get; set; }
        public int BagCodeID { get; set; }
    }
}
