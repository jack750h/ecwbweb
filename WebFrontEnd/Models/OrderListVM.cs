using Model;
using Model.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace WebFrontEnd.Models
{
    public class OrderListVM
    {
        public Order DisplayOrder { get; set; }

        public List<ListOrderDTO> OrderList { get; set; }
    }
}