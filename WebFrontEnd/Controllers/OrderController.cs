using Microsoft.Reporting.WebForms;
using Model;
using Model.DTO;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebFrontEnd.Models;

namespace WebFrontEnd.Controllers
{
    public class OrderController : Controller
    {
        private readonly OrderService service = new OrderService();
        private readonly SetupService setupService = new SetupService();
        private readonly LookupsService lookupsService = new LookupsService();

        public ActionResult OrderManagement()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View();
            }
        }

        public ActionResult OrderProduction()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<OrderProduction> orders = service.GetOrderProductionReport();
                ViewBag.Count = orders.Count;
                ViewBag.ReportViewer = GenerateProduction30PoundReport(orders);
                return View("OrderProductionReport");
            }
        }

        public ActionResult OrderProductionReport()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View();
            }
        }

        public ActionResult ViewAllOrders(string? orderNoQuery, int? customerIDQuery, string? completedQuery)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                var orders = service.GetOrderList();

                if (!string.IsNullOrWhiteSpace(orderNoQuery))
                {
                    orders = orders.Where(order => order.OrderNo == orderNoQuery).ToList();
                }

                if (customerIDQuery != null)
                {
                    orders = orders.Where(order => order.CustomerID == customerIDQuery).ToList();
                }

                if (!string.IsNullOrWhiteSpace(completedQuery))
                {
                    orders = orders.Where(order => order.OrderCompleted == (completedQuery == "Y")).ToList();
                }

                if (orders.Count == 1 && !string.IsNullOrWhiteSpace(orderNoQuery))
                {
                    return RedirectToAction("OrderEditDetails", new { orderNo = orderNoQuery });
                }

                OrderListVM vm = new OrderListVM()
                {
                    OrderNoQuery = orderNoQuery,
                    CustomerIDQuery = customerIDQuery,
                    CompletedQuery = completedQuery,

                    DisplayOrder = new Order(),
                    OrderList = orders,
                };

                ViewBag.Customers = lookupsService.GetAllCustomers();

                return View(vm);
            }
        }

        public ActionResult OrderEditDetails(string orderNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Customers = lookupsService.GetCustomers();
                return View(service.GetOrderDetails(orderNo));
            }
        }

        [HttpPost]
        public ActionResult OrderEditDetails(Order order)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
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
                        order.BestBeforeDate = order.ProductionDate.Value.AddYears(2);

                        if (service.EditOrder(order, Session["Username"].ToString()))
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
        }

        public ActionResult ItemEditDetails(string orderNo, int orderItemsID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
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
        }

        [HttpPost]
        public ActionResult ItemEditDetails(OrderItem orderItem)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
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
                        if (service.EditItem(orderItem, Session["Username"].ToString()))
                        {
                            ViewBag.SuccessMsg = $"#{orderItem.OrderItemsID} ({orderItem.Product}) from Order #{orderItem.OrderNo} has been successfully edited!";
                            return View(service.GetOrderItem(orderItem.OrderItemsID));
                        }
                    }
                }

                return View(orderItem);
            }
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

        public ActionResult FlipCompleted(string orderNo, string? orderNoQuery, int? customerIDQuery, string? completedQuery)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                service.FlipCompleted(orderNo);

                OrderListVM vm = new OrderListVM()
                {
                    DisplayOrder = new Order(),
                    OrderList = service.GetOrderList()
                };

                ViewBag.Customers = lookupsService.GetAllCustomers();

                return Redirect(Url.RouteUrl(new { action = "ViewAllOrders", orderNoQuery, customerIDQuery, completedQuery }) + "#row-" + orderNo);
            }
        }

        public ActionResult FlipItemCompleted(string orderNo, int orderItemsID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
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
        }

        public ActionResult ViewAllOrderBins()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult ViewAllOrderBins(string orderNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if(string.IsNullOrEmpty(orderNo) || string.IsNullOrWhiteSpace(orderNo))
                {
                    ViewBag.Msg = "Order Number is required!";
                    return View();
                }
                if(orderNo.Length >= 50)
                {
                    ViewBag.Msg = "Order Number cannot be longer than 50 characters!";
                    return View();
                }
                TempData["OrderNo"] = orderNo;
                return RedirectToAction("DisplayAllOrderBins", new { orderNo });
            }
        }

        public ActionResult DisplayAllOrderBins(string orderNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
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
        }
        
        public ActionResult CreateNewOrder()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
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
        }

        [HttpPost]
        public ActionResult CreateNewOrder(Order order, OrderItem orderItem)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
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

                if(service.DoesOrderExist(order.OrderNo) > 0)
                {
                    ViewBag.Msg = "Order Number already exists! Try refreshing the page, please contact your systems administrator if the error persists.";
                    return View(vm);
                }

                if (ModelState.IsValid)
                {
                    order.BestBeforeDate = order.ProductionDate.Value.AddYears(2);
                    order.CreatedDate = DateTime.Now;

                    string count = service.GetOrderCountForDay().ToString().PadLeft(3, '0');

                    order.OrderBatch = $"{GetNewFinishedLotCode(ViewBag.Products[1].EnglishTitle)}{count}";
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
        }

        public ActionResult AddNewItem(string orderNo, string orderBatch)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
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
        }

        [HttpPost]
        public ActionResult AddNewItem(OrderItem item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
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
                    ProdCode = "BL";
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

            
            //Semi-Finished lot code – 2066LS001 (2) = year (066) = Julian date (LS) =Laser Sorted (001) = sequence

            string year = DateTime.Now.Year.ToString();
            string day = DateTime.Now.DayOfYear.ToString();
            string y = year.Substring(year.Length - 1);
            string jday = day.PadLeft(3, '0');

            return $"{y}{jday}{"LS"}";
        }

        //public ActionResult SelectBoxBag(string Prod)
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("Index", "Login");
        //    }
        //    else
        //    {

        //        String[] spearator = { "?" };

        //        // using the method
        //        String[] strlist = Prod.Split(spearator, StringSplitOptions.RemoveEmptyEntries);
        //        int i = 0;
        //        string strProd = "";
        //        string strProdCode = "";
        //        string strOrder = "";
        //        string strOrderBatch = "";


        //        foreach (String s in strlist)
        //        {
        //            i++;
        //            if (i == 1)
        //            {
        //                strProd = s;
        //            }
        //            if (i == 2)
        //            {
        //                strProdCode = s;
        //            }
        //            if (i == 3)
        //            {
        //                strOrder = s;
        //            }
        //            if (i == 4)
        //            {
        //                strOrderBatch = s;
        //            }
        //            if (i > 4)
        //            {
        //                break;
        //            }
        //        }

        //        ViewBag.Prod = strProd;
        //        ViewBag.ProdCode = strProdCode;

        //        //ViewBag.Box = lookupsService.GetBoxFromProdCodeName(strProdCode);
        //        //ViewBag.Bag = lookupsService.GetBagFromProdCodeName(strProdCode);

        //        ViewBag.OrderNo = strOrder;
        //        ViewBag.OrderBatch = strOrderBatch;
        //        ViewBag.Products = lookupsService.GetProductsFromProdCodeName(strProdCode);
        //        ViewBag.ProductCodes = lookupsService.GetCodesFromProdCodeName(strProdCode);
        //        ViewBag.BoxSizes = lookupsService.GetBoxSizesFromProdCodeName(strProdCode);
        //        ViewBag.BagSizes = lookupsService.GetBagSizesFromProdCodeName(strProdCode);
        //        ViewBag.ProductGrades = setupService.GetBerryGrades();

        //        return View("AddNewItem", new OrderItem());

        //        //return View("AddNewItem");
        //    }
        //}


        //public ActionResult SelectBoxBag2(string Prod)
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("Index", "Login");
        //    }
        //    else
        //    {

        //        String[] spearator = { "?" };

        //        // using the method
        //        String[] strlist = Prod.Split(spearator, StringSplitOptions.RemoveEmptyEntries);
        //        int i = 0;
        //        string strProd = "";
        //        string strProdCode = "";
        //        string strOrder = "";
        //        string strCustomerID = "";
        //        string strProdDate = "";

        //        foreach (String s in strlist)
        //        {
        //            i++;
        //            if (i == 1)
        //            {
        //                strProd = s;
        //            }
        //            if (i == 2)
        //            {
        //                strProdCode = s;
        //            }
        //            if (i == 3)
        //            {
        //                strOrder = s;
        //            }
        //            if (i == 4)
        //            {
        //                strCustomerID = s;
        //            }
        //            if (i == 5)
        //            {
        //                strProdDate = s;
        //            }
        //            if (i > 5)
        //            {
        //                break;
        //            }
        //        }

        //        ViewBag.Prod = strProd;
        //        ViewBag.ProdCode = strProdCode;



        //        //ViewBag.OrderNo = strOrder;
        //        //ViewBag.OrderBatch = strOrderBatch;
        //        //ViewBag.Products = lookupsService.GetProductsFromProdCodeName(strProdCode);
        //        //ViewBag.ProductCodes = lookupsService.GetCodesFromProdCodeName(strProdCode);
        //        //ViewBag.BoxSizes = lookupsService.GetBoxSizesFromProdCodeName(strProdCode);
        //        //ViewBag.BagSizes = lookupsService.GetBagSizesFromProdCodeName(strProdCode);
        //        //ViewBag.ProductGrades = setupService.GetBerryGrades();

        //        //return View("AddNewItem", new OrderItem());

        //        ViewBag.Customers = lookupsService.GetCustomersByCustomerID(strCustomerID);
        //        ViewBag.Products = lookupsService.GetProductsFromProdCodeName(strProdCode);
        //        ViewBag.ProductCodes = lookupsService.GetCodesFromProdCodeName(strProdCode);
        //        ViewBag.ProductGrades = setupService.GetBerryGrades();
        //        ViewBag.BoxSizes = lookupsService.GetBoxSizesFromProdCodeName(strProdCode);
        //        ViewBag.BagSizes = lookupsService.GetBagSizesFromProdCodeName(strProdCode);
        //        //ViewBag.ProdDate = DateTime.Parse(strProdDate);
        //        ViewBag.ProdDate = strProdDate;
        //        ViewBag.OrderNo = strOrder;

        //        Model.ViewModel vm = new Model.ViewModel
        //        {
        //            Order = new Order(),
        //         OrderItem = new OrderItem()
        //        };

        //        return View("CreateNewOrder", vm);
        //    }

        //}

        public ActionResult EditItem(int orderItemID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                //ViewBag.CustomerID = CustomerID;

                
                return View(service.GetOrderItem(orderItemID));
            }
        }

        public ActionResult DeleteOrder(string orderNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                service.DeleteOrder(orderNo, Session["Username"].ToString());

                OrderListVM vm = new OrderListVM()
                {
                    DisplayOrder = new Order(),
                    OrderList = service.GetOrderList()
                };

                ViewBag.Customers = lookupsService.GetAllCustomers();

                return View("ViewAllOrders", vm);
            }
        }

        public ActionResult DeleteItem(string OrderNo, string ProdCodeID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                service.DeleteOrderItem(OrderNo, ProdCodeID, Session["Username"].ToString());

                ViewBag.Customers = lookupsService.GetCustomers();
                return View("OrderEditDetails", service.GetOrderDetails(OrderNo));
            }
        }

        [HttpGet]
        public JsonResult GetSelectionsByProductCode(int prodCodeID)
        {
            if (Session["Username"] == null)
            {
                return null;
            }

            var selectionDTO = service.GetProductCodeSelectionDTO(prodCodeID);

            return Json(selectionDTO, JsonRequestBehavior.AllowGet);
        }
    }
}