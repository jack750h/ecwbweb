using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Device
    {
        public string IP { get; set; }

        [Display(Name = "Device ID")]
        public int DeviceID { get; set; }

        public int Enabled { get; set; }

        [Display(Name = "Device Name")]
        public string DeviceName { get; set; }

        [Display(Name = "Station Type")]
        public int StationType { get; set; }
        
        public int Status { get; set; }

        [Display(Name = "Last Message")]
        public DateTime LastMessage { get; set; }
    }
}
