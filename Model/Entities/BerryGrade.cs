using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class BerryGrade
    {
        [Display(Name = "Grade ID")]
        public int GradeID { get; set; }

        [Display(Name = "Berry Grade")]
        public string BerryGradeName { get; set; }

        public string Enabled { get; set; }
    }
}
