using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Model
{
    public class ViewModel
    {
        public Order Order { get; set; }

        public OrderItem OrderItem { get; set; }
    }
}