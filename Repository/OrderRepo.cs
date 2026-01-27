using DAL;
using Model;
using Model.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class OrderRepo
    {
        private readonly DataAccess db;

        public OrderRepo()
        {
            db = new DataAccess();
        }

        public int DoesOrderExist(string orderNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderNo", SqlDbType.VarChar, 50, orderNo, ParameterDirection.Input)
            };

            return (int)db.GetValue("spDoesOrderExist", parms);
        }

        public int GetOrderCountForDay()
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 10, DateTime.Now.Year, ParameterDirection.Input),
                new ParmStruct("@Month", SqlDbType.VarChar, 10, DateTime.Now.Month.ToString().PadLeft(2, '0'), ParameterDirection.Input),
                new ParmStruct("@Date", SqlDbType.VarChar, 10, DateTime.Now.Day.ToString().PadLeft(2, '0'), ParameterDirection.Input)
            };

            return (int)db.GetValue("spGetOrderCountForDay", parms);
        }

        #region Order Production Report
        public List<OrderProduction> GetOrderProductionReport()
        {
            List<OrderProduction> orders = new List<OrderProduction>();

            DataTable dt = db.GetData("GetOrderProductionReport");

            foreach(DataRow row in dt.Rows)
            {
                orders.Add(
                        PopulateOrderProductionObj(row)
                    );
            }

            return orders;
        }

        private static OrderProduction PopulateOrderProductionObj(DataRow row)
        {
            return new OrderProduction
            {
                ProductionDate = Convert.ToDateTime(row["ProductionDate"]),
                Customer = row["Name"].ToString(),
                ShippedDate = row["ShippedDate"].ToString(),
                FinishedLotCode = row["FinishedLotNo"].ToString(),
                SemiFinishedLotCode = row["SemiFinishedLotCode"].ToString(),
                CasesPerPallet = Convert.ToInt32(row["CasesPerPallet"]),
                TotalCases = Convert.ToInt32(row["TotalCases"]),
                OrderNo = row["OrderNo"].ToString(),
                TotalOut = Convert.ToDouble(row["TotalOut"]),
                Clumps = Convert.ToDouble(row["Clumps"]),
                JuiceBerries = Convert.ToDouble(row["JuiceBerries"]),
                Puree = Convert.ToDouble(row["Puree"]),
                Rejects = Convert.ToDouble(row["Rejects"]),
                Culls = row.IsNull("Culls") ? 0.0 : Convert.ToDouble(row["Culls"]),
                Totes = Convert.ToDouble(row["Totes"]),
                FirstPass = Convert.ToDouble(row["FirstPass"]),
                Packed = Convert.ToDouble(row["Packed"]),
                ClumpsPerc = Convert.ToDouble(row["ClumpsPerc"]),
                JuiceBerriesPerc = Convert.ToDouble(row["JuiceBerriesPerc"]),
                PureePerc = Convert.ToDouble(row["PureePerc"]),
                RejectsPerc = Convert.ToDouble(row["RejectsPerc"]),
                CullsPerc = Convert.ToDouble(row["CullsPerc"]),
                TotesPerc = Convert.ToDouble(row["TotesPerc"]),
                FirstPassPerc = Convert.ToDouble(row["FirstPassPerc"]),
                PackedPerc = Convert.ToDouble(row["PackedPerc"]),
                Total = Convert.ToDouble(row["Total"]),
                Difference = Convert.ToDouble(row["Difference"]),
                Yield = Convert.ToDouble(row["Yield"]),
                Shrink = Convert.ToDouble(row["Shrink"])
            };
        }
        #endregion

        #region Order Management
        public List<ListOrderDTO> GetOrderList()
        {
            DataTable dt = db.GetData("spGetAllOrders");

            return dt.AsEnumerable().Select(row => PopulateListOrderDTO(row)).ToList();
        }

        private ListOrderDTO PopulateListOrderDTO(DataRow row)
        {
            return new ListOrderDTO()
            {
                OrderNo = row["OrderNo"].ToString(),
                OrderBatch = row["OrderBatch"].ToString(),
                CustomerID = Convert.ToInt32(row["CustomerID"]),
                CustomerName = row["Name"].ToString(),
                ProductionDate = Convert.ToDateTime(row["ProductionDate"]),
                BestBeforeDate = Convert.ToDateTime(row["BestBeforeDate"]),
                OrderCompleted = row["OrderCompleted"].ToString().ToUpper() == "Y",
                CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                Notes = row["Notes"] == DBNull.Value ? null : row["Notes"].ToString(),
                CustLotNo = row["CustLotNo"].ToString(),
            };
        }

        public List<Order> GetAllOrdersAndItems()
        {
            List<Order> orders = new List<Order>();

            DataTable dt = db.GetData("spGetAllOrders");

            foreach(DataRow row in dt.Rows)
            {
                Order order = PopulateOrderObj(row);

                order.OrderItems = new List<OrderItem>();

                List<ParmStruct> itemParms = new List<ParmStruct>
                {
                    new ParmStruct("@OrderNo", SqlDbType.VarChar, 50, order.OrderNo, ParameterDirection.Input)
                };

                DataTable dtItems = db.GetData("spGetItemsForOrder", itemParms);

                foreach (DataRow itemRow in dtItems.Rows)
                {
                    //each item
                    order.OrderItems.Add(
                            PopulateOrderItemObj(itemRow)
                        );
                }

                orders.Add(order);
            }

            return orders;
        }

        public List<Order> GetOrderAndItem(string orderNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderNo", SqlDbType.VarChar, 20, orderNo, ParameterDirection.Input)
            };

            List<Order> orders = new List<Order>();

            DataTable dt = db.GetData("spGetAllOrder", parms);

            foreach (DataRow row in dt.Rows)
            {
                Order order = PopulateOrderObj(row);

                order.OrderItems = new List<OrderItem>();

                List<ParmStruct> itemParms = new List<ParmStruct>
                {
                    new ParmStruct("@OrderNo", SqlDbType.VarChar, 50, order.OrderNo, ParameterDirection.Input)
                };

                DataTable dtItems = db.GetData("spGetItemsForOrder", itemParms);

                foreach (DataRow itemRow in dtItems.Rows)
                {
                    //each item
                    order.OrderItems.Add(
                            PopulateOrderItemObj(itemRow)
                        );
                }

                orders.Add(order);
            }

            return orders;
        }

        public Order GetOrderDetails(string orderNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderNo", SqlDbType.VarChar, 50, orderNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetOrderDetails", parms);

            //each order
            Order order = PopulateOrderObj(dt.Rows[0]);

            order.OrderItems = new List<OrderItem>();

            List<ParmStruct> itemParms = new List<ParmStruct>
            {
                new ParmStruct("@OrderNo", SqlDbType.VarChar, 50, order.OrderNo, ParameterDirection.Input)
            };

            DataTable dtItems = db.GetData("spGetItemsForOrder", itemParms);

            foreach (DataRow itemRow in dtItems.Rows)
            {
                //each item
                order.OrderItems.Add(
                        PopulateOrderItemObj(itemRow)
                    );
            }

            return order;
        }

        public List<OrderItem> GetOrderItemsForOrder(string orderNo)
        {
            var orderItems = new List<OrderItem>();

            List<ParmStruct> itemParms = new List<ParmStruct>
            {
                new ParmStruct("@OrderNo", SqlDbType.VarChar, 50, orderNo, ParameterDirection.Input)
            };

            DataTable dtItems = db.GetData("spGetItemsForOrder", itemParms);

            foreach (DataRow itemRow in dtItems.Rows)
            {
                //each item
                orderItems.Add(
                        PopulateOrderItemObj(itemRow)
                    );
            }

            return orderItems;
        }

        public OrderItem GetOrderItem(int orderItemID)
        {

            List<ParmStruct> itemParms = new List<ParmStruct>
            {
                //new ParmStruct("@OrderNo", SqlDbType.VarChar, 20, OrderNo, ParameterDirection.Input),
                //new ParmStruct("@ProdCodeID", SqlDbType.Int, 20, ProdCodeID, ParameterDirection.Input)
                new ParmStruct("@OrderItemID", SqlDbType.Int, 20, orderItemID, ParameterDirection.Input)
            };

            DataTable dtItems = db.GetData("spGetThisItemForOrder", itemParms);


            if (dtItems.Rows.Count > 0)
            {
                return PopulateOrderItemObj(dtItems.Rows[0]);
            }
            else
            {
                return null;
            }
        }

        public List<Bin> GetAllOrderBins(string orderNo)
        {
            List<Bin> bins = new List<Bin>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderNo", SqlDbType.VarChar, 50, orderNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetAllOrderBins", parms);

            foreach(DataRow row in dt.Rows)
            {
                bins.Add(
                        new Bin
                        {
                            BinNo = row["BinNo"].ToString(),
                            BinNetWeight = Convert.ToDecimal(row["BinNet"]),
                            PalletNo = row["PalletNo"].ToString(),
                            PalletNetWeight = Convert.ToDecimal(row["PalletNet"])
                        }
                    );
            }

            return bins;
        }

        public List<Order> GetOrderAndItemForCustomer(string CustomerID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CustomerID", SqlDbType.VarChar, 20, CustomerID, ParameterDirection.Input)
            };

            List<Order> orders = new List<Order>();

            DataTable dt = db.GetData("spGetCustomerOrder", parms);

            foreach (DataRow row in dt.Rows)
            {
                Order order = PopulateOrderObj(row);

                order.OrderItems = new List<OrderItem>();

                List<ParmStruct> itemParms = new List<ParmStruct>
                {
                    new ParmStruct("@OrderNo", SqlDbType.VarChar, 50, order.OrderNo, ParameterDirection.Input)
                };

                DataTable dtItems = db.GetData("spGetItemsForOrder", itemParms);

                foreach (DataRow itemRow in dtItems.Rows)
                {
                    //each item
                    order.OrderItems.Add(
                            PopulateOrderItemObj(itemRow)
                        );
                }

                orders.Add(order);
            }

            return orders;
        }

        public List<Order> GetOrderAndItemForCompletedOrNot(string CompletedID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@YesOrNoID", SqlDbType.VarChar, 20, CompletedID, ParameterDirection.Input)
            };

            List<Order> orders = new List<Order>();

            DataTable dt = db.GetData("spGetCompletedOrNot_Order", parms);

            foreach (DataRow row in dt.Rows)
            {
                Order order = PopulateOrderObj(row);

                order.OrderItems = new List<OrderItem>();

                List<ParmStruct> itemParms = new List<ParmStruct>
                {
                    new ParmStruct("@OrderNo", SqlDbType.VarChar, 50, order.OrderNo, ParameterDirection.Input)
                };

                DataTable dtItems = db.GetData("spGetItemsForOrder", itemParms);

                foreach (DataRow itemRow in dtItems.Rows)
                {
                    //each item
                    order.OrderItems.Add(
                            PopulateOrderItemObj(itemRow)
                        );
                }

                orders.Add(order);
            }

            return orders;
        }
        

        public bool CreateNewOrder(Order order, OrderItem item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderNo", SqlDbType.VarChar, 50, order.OrderNo, ParameterDirection.Input),
                new ParmStruct("@OrderBatch", SqlDbType.VarChar, 50, order.OrderBatch, ParameterDirection.Input),
                new ParmStruct("@SemiLotCode", SqlDbType.VarChar, 50, order.SemiLotCode, ParameterDirection.Input),
                new ParmStruct("@CustomerID", SqlDbType.Int, 0, order.CustomerID, ParameterDirection.Input),
                new ParmStruct("@ProductionDate", SqlDbType.DateTime, 0, order.ProductionDate, ParameterDirection.Input),
                new ParmStruct("@BestBeforeDate", SqlDbType.DateTime, 0, order.BestBeforeDate, ParameterDirection.Input),
                new ParmStruct("@CreatedDate", SqlDbType.DateTime, 0, order.CreatedDate, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.Int, 0, item.ProductID, ParameterDirection.Input),
                new ParmStruct("@ProductCode", SqlDbType.Int, 0 , item.ProductCode, ParameterDirection.Input),
                new ParmStruct("@ProductGrade", SqlDbType.Int, 0, item.ProductGrade, ParameterDirection.Input),
                new ParmStruct("@BoxSize", SqlDbType.Int, 0, item.BoxSize, ParameterDirection.Input),
                new ParmStruct("@BagSize", SqlDbType.Int, 0, item.BagSize, ParameterDirection.Input),
                new ParmStruct("@CasesPerPallet", SqlDbType.Int, 0, item.CasesPerPallet, ParameterDirection.Input),
                new ParmStruct("@TotalCassesQty", SqlDbType.Int, 0, item.TotalCassesQty, ParameterDirection.Input),
                new ParmStruct("@Notes", SqlDbType.VarChar, 500, order.Notes, ParameterDirection.Input),
                new ParmStruct("@CustomerItemCode", SqlDbType.VarChar, 50, item.CustomerItemCode, ParameterDirection.Input),
                new ParmStruct("@CustomerMaterialDescription", SqlDbType.VarChar, 0, item.CustomerMaterialDescription, ParameterDirection.Input),
                new ParmStruct("@CustLotNo", SqlDbType.VarChar, 25, order.CustLotNo, ParameterDirection.Input)
            };
            
            return db.SendData("spCreateOrder", parms) > 0;
        }

        public bool EditOrder(Order order, string username)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@Username", SqlDbType.VarChar, 255, username, ParameterDirection.Input),
                new ParmStruct("@OrderNo", SqlDbType.VarChar, 50, order.OrderNo, ParameterDirection.Input),
                new ParmStruct("@CustomerID", SqlDbType.Int, 0, order.CustomerID, ParameterDirection.Input),
                new ParmStruct("@ProductionDate", SqlDbType.DateTime, 0, order.ProductionDate, ParameterDirection.Input),
                new ParmStruct("@BestBeforeDate", SqlDbType.DateTime, 0, order.BestBeforeDate, ParameterDirection.Input),
                new ParmStruct("@Notes", SqlDbType.VarChar, 500, order.Notes, ParameterDirection.Input),
                new ParmStruct("@CustLotNo", SqlDbType.VarChar, 25, order.CustLotNo, ParameterDirection.Input)
            };

            return db.SendData("spEditOrder", parms) > 0;
        }

        public bool EditItem(OrderItem item, string username)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Username", SqlDbType.VarChar, 255, username, ParameterDirection.Input),
                new ParmStruct("@OrderItemsID", SqlDbType.Int, 0, item.OrderItemsID, ParameterDirection.Input),
                new ParmStruct("@ProdID", SqlDbType.Int, 0, item.ProductID, ParameterDirection.Input),
                new ParmStruct("@ProdCodeID", SqlDbType.Int, 0, item.ProductCode, ParameterDirection.Input),
                new ParmStruct("@ProdGradeID", SqlDbType.Int, 0, item.ProductGrade, ParameterDirection.Input),
                new ParmStruct("@BoxSize", SqlDbType.Int, 0, item.BoxSize, ParameterDirection.Input),
                new ParmStruct("@BagSize", SqlDbType.Int, 0, item.BagSize, ParameterDirection.Input),
                new ParmStruct("@CasesPerPallet", SqlDbType.Int, 0, item.CasesPerPallet, ParameterDirection.Input),
                new ParmStruct("@TotalCases", SqlDbType.Int, 0, item.TotalCassesQty, ParameterDirection.Input),
                new ParmStruct("@CustomerItemCode", SqlDbType.VarChar, 50, item.CustomerItemCode, ParameterDirection.Input),
                new ParmStruct("@CustomerMaterialDescription", SqlDbType.VarChar, 0, item.CustomerMaterialDescription, ParameterDirection.Input)
            };

            return db.SendData("spEditItem", parms) > 0;
        }

        public bool FlipCompleted(string OrderNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderNo", SqlDbType.VarChar, 50, OrderNo, ParameterDirection.Input)
            };

            return db.SendData("spFlipCompletedOrderStatus", parms) > 0;
        }

        public string GetProdName(int ProdID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
        {
            new ParmStruct("@ProdID", SqlDbType.Int, 0, ProdID, ParameterDirection.Input),
            new ParmStruct("@ProductName", SqlDbType.VarChar, 255, "", ParameterDirection.Output)
        };

            db.SendData("spGetProductName", parms);
            return parms[1].Value?.ToString() ?? "Product not found";
        }

        public bool AddNewItem(OrderItem item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderNo", SqlDbType.VarChar, 50, item.OrderNo, ParameterDirection.Input),
                new ParmStruct("@OrderBatch", SqlDbType.VarChar, 50, item.OrderBatch, ParameterDirection.Input),
                new ParmStruct("@CreatedDate", SqlDbType.DateTime, 0, item.CreatedDate, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.Int, 0, item.ProductID, ParameterDirection.Input),
                new ParmStruct("@ProductCode", SqlDbType.Int, 0, item.ProductCode, ParameterDirection.Input),
                new ParmStruct("@ProductGrade", SqlDbType.Int, 0, item.ProductGrade, ParameterDirection.Input),
                new ParmStruct("@BoxSize", SqlDbType.Int, 0, item.BoxSize, ParameterDirection.Input),
                new ParmStruct("@BagSize", SqlDbType.Int, 0, item.BagSize, ParameterDirection.Input),
                new ParmStruct("@CasesPerPallet", SqlDbType.Int, 0, item.CasesPerPallet, ParameterDirection.Input),
                new ParmStruct("@TotalCassesQty", SqlDbType.Int, 0, item.TotalCassesQty, ParameterDirection.Input),
                new ParmStruct("@CustomerItemCode", SqlDbType.VarChar, 50, item.CustomerItemCode, ParameterDirection.Input),
                new ParmStruct("@ItemCompleted", SqlDbType.VarChar, 1, "N", ParameterDirection.Input),
                new ParmStruct("@CustomerMaterialDescription", SqlDbType.VarChar, 0, item.CustomerMaterialDescription, ParameterDirection.Input),

            };

            return db.SendData("spAddItem", parms) > 0;
        }

        private static Order PopulateOrderObj(DataRow row)
        {
            //each order
            return new Order
            {
                OrderID = Convert.ToInt32(row["OrderID"]),
                OrderNo = row["OrderNo"].ToString(),
                OrderBatch = row["OrderBatch"].ToString(),
                SemiLotCode = row["SemiFinishedLotCode"].ToString(),
                CustomerID = Convert.ToInt32(row["CustomerID"]),
                Customer = row["Name"].ToString(),
                ProductionDate = Convert.ToDateTime(row["ProductionDate"]),
                BestBeforeDate = Convert.ToDateTime(row["BestBeforeDate"]),
                OrderCompleted = row["OrderCompleted"].ToString(),
                CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                Notes = row["Notes"].ToString(),
                CustLotNo = row["CustLotNo"].ToString()
            };
        }

        private static OrderItem PopulateOrderItemObj(DataRow itemRow)
        {
            return new OrderItem
            {
                OrderItemsID = Convert.ToInt32(itemRow["OrderItemsID"]),
                OrderNo = itemRow["OrderNo"].ToString(),
                OrderBatch = itemRow["OrderBatch"].ToString(),
                ProductID = Convert.ToInt32(itemRow["ProductID"]),
                Product = itemRow["EnglishTitle"].ToString(),
                ProductCode = Convert.ToInt32(itemRow["ProductCode"]),
                ProductCodeName = itemRow["ProductCodeName"].ToString(),
                ProductGrade = Convert.ToInt32(itemRow["ProductGrade"]),
                ProductGradeName = itemRow["BerryGrade"].ToString(),
                BoxSize = Convert.ToInt32(itemRow["BoxSize"]),
                BoxSizeName = itemRow["BoxSizeName"].ToString(),
                BagSize = Convert.ToInt32(itemRow["BagSize"]),
                BagSizeName = itemRow["BagSizeName"].ToString(),
                CasesPerPallet = Convert.ToInt32(itemRow["CasesPerPallet"]),
                TotalCassesQty = Convert.ToInt32(itemRow["TotalCassesQty"]),
                ItemCompleted = itemRow["ItemCompleted"].ToString(),
                CreatedDate = Convert.ToDateTime(itemRow["CreatedDate"]),
                CustomerItemCode = itemRow["CustomerItemCode"].ToString(),
                CustomerMaterialDescription = itemRow["CustomerMaterialDescription"].ToString()
            };
        }

        public bool DeleteOrder(string orderNo, string username)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderNo", SqlDbType.VarChar, 20, orderNo, ParameterDirection.Input),
                new ParmStruct("@Username", SqlDbType.VarChar, 255, username, ParameterDirection.Input),
            };

            return db.SendData("spDeleteOrder", parms) > 0;
        }

        public bool DeleteOrderItem(string orderNo, string prodCodeID, string username)
        {
            List<ParmStruct> parms = new List<ParmStruct>
             {
                 new ParmStruct("@OrderNo", SqlDbType.VarChar, 20, orderNo, ParameterDirection.Input),
                 new ParmStruct("@ProdCodeID", SqlDbType.VarChar, 18, prodCodeID, ParameterDirection.Input),
                 new ParmStruct("@Username", SqlDbType.VarChar, 255, username, ParameterDirection.Input)
             };

            return db.SendData("spDeleteItemToOrder", parms) > 0;
        }

        public bool FlipItemCompleted(int orderItemID, string currentValue)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderItemID", SqlDbType.Int, 20, orderItemID, ParameterDirection.Input),
                new ParmStruct("@FlipValue", SqlDbType.VarChar, 1, (currentValue == "Y" ? "N" : "Y"), ParameterDirection.Input)
            };

            return db.SendData("spFlipCompletedItemStatus", parms) > 0;
        }

        public ProductCodeSelectionDTO GetProductCodeSelectionDTO(int prodCodeID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProdCodeID", SqlDbType.Int, 20, prodCodeID, ParameterDirection.Input),
            };

            DataTable dt = db.GetData("spGetProdCodeSelection", parms);

            if (dt.Rows.Count > 0)
            {
                return PopulateProdCodeSelectionDTO(dt.Rows[0]);
            }
            else
            {
                return null;
            }
        }

        private ProductCodeSelectionDTO PopulateProdCodeSelectionDTO(DataRow row)
        {
            return new ProductCodeSelectionDTO()
            {
                ProductCodeID = Convert.ToInt32(row["ID"]),
                ProductID = Convert.ToInt32(row["ProductID"]),
                BoxCodeID = Convert.ToInt32(row["BoxCode"]),
                BagCodeID = Convert.ToInt32(row["BagCode"])
            };
        }

        #endregion
    }
}
