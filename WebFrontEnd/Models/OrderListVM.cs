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
        [DisplayName("Order No.")]
        public string? OrderNoQuery { get; set; }

        [DisplayName("Customer")]
        public int? CustomerIDQuery { get; set; }

        [DisplayName("Completed")]
        public string? CompletedQuery { get; set; }

        public Order DisplayOrder { get; set; }

        public List<ListOrderDTO> OrderList { get; set; }
    }
}