using Microsoft.Reporting.WebForms;
using Model;
using Model.DTO;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebFrontEnd.Models;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [AllUsersAuthorize]
    public class OrderController : Controller
    {
        private readonly OrderService service = new OrderService();
        private readonly SetupService setupService = new SetupService();
        private readonly LookupsService lookupsService = new LookupsService();

        public ActionResult OrderManagement()
        {
            return View();
        }

        public ActionResult OrderProduction()
        {
            List<OrderProduction> orders = service.GetOrderProductionReport();
            ViewBag.Count = orders.Count;
            ViewBag.ReportViewer = GenerateProduction30PoundReport(orders);
            return View("OrderProductionReport");
        }

        public ActionResult OrderProductionReport()
        {
            return View();
        }

        public ActionResult ViewAllOrders()
        {
            var orders = service.GetOrderList();

            OrderListVM vm = new OrderListVM()
            {
                DisplayOrder = new Order(),
                OrderList = orders,
            };

            ViewBag.Customers = lookupsService.GetAllCustomers();

            return View(vm);
        }

        public ActionResult OrderEditDetails(string orderNo)
        {
            ViewBag.Customers = lookupsService.GetCustomers();
            return View(service.GetOrderDetails(orderNo));
        }

        [HttpPost]
        public ActionResult OrderEditDetails(Order order)
        {
            if (string.IsNullOrWhiteSpace(order.Notes))
            {
                order.Notes = "";
            }

            ViewBag.Customers = lookupsService.GetCustomers();

            if (ModelState.IsValid)
            {
                var orderInDb = service.GetOrderDetails(order.OrderNo);

                if (DbOrderDifferent(orderInDb, order))
                {
                    order.BestBeforeDate = order.ProductionDate.AddYears(2);

                    if (service.EditOrder(order, User.Identity.Name))
                    {
                        ViewBag.SuccessMsg = $"Order #{order.OrderNo} has been successfully edited!";
                        return View(service.GetOrderDetails(order.OrderNo));
                    }
                }
            }

            var orderWithItems = service.GetOrderDetails(order.OrderNo);

            order.OrderItems = orderWithItems.OrderItems;
            return View(order);
        }

        public ActionResult OrderItemsReport(string orderNo)
        {
            if (orderNo == null)
                return RedirectToAction("ViewAllOrders");

            var order = service.GetOrderDetails(orderNo);

            if (order == null)
                return RedirectToAction("ViewAllOrders");

            var orderItems = service.GetOrderItemsForOrder(orderNo);

            ViewBag.ReportViewer = GenerateOrderItemsReport(orderNo, orderItems);
            ViewBag.Count = orderItems.Count;

            return View();
        }

        public ActionResult ItemEditDetails(string orderNo, int orderItemsID)
        {
            if (service.DoesOrderExist(orderNo) == 0)
            {
                OrderListVM vm = new OrderListVM()
                {
                    DisplayOrder = new Order(),
                    OrderList = service.GetOrderList()
                };

                ViewBag.Customers = lookupsService.GetAllCustomers();

                return View("ViewAllOrders", vm);
            }

            var item = service.GetOrderItem(orderItemsID);

            if (item != null)
            {
                ViewBag.Customers = lookupsService.GetCustomers();
                ViewBag.Products = lookupsService.GetProducts();
                ViewBag.ProductCodes = lookupsService.GetCodes();
                ViewBag.ProductGrades = setupService.GetBerryGrades();
                ViewBag.BoxSizes = lookupsService.GetBoxSizes();
                ViewBag.BagSizes = lookupsService.GetBagSizes();

                return View(item);
            }
            else
            {
                return View("OrderEditDetails", service.GetOrderDetails(orderNo));
            }
        }

        [HttpPost]
        public ActionResult ItemEditDetails(OrderItem orderItem)
        {
            if (service.DoesOrderExist(orderItem.OrderNo) == 0)
            {
                OrderListVM vm = new OrderListVM()
                {
                    DisplayOrder = new Order(),
                    OrderList = service.GetOrderList()
                };

                ViewBag.Customers = lookupsService.GetAllCustomers();

                return View("ViewAllOrders", vm);
            }

            ViewBag.Customers = lookupsService.GetCustomers();
            ViewBag.Products = lookupsService.GetProducts();
            ViewBag.ProductCodes = lookupsService.GetCodes();
            ViewBag.ProductGrades = setupService.GetBerryGrades();
            ViewBag.BoxSizes = lookupsService.GetBoxSizes();
            ViewBag.BagSizes = lookupsService.GetBagSizes();

            if (ModelState.IsValid)
            {
                var itemInDb = service.GetOrderItem(orderItem.OrderItemsID);

                if (DbItemDifferent(itemInDb, orderItem))
                {
                    if (service.EditItem(orderItem, User.Identity.Name))
                    {
                        ViewBag.SuccessMsg = $"#{orderItem.OrderItemsID} ({orderItem.Product}) from Order #{orderItem.OrderNo} has been successfully edited!";
                        return View(service.GetOrderItem(orderItem.OrderItemsID));
                    }
                }
            }

            return View(orderItem);
        }

        private bool DbOrderDifferent(Order orderInDb, Order editedOrder)
        {
            return (
                orderInDb.CustomerID != editedOrder.CustomerID ||
                orderInDb.ProductionDate != editedOrder.ProductionDate ||
                orderInDb.BestBeforeDate != editedOrder.BestBeforeDate ||
                orderInDb.Notes != editedOrder.Notes
            );
        }

        private bool DbItemDifferent(OrderItem itemInDb, OrderItem editedItem)
        {
            return (
                itemInDb.ProductID != editedItem.ProductID ||
                itemInDb.ProductCode != editedItem.ProductCode ||
                itemInDb.ProductGrade != editedItem.ProductGrade ||
                itemInDb.BoxSize != editedItem.BoxSize ||
                itemInDb.BagSize != editedItem.BagSize ||
                itemInDb.CasesPerPallet != editedItem.CasesPerPallet ||
                itemInDb.TotalCassesQty != editedItem.TotalCassesQty ||
                itemInDb.CustomerItemCode != editedItem.CustomerItemCode ||
                itemInDb.CustomerMaterialDescription != editedItem.CustomerMaterialDescription
            );
        }

        [HttpPut]
        public JsonResult FlipCompleted(string orderNo)
        {
            if (service.FlipCompleted(orderNo))
            {
                var _order = service.GetOrderDetails(orderNo);
                return Json(_order);
            }

            var errorResponse = new
            {
                Success = false,
                Message = "Failed to update order status."
            };

            Response.StatusCode = 500;
            return Json(errorResponse, JsonRequestBehavior.AllowGet);


        }

        public ActionResult FlipItemCompleted(string orderNo, int orderItemsID)
        {
            var item = service.GetOrderItem(orderItemsID);

            if (service.DoesOrderExist(orderNo) == 0)
            {
                OrderListVM vm = new OrderListVM()
                {
                    DisplayOrder = new Order(),
                    OrderList = service.GetOrderList()
                };

                ViewBag.Customers = lookupsService.GetAllCustomers();

                return View("ViewAllOrders", vm);
            }

            if (item != null)
            {
                service.FlipItemCompleted(orderItemsID, item.ItemCompleted.ToUpper());
            }

            ViewBag.Customers = lookupsService.GetCustomers();
            return View("OrderEditDetails", service.GetOrderDetails(orderNo));
        }

        public ActionResult ViewAllOrderBins()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ViewAllOrderBins(string orderNo)
        {
            if (string.IsNullOrEmpty(orderNo) || string.IsNullOrWhiteSpace(orderNo))
            {
                ViewBag.Msg = "Order Number is required!";
                return View();
            }
            if (orderNo.Length >= 50)
            {
                ViewBag.Msg = "Order Number cannot be longer than 50 characters!";
                return View();
            }
            TempData["OrderNo"] = orderNo;
            return RedirectToAction("DisplayAllOrderBins", new { orderNo });
        }

        public ActionResult DisplayAllOrderBins(string orderNo)
        {
            if (orderNo == null)
            {
                if (!TempData.ContainsKey("OrderNo"))
                    return View("ViewAllOrderBins");

                orderNo = TempData["OrderNo"].ToString();
            }

            ViewBag.OrderNo = orderNo;
            return View(service.GetAllOrderBins(orderNo));
        }
        
        public ActionResult CreateNewOrder()
        {
            ViewBag.Customers = lookupsService.GetCustomers();
            ViewBag.Products = lookupsService.GetProducts();
            ViewBag.ProductCodes = lookupsService.GetCodes();
            ViewBag.ProductGrades = setupService.GetBerryGrades();
            ViewBag.BoxSizes = lookupsService.GetBoxSizes();
            ViewBag.BagSizes = lookupsService.GetBagSizes();
            string count = service.GetOrderCountForDay().ToString().PadLeft(3, '0');
            string orderNo = $"E{GetJulianDate()}{count}";

            Console.WriteLine(orderNo);
            ViewBag.OrderNo = orderNo;

            Model.ViewModel vm = new Model.ViewModel
            {
                Order = new Order(),
                OrderItem = new OrderItem()
            };

            return View(vm);
        }

        [HttpPost]
        public ActionResult CreateNewOrder(Order order, OrderItem orderItem, int? BestBeforeDate)
        {
            ViewBag.Customers = lookupsService.GetCustomers();
            ViewBag.Products = lookupsService.GetProducts();
            ViewBag.ProductCodes = lookupsService.GetCodes();
            ViewBag.ProductGrades = setupService.GetBerryGrades();
            ViewBag.BoxSizes = lookupsService.GetBoxSizes();
            ViewBag.BagSizes = lookupsService.GetBagSizes();
            ViewBag.OrderNo = order.OrderNo;



            Model.ViewModel vm = new Model.ViewModel
            {
                Order = order,
                OrderItem = orderItem
            };

            if (!BestBeforeDate.HasValue || BestBeforeDate.Value < 1)
            {
                ViewBag.Msg = "Best Before date cannot be less than 1 and needs to be an integer";
                return View(vm);
            }

            if (service.DoesOrderExist(order.OrderNo) > 0)
            {
                ViewBag.Msg = "Order Number already exists! Try refreshing the page, please contact your systems administrator if the error persists.";
                return View(vm);
            }

            if (ModelState.IsValid)
            {

                order.BestBeforeDate = order.ProductionDate.AddYears(BestBeforeDate.Value);
                order.CreatedDate = DateTime.Now;

                string count = service.GetOrderCountForDay().ToString().PadLeft(3, '0');

                string ProdName = service.GetProdName(orderItem.ProductID);

                //order.OrderBatch = $"{GetNewFinishedLotCode(ViewBag.Products[1].EnglishTitle)}{count}";
                order.OrderBatch = $"{GetNewFinishedLotCode(ProdName)}{count}";
                order.SemiLotCode = $"{GetNewSemiFinishedLotCode()}{count}";

                orderItem.OrderNo = order.OrderNo;
                orderItem.OrderBatch = order.OrderBatch;
                orderItem.ItemCompleted = "N";
                orderItem.CreatedDate = DateTime.Now;

                vm.Order = order;
                vm.OrderItem = orderItem;

                if (!service.CreateNewOrder(order, orderItem))
                {
                    ViewBag.Msg = $"There was a problem saving Order #{order.OrderNo}! Please try again or contact your systems administrator.";
                    return View(vm);
                }

                return RedirectToAction("OrderEditDetails", new { orderNo = order.OrderNo });
            }

            return View(vm);
        }

        public ActionResult AddNewItem(string orderNo, string orderBatch)
        {
            ViewBag.OrderNo = orderNo;
            ViewBag.OrderBatch = orderBatch;
            ViewBag.Products = lookupsService.GetProducts();
            ViewBag.ProductCodes = lookupsService.GetCodes();
            ViewBag.BoxSizes = lookupsService.GetBoxSizes();
            ViewBag.BagSizes = lookupsService.GetBagSizes();
            ViewBag.ProductGrades = setupService.GetBerryGrades();

            return View(new OrderItem());
        }

        [HttpPost]
        public ActionResult AddNewItem(OrderItem item)
        {
            ViewBag.OrderNo = item.OrderNo;
            ViewBag.OrderBatch = item.OrderBatch;
            ViewBag.Products = lookupsService.GetProducts();
            ViewBag.BoxSizes = lookupsService.GetBoxSizes();
            ViewBag.BagSizes = lookupsService.GetBagSizes();
            ViewBag.ProductCodes = lookupsService.GetCodes();
            ViewBag.ProductGrades = setupService.GetBerryGrades();

            if (ModelState.IsValid)
            {
                item.ItemCompleted = "N";
                item.CreatedDate = DateTime.Now;

                if (!service.AddNewItem(item))
                {
                    ViewBag.Msg = $"There was a problem saving this item.. Please try again or contact your systems administrator.";
                    return View(item);
                }

                return RedirectToAction("OrderEditDetails", new { orderNo = item.OrderNo });
            }

            return View(item);
        }

        private ReportViewer GenerateOrderItemsReport(string orderNo, List<OrderItem> orderItems)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\OrderItemsReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("OrderItemsList", orderItems));

            ReportParameter genDateTime = new ReportParameter("genDateTime", DateTime.Now.ToString("dddd, MMMM dd, yyyy"));
            ReportParameter orderNumber = new ReportParameter("orderNumber", orderNo);

            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(orderNumber);

            return reportViewer;
        }

        private ReportViewer GenerateProduction30PoundReport(List<OrderProduction> orders)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\OrderProductionReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("OrderProductionInfo", orders));

            return reportViewer;
        }

        public static string GetJulianDate()
        {
            string day = DateTime.Now.DayOfYear.ToString();

            return $"{DateTime.Now.ToString("yy")}{day.PadLeft(3, '0')}";
        }

        public static string GetNewFinishedLotCode(string ProdName)
        {
            string year = DateTime.Now.Year.ToString();
            string day = DateTime.Now.DayOfYear.ToString();
            string y = year.Substring(year.Length - 1);
            string jday = day.PadLeft(3, '0');
            string ProdCode = "";

            ProdName = ProdName.ToUpper();
            switch (true)
            {
                case true when ProdName.Contains("BLUE"):
                    ProdCode = "BL";
                    break;
                case true when ProdName.Contains("CRANBERR"):
                    ProdCode = "CR";
                    break;
                case true when ProdName.Contains("CULTIVATED BLUE"):
                    ProdCode = "CB";
                    break;
                case true when ProdName.Contains("STRAW"):
                    ProdCode = "ST";
                    break;
                case true when ProdName.Contains("ORRANGE"):
                    ProdCode = "OR";
                    break;
                case true when ProdName.Contains("BANANA"):
                    ProdCode = "BA";
                    break;
                default:
                    ProdCode = "ER";
                    break;
            }
            return $"{y}{jday}{ProdCode}";
        }

        public static string GetNewSemiFinishedLotCode()
        {
            string year = DateTime.Now.Year.ToString();
            string day = DateTime.Now.DayOfYear.ToString();
            string y = year.Substring(year.Length - 1);
            string jday = day.PadLeft(3, '0');

            return $"{y}{jday}{"LS"}";
        }

        public ActionResult EditItem(int orderItemID)
        {
            return View(service.GetOrderItem(orderItemID));
        }

        public ActionResult DeleteOrder(string orderNo)
        {
            service.DeleteOrder(orderNo, User.Identity.Name);

            return RedirectToAction("ViewAllOrders");
        }

        public ActionResult DeleteItem(string OrderNo, string ProdCodeID)
        {
            service.DeleteOrderItem(OrderNo, ProdCodeID, User.Identity.Name);

            ViewBag.Customers = lookupsService.GetCustomers();
            return View("OrderEditDetails", service.GetOrderDetails(OrderNo));
        }

        [HttpGet]
        public JsonResult GetSelectionsByProductCode(int prodCodeID)
        {
            var selectionDTO = service.GetProductCodeSelectionDTO(prodCodeID);

            return Json(selectionDTO, JsonRequestBehavior.AllowGet);
        }
    }
}