using Microsoft.Reporting.WebForms;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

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

        public ActionResult ViewAllOrders()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetAllOrdersAndItems());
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

                if (ModelState.IsValid)
                {
                    //Customer customer = lookupsService.GetCustomersByCustomerID(order.CustomerID.ToString())[0]; i don't remember what i was doing with this
                    if (service.EditOrder(order))
                    {
                        ViewBag.SuccessMsg = $"Order #{order.OrderNo} has been successfully edited!";

                        ViewBag.Customers = lookupsService.GetCustomers();
                        return View(service.GetOrderDetails(order.OrderNo));
                    }
                }

                ViewBag.Customers = lookupsService.GetCustomers();
                var orderWithItems = service.GetOrderDetails(order.OrderNo);

                order.OrderItems = orderWithItems.OrderItems;
                return View(order);
            }
        }

        public ActionResult ItemEditDetails(string orderNo, string prodCodeID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (service.DoesOrderExist(orderNo) == 0)
                {
                    return View("ViewAllOrders", service.GetAllOrdersAndItems());
                }

                ViewBag.Products = lookupsService.GetProducts();
                ViewBag.ProductCodes = lookupsService.GetCodes();

                var item = service.GetOrderItem(orderNo, prodCodeID);

                if (item != null)
                {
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
                    return View("ViewAllOrders", service.GetAllOrdersAndItems());
                }

                if (ModelState.IsValid)
                {
                    // update here

                    ViewBag.Products = lookupsService.GetProducts();
                    ViewBag.ProductCodes = lookupsService.GetCodes();

                    ViewBag.SuccessMsg = $"#{orderItem.OrderItemsID} ({orderItem.Product}) from Order #{orderItem.OrderNo} has been successfully edited!";

                    return View(service.GetOrderItem(orderItem.OrderNo, orderItem.ProductCode.ToString()));
                }
                else
                {
                    ViewBag.Products = lookupsService.GetProducts();
                    ViewBag.ProductCodes = lookupsService.GetCodes();

                    return View(service.GetOrderItem(orderItem.OrderNo, orderItem.ProductCode.ToString()));
                }
            }
        }

        public ActionResult FlipCompleted(string orderNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                service.FlipCompleted(orderNo);
                return View("ViewAllOrders", service.GetAllOrdersAndItems());
            }
        }

        public ActionResult FlipItemCompleted(string orderNo, string prodCodeID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                var item = service.GetOrderItem(orderNo, prodCodeID);

                if (service.DoesOrderExist(orderNo) == 0)
                {
                    return View("ViewAllOrders", service.GetAllOrdersAndItems());
                }

                if (item != null)
                {
                    service.FlipItemCompleted(orderNo, prodCodeID, item.ItemCompleted.ToUpper());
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
                return View(service.GetAllOrderBins(orderNo));
            }
        }

        public ActionResult OrderCustomer()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Customer = lookupsService.GetAllCustomers();
                return View();
            }
        }

        [HttpPost]
        public ActionResult OrderCustomer(string customerID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(customerID) || string.IsNullOrWhiteSpace(customerID) || customerID.Length > 5)
                {
                    ViewBag.Msg = "Customer ID is required and cannot be more than 20 characters.";
                    return View();
                }

                return View("ViewAllOrders", service.GetOrderAndItemForCustomer(customerID));
            }
        }

        public ActionResult OrderCompleted()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.YesAndNo = lookupsService.GetYesAndNo();
                return View();
            }
        }

        [HttpPost]
        public ActionResult OrderCompleted(string yesAndNoID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (yesAndNoID != "0" && yesAndNoID != "1")
                {
                    ViewBag.Msg = "Completed option is not valid";
                    return View();
                }

                return View("ViewAllOrders", service.GetOrderAndItemForCompletedOrNot(yesAndNoID));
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

                ViewModel vm = new ViewModel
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



                ViewModel vm = new ViewModel
                {
                    Order = order,
                    OrderItem = orderItem
                };

                if(service.DoesOrderExist(order.OrderNo) > 0)
                {
                    ViewBag.Msg = "Order Number already exists! Try refreshing the page, please contact your systems administrator if the error persists.";
                    return View(vm);
                }
                /*if (string.IsNullOrEmpty(order.OrderBatch) || string.IsNullOrWhiteSpace(order.OrderBatch))
                {
                    ViewBag.Msg = "Finished Lot Code is required!";
                    return View(vm);
                }
                if (order.OrderBatch.Length > 50)
                {
                    ViewBag.Msg = "Finished Lot Code cannot be longer than 50 characters!";
                    return View(vm);
                }
                if (string.IsNullOrEmpty(order.SemiLotCode) || string.IsNullOrWhiteSpace(order.SemiLotCode))
                {
                    ViewBag.Msg = "Semi-Finished Lot Code is required!";
                    return View(vm);
                }
                if (order.SemiLotCode.Length > 50)
                {
                    ViewBag.Msg = "Semi-Finished Lot Code cannot be longer than 50 characters!";
                    return View(vm);
                }*/
                //if (order.CustomerID <= 0)
                //{
                //    ViewBag.Msg = "Customer is required!";
                //    return View(vm);
                //}
                //if (!order.ProductionDate.HasValue)
                //{
                //    ViewBag.Msg = "Production Date is required!";
                //    return View(vm);
                //}

                //if(orderItem.ProductID <= 0)
                //{
                //    ViewBag.Msg = "Product is required!";
                //    return View(vm);
                //}
                //if(orderItem.ProductCode <= 0)
                //{
                //    ViewBag.Msg = "Product Code is required!";
                //    return View(vm);
                //}
                //int id = lookupsService.GetProductIDForCode(orderItem.ProductCode);
                //if(orderItem.ProductID != id)
                //{
                //    ViewBag.Msg = "Please select a proper Product Code for the selected Product!";
                //    return View(vm);
                //}
                //if(orderItem.CasesPerPallet <= 0 || orderItem.CasesPerPallet > orderItem.TotalCassesQty)
                //{
                //    ViewBag.Msg = "Cases Per Pallet cannot be 0 or more than Total Cases Quantity";
                //    return View(vm);
                //}
                //if(orderItem.TotalCassesQty <= 0 || orderItem.TotalCassesQty < orderItem.CasesPerPallet)
                //{
                //    ViewBag.Msg = "Total Cases Quantity cannot be 0 or less than Cases Per Pallet";
                //    return View(vm);
                //}
                //if(orderItem.ProductGrade <= 0)
                //{
                //    ViewBag.Msg = "Product Grade is required.";
                //    return View(vm);
                //}

                if (ModelState.IsValid)
                {
                    order.BestBeforeDate = order.ProductionDate.Value.AddYears(2);
                    order.OrderCompleted = "N";
                    order.CreatedDate = DateTime.Now;

                    if (string.IsNullOrEmpty(order.Notes) || string.IsNullOrWhiteSpace(order.Notes))
                        order.Notes = "";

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
                        ViewBag.Msg = "There was a problem saving that Order! Please try again or contact your systems administrator!";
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

                if (item.ProductID <= 0)
                {
                    ViewBag.Msg = "Product is required!";
                    return View(item);
                }
                if (item.ProductCode <= 0)
                {
                    ViewBag.Msg = "Product Code is required!";
                    return View(item);
                }
                int id = lookupsService.GetProductIDForCode(item.ProductCode);
                if (item.ProductID != id)
                {
                    ViewBag.Msg = "Please select a proper Product Code for the selected Product!";
                    return View(item);
                }
                if (item.CasesPerPallet <= 0 || item.CasesPerPallet > item.TotalCassesQty)
                {
                    ViewBag.Msg = "Cases Per Pallet cannot be 0 or more than Total Cases Quantity";
                    return View(item);
                }
                if (item.TotalCassesQty <= 0 || item.TotalCassesQty < item.CasesPerPallet)
                {
                    ViewBag.Msg = "Total Cases Quantity cannot be 0 or less than Cases Per Pallet";
                    return View(item);
                }
                if (item.ProductGrade <= 0)
                {
                    ViewBag.Msg = "Product Grade is required.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.CustomerItemCode) || string.IsNullOrWhiteSpace(item.CustomerItemCode))
                {
                    ViewBag.Msg = "Customer Item Code is required!";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.CustomerMaterialDescription) || string.IsNullOrWhiteSpace(item.CustomerMaterialDescription))
                {
                    ViewBag.Msg = "Customer Material Description is required!";
                    return View(item);
                }

                item.ItemCompleted = "N";
                item.CreatedDate = DateTime.Now;

                if (!service.AddNewItem(item))
                {
                    ViewBag.Msg = "There was a problem saving that Order Item! Please try again or contact your systems administrator!";
                    return View(item);
                }

                return RedirectToAction("OrderEditDetails", new { orderNo = item.OrderNo });
            }
        }

        public ActionResult SearchByOrderNumber()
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
        public ActionResult SearchByOrderNumber(string orderNo)
        {
            if(Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if(string.IsNullOrEmpty(orderNo) || string.IsNullOrWhiteSpace(orderNo) || orderNo.Length > 20)
                {
                    ViewBag.Msg = "Order Number is required and cannot be more than 20 characters.";
                    return View();
                }

                return View("ViewAllOrders", service.GetOrderAndItem(orderNo));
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
            //JulianCalendar calendar = new JulianCalendar();
            //var today = DateTime.Today;
            //var dateInJulian = calendar.ToDateTime(today.Year, today.Month, today.Day, today.Hour, today.Minute, today.Second, today.Millisecond);

            //return string.Format("{0}{1}", dateInJulian.ToString("yy"), dateInJulian.DayOfYear);

            string day = DateTime.Now.DayOfYear.ToString();

            return $"{DateTime.Now.ToString("yy")}{day.PadLeft(3, '0')}";
        }

        public static string GetNewFinishedLotCode(string ProdName)
        {
            //Finished lot code - 2066BL001 (2) = year (066) = Julian date (BL) =Blueberry (001) = sequence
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

        public ActionResult SelectBoxBag(string Prod)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {

                String[] spearator = { "?" };

                // using the method
                String[] strlist = Prod.Split(spearator, StringSplitOptions.RemoveEmptyEntries);
                int i = 0;
                string strProd = "";
                string strProdCode = "";
                string strOrder = "";
                string strOrderBatch = "";


                foreach (String s in strlist)
                {
                    i++;
                    if (i == 1)
                    {
                        strProd = s;
                    }
                    if (i == 2)
                    {
                        strProdCode = s;
                    }
                    if (i == 3)
                    {
                        strOrder = s;
                    }
                    if (i == 4)
                    {
                        strOrderBatch = s;
                    }
                    if (i > 4)
                    {
                        break;
                    }
                }

                ViewBag.Prod = strProd;
                ViewBag.ProdCode = strProdCode;

                //ViewBag.Box = lookupsService.GetBoxFromProdCodeName(strProdCode);
                //ViewBag.Bag = lookupsService.GetBagFromProdCodeName(strProdCode);

                ViewBag.OrderNo = strOrder;
                ViewBag.OrderBatch = strOrderBatch;
                ViewBag.Products = lookupsService.GetProductsFromProdCodeName(strProdCode);
                ViewBag.ProductCodes = lookupsService.GetCodesFromProdCodeName(strProdCode);
                ViewBag.BoxSizes = lookupsService.GetBoxSizesFromProdCodeName(strProdCode);
                ViewBag.BagSizes = lookupsService.GetBagSizesFromProdCodeName(strProdCode);
                ViewBag.ProductGrades = setupService.GetBerryGrades();

                return View("AddNewItem", new OrderItem());

                //return View("AddNewItem");
            }
        }


        public ActionResult SelectBoxBag2(string Prod)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {

                String[] spearator = { "?" };

                // using the method
                String[] strlist = Prod.Split(spearator, StringSplitOptions.RemoveEmptyEntries);
                int i = 0;
                string strProd = "";
                string strProdCode = "";
                string strOrder = "";
                string strCustomerID = "";
                string strProdDate = "";

                foreach (String s in strlist)
                {
                    i++;
                    if (i == 1)
                    {
                        strProd = s;
                    }
                    if (i == 2)
                    {
                        strProdCode = s;
                    }
                    if (i == 3)
                    {
                        strOrder = s;
                    }
                    if (i == 4)
                    {
                        strCustomerID = s;
                    }
                    if (i == 5)
                    {
                        strProdDate = s;
                    }
                    if (i > 5)
                    {
                        break;
                    }
                }

                ViewBag.Prod = strProd;
                ViewBag.ProdCode = strProdCode;



                //ViewBag.OrderNo = strOrder;
                //ViewBag.OrderBatch = strOrderBatch;
                //ViewBag.Products = lookupsService.GetProductsFromProdCodeName(strProdCode);
                //ViewBag.ProductCodes = lookupsService.GetCodesFromProdCodeName(strProdCode);
                //ViewBag.BoxSizes = lookupsService.GetBoxSizesFromProdCodeName(strProdCode);
                //ViewBag.BagSizes = lookupsService.GetBagSizesFromProdCodeName(strProdCode);
                //ViewBag.ProductGrades = setupService.GetBerryGrades();

                //return View("AddNewItem", new OrderItem());

                ViewBag.Customers = lookupsService.GetCustomersByCustomerID(strCustomerID);
                ViewBag.Products = lookupsService.GetProductsFromProdCodeName(strProdCode);
                ViewBag.ProductCodes = lookupsService.GetCodesFromProdCodeName(strProdCode);
                ViewBag.ProductGrades = setupService.GetBerryGrades();
                ViewBag.BoxSizes = lookupsService.GetBoxSizesFromProdCodeName(strProdCode);
                ViewBag.BagSizes = lookupsService.GetBagSizesFromProdCodeName(strProdCode);
                //ViewBag.ProdDate = DateTime.Parse(strProdDate);
                ViewBag.ProdDate = strProdDate;
                ViewBag.OrderNo = strOrder;

                ViewModel vm = new ViewModel
                {
                    Order = new Order(),
                 OrderItem = new OrderItem()
                };

                return View("CreateNewOrder", vm);
            }

        }

        public ActionResult EditItem(string OrderNo, string ProdCodeID )
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                //ViewBag.CustomerID = CustomerID;

                
                return View(service.GetOrderItem(OrderNo, ProdCodeID));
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

                return View("ViewAllOrders", service.GetAllOrdersAndItems());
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

    }
}