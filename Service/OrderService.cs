using Model;
using Model.DTO;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class OrderService
    {
        private readonly OrderRepo repo;

        public OrderService()
        {
            repo = new OrderRepo();
        }

        public int GetOrderCountForDay()
        {
            return repo.GetOrderCountForDay();
        }

        #region Order Production Report
        public List<OrderProduction> GetOrderProductionReport()
        {
            return repo.GetOrderProductionReport();
        }
        #endregion

        #region Order Management

        public List<ListOrderDTO> GetOrderList()
        {
            return repo.GetOrderList();
        }

        public bool AddNewItem(OrderItem item)
        {
            return repo.AddNewItem(item);
        }

        public int DoesOrderExist(string orderNo)
        {
            return repo.DoesOrderExist(orderNo);
        }

        public List<Order> GetAllOrdersAndItems()
        {
            return repo.GetAllOrdersAndItems();
        }

        public List<Order> GetOrderAndItem(string orderNo)
        {
            return repo.GetOrderAndItem(orderNo);
        }

        public Order GetOrderDetails(string orderNo)
        {
            return repo.GetOrderDetails(orderNo);
        }

        public List<OrderItem> GetOrderItemsForOrder(string orderNo)
        {
            return repo.GetOrderItemsForOrder(orderNo);
        }
        
        public OrderItem GetOrderItem(int orderItemID)
        {
            return repo.GetOrderItem(orderItemID);
        }

        public List<Bin> GetAllOrderBins(string orderNo)
        {
            return repo.GetAllOrderBins(orderNo);
        }

        public bool CreateNewOrder(Order order, OrderItem item)
        {
            return repo.CreateNewOrder(order, item);
        }

        public bool EditOrder(Order order, string username)
        {
            return repo.EditOrder(order, username);
        }

        public bool EditItem(OrderItem item, string username)
        {
            return repo.EditItem(item, username);
        }

        public bool FlipCompleted(string orderNo)
        {
            return repo.FlipCompleted(orderNo);
        }

        public List<Order> GetOrderAndItemForCustomer(string CustomerID) 
        {
            return repo.GetOrderAndItemForCustomer(CustomerID);
        }
        public List<Order> GetOrderAndItemForCompletedOrNot(string CompletedID)
        {
            return repo.GetOrderAndItemForCompletedOrNot(CompletedID);
        }

        public bool DeleteOrder(string orderNo, string username)
        {
            return repo.DeleteOrder(orderNo, username);
        }

        public bool DeleteOrderItem(string orderNo, string prodCodeID, string username)
        {
            return repo.DeleteOrderItem(orderNo, prodCodeID, username);
        }

        public bool FlipItemCompleted(int orderItemID, string currentValue)
        {
            return repo.FlipItemCompleted(orderItemID, currentValue);
        }

        public ProductCodeSelectionDTO GetProductCodeSelectionDTO(int prodCodeID)
        {
            return repo.GetProductCodeSelectionDTO(prodCodeID);
        }

        public string GetProdName(int ProdID)
        {
            return repo.GetProdName(ProdID);
        }

        #endregion
    }
}
