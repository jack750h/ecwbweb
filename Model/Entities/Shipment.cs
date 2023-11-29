using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Shipment
    {
        public int InfoID { get; set; }

        [Display(Name = "Trailer Number")]
        public string TrailerNumber { get; set; }

        [Display(Name = "Customer")]
        public int CustomerID { get; set; }

        public string CustomerName { get; set; }

        [Display(Name = "Container Tare Weight")]
        public decimal ContainerTareWeight { get; set; }

        [Display(Name = "Seal Number")]
        public string SealNumber { get; set; }

        [Display(Name = "Temperature Monitor Number")]
        public string TemperatureMonitorNumber { get; set; }

        [Display(Name = "BOL Number")]
        public string BolNumber { get; set; }

        public DateTime CreatedAt { get; set; }

        public int Completed { get; set; }

        public int ScanID { get; set; }

        [Display(Name = "Bin or Pallet ID")]
        public string Scan { get; set; }

        public DateTime ScannedAt { get; set; }
    }
}
