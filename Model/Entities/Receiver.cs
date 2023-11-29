using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Receiver
    {
        [Display(Name = "ID")]
        public int RecvID { get; set; }

        [Display(Name = "Name")]
        public string RecvName { get; set; }
    }
}
