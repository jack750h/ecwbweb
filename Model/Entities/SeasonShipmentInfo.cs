using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SeasonShipmentInfo
    {
        public DateTime CreatedAt { get; set; }

        public decimal ContainerTareWeight { get; set; }

        public string TrailerNumber { get; set; }

        public string SealNumber { get; set; }

        public string BOLNumber { get; set; }

        public int Qty { get; set; }
    }
}
