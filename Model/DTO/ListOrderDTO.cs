using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.DTO
{
    public class ListOrderDTO
    {
        public string OrderNo { get; set; }
        public string OrderBatch { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public DateTime ProductionDate { get; set; }
        public DateTime BestBeforeDate { get; set; }
        public bool OrderCompleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? Notes { get; set; }
        public string? CustLotNo { get; set; }
    }
}
