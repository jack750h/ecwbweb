using Microsoft.Reporting.WebForms;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class ShipmentController : Controller
    {
        private readonly ShipmentService service = new ShipmentService();
        private readonly LookupsService lookupsService = new LookupsService();

        public ActionResult Index()
        {
            if(Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {
                return View(service.GetTrailerNumbers());
            }
        }

        public ActionResult ShipmentDetails(string trailerNumber)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {
                List<Shipment> info = service.GetShipmentInformation(trailerNumber);
                ViewBag.TrailerNumber = trailerNumber;
                ViewBag.Count = info.Count();
                ViewBag.ReportViewer = GenerateOutgoingReport(info);

                return View();
            }
        }

        public ActionResult AddItemToShipment(string trailerNumber)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {
                ViewBag.TrailerNumber = trailerNumber;

                return View();
            }
        }

        [HttpPost]
        public ActionResult AddItemToShipment(string scan, string trailerNumber)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {
                ViewBag.TrailerNumber = trailerNumber;

                if(string.IsNullOrEmpty(scan) || string.IsNullOrWhiteSpace(scan) || scan.Length != 8 && scan.Length != 10)
                {
                    ViewBag.Msg = "Scan is required and must be either 8 or 10 characters in length.";
                    return View();
                }
                if (service.GetScanCount(scan) > 0)
                {
                    ViewBag.Msg = "That Bin or Pallet number has already been scanned.";
                    return View();
                }
                if (service.ValidateScan(scan) == 0)
                {
                    ViewBag.Msg = "That Bin or Pallet number does not exist or has been deleted.";
                    return View();
                }

                Shipment info = service.GetShipmentDetails(trailerNumber);

                if(!service.AddItemToShipment(scan, info.TrailerNumber, info.BolNumber))
                {
                    ViewBag.Msg = "There was a problem adding that item, please check your connection and try again or contact you systems administrator.";
                    return View();
                }

                return RedirectToAction("AddItemToShipment", new { trailerNumber });
            }
        }

        public ActionResult CreateShipment()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {
                ViewBag.Customers = lookupsService.GetCustomers();

                return View(new Shipment());
            }
        }

        [HttpPost]
        public ActionResult CreateShipment(Shipment info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {
                ViewBag.Customers = lookupsService.GetCustomers();

                if (string.IsNullOrEmpty(info.TrailerNumber) || string.IsNullOrWhiteSpace(info.TrailerNumber))
                {
                    ViewBag.Msg = "Trailer Number is required.";
                    return View(info);
                }
                if (info.CustomerID <= 0)
                {
                    ViewBag.Msg = "Customer is required.";
                    return View(info);
                }
                if (!decimal.TryParse(info.ContainerTareWeight.ToString(), out decimal _))
                {
                    ViewBag.Msg = "Container Tare weight must be a number.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.SealNumber) || string.IsNullOrWhiteSpace(info.SealNumber))
                {
                    ViewBag.Msg = "Seal Number is required.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.TemperatureMonitorNumber) || string.IsNullOrWhiteSpace(info.TemperatureMonitorNumber))
                {
                    ViewBag.Msg = "Temperature Monitor Number is required.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.BolNumber) || string.IsNullOrWhiteSpace(info.BolNumber))
                {
                    ViewBag.Msg = "BOL Number is required.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.Scan) || string.IsNullOrWhiteSpace(info.Scan) || (info.Scan.Length != 8 && info.Scan.Length != 10))
                {
                    ViewBag.Msg = "Scan is required.";
                    return View(info);
                }
                if (service.GetScanCount(info.Scan) > 0)
                {
                    ViewBag.Msg = "That Bin or Pallet number has already been scanned.";
                    return View(info);
                }
                if (service.ValidateScan(info.Scan) == 0)
                {
                    ViewBag.Msg = "That Bin or Pallet number does not exist or has been deleted.";
                    return View(info);
                }
                try
                {
                    if (!service.CreateShipment(info))
                    {
                        ViewBag.Msg = "There was a problem saving that Shipment, please try again or contact your system administrator.";
                        return View(info);
                    }
                }
                catch (SqlException ex)
                {
                    ViewBag.Msg = "That trailer number already exists, please try another.";
                    return View(info);
                }

                return RedirectToAction("ShipmentDetails", new { trailerNumber = info.TrailerNumber });
            }
        }

        public ActionResult QueueForReprint(string trailerNumber)
        {
            if(Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {
                service.QueueForReprint(trailerNumber);

                return RedirectToAction("ShipmentDetails", new { trailerNumber });
            }
        }

        private ReportViewer GenerateOutgoingReport(List<Shipment> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\Shipment.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ShipmentInfo", info));

            return reportViewer;
        }

        //#region OldCode
        //public ActionResult Shipping()
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("CheckPermission", "Login");
        //    }
        //    else
        //    {
        //        ViewBag.Trailers = service.GetTrailerNumbers();
        //        return View();
        //    }
        //}

        //[HttpPost]
        //public ActionResult Shipping(int transNo)
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("CheckPermission", "Login");
        //    }
        //    else
        //    {
        //        ViewBag.Trailers = service.GetTrailerNumbers();

        //        if (transNo <= 0)
        //        {
        //            ViewBag.Msg = "Please select a valid trailer";
        //            return View();
        //        }

        //        string trailerNo = service.GetTrailerNo(transNo);

        //        if (string.IsNullOrEmpty(trailerNo) || string.IsNullOrWhiteSpace(trailerNo))
        //        {
        //            ViewBag.Msg = "Please select a valid trailer";
        //            return View();
        //        }

        //        int customerID = service.GetCustomerID(transNo);

        //        return RedirectToAction("ScanBinOrPalletNo", new { transNo, trailerNo, customerID });
        //    }
        //}

        //public ActionResult ScanBinOrPalletNo(int transNo, string trailerNo, int customerID)
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("CheckPermission", "Login");
        //    }
        //    else
        //    {
        //        ViewBag.Pallets = service.GetWhatsOnShipment(trailerNo);
        //        ViewBag.TransNo = transNo;
        //        ViewBag.CustomerID = customerID;
        //        ViewBag.TrailerNo = trailerNo;
        //        return View();
        //    }
        //}

        //[HttpPost]
        //public ActionResult ScanBinOrPalletNo(int transNo, string trailerNo, string scan, int customerID)
        //{
        //    ViewBag.Pallets = service.GetWhatsOnShipment(trailerNo);
        //    ViewBag.TransNo = transNo;
        //    ViewBag.CustomerID = customerID;
        //    ViewBag.TrailerNo = trailerNo;
        //    ViewBag.SMsg = "";
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("CheckPermission", "Login");
        //    }
        //    else
        //    {
        //        if (string.IsNullOrWhiteSpace(scan) || string.IsNullOrEmpty(scan))
        //        {
        //            ViewBag.Msg = "Scan cannot be empty or white space.";
        //            return View();
        //        }
        //        else
        //        {
        //            if (scan.Length == 8)
        //            {
        //                if (service.ValidateScan(scan) == 0)
        //                {
        //                    ViewBag.Msg = "Not a valid scan.";
        //                    return View();
        //                }
        //                if (service.ValidateDoubleScan(scan, transNo) != 0)
        //                {
        //                    ViewBag.Msg = "That has already been scanned.";
        //                    return View();
        //                }
        //            }
        //            else if (scan.Length == 10)
        //            {
        //                if (service.ValidatePalletScan(scan) == 0)
        //                {
        //                    ViewBag.Msg = "Not a valid scan.";
        //                    return View();
        //                }
        //                if (service.ValidateDoubleScan(scan, transNo) != 0)
        //                {
        //                    ViewBag.Msg = "That has already been scanned.";
        //                    return View();
        //                }
        //            }
        //            else
        //            {
        //                ViewBag.Msg = "Scan is invalid length.";
        //                return View();
        //            }
        //        }

        //        if (service.InsertPrintItems(customerID, transNo, trailerNo, scan))
        //        {
        //            ViewBag.Msg = "";
        //            ViewBag.SMsg = "Success!";
        //            ViewBag.Pallets = service.GetWhatsOnShipment(trailerNo);
        //            return View();
        //        }
        //        else
        //        {
        //            ViewBag.Msg = "There was a problem, please check your connection and try again.";
        //            return View();
        //        }
        //    }
        //}

        //public ActionResult DeleteShippedItem(string item)
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("CheckPermission", "Login");
        //    }
        //    else
        //    {
        //        if (string.IsNullOrEmpty(item) || string.IsNullOrWhiteSpace(item))
        //        {
        //            ViewBag.Msg = "That is not a valid pallet.";
        //            return View();
        //        }
        //        if (!service.DeleteShippedItem(item))
        //        {
        //            ViewBag.Msg = "There was a problem deleting that item, please check your connection and try again.";
        //            return View();
        //        }
        //        else
        //        {
        //            return RedirectToAction("DeleteSuccess", new { item });
        //        }
        //    }
        //}

        //public ActionResult DeleteSuccess(string item)
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("CheckPermission", "Login");
        //    }
        //    else
        //    {
        //        ViewBag.Item = item;
        //        return View();
        //    }
        //}

        //public ActionResult CreateOrder()
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("CheckPermission", "Login");
        //    }
        //    else
        //    {
        //        ViewBag.Customers = lookupsService.GetCustomers();
        //        return View();
        //    }
        //}

        //[HttpPost]
        //public ActionResult CreateOrder(Shipment order, DateTime? date)
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("CheckPermission", "Login");
        //    }
        //    else
        //    {
        //        ViewBag.Customers = lookupsService.GetCustomers();
        //        if (!date.HasValue)
        //        {
        //            ViewBag.Msg = "Date is required!";
        //            return View();
        //        }
        //        if (string.IsNullOrEmpty(order.SealNo) || string.IsNullOrWhiteSpace(order.SealNo))
        //        {
        //            ViewBag.Msg = "Seal Number is required.";
        //            return View();
        //        }
        //        if (string.IsNullOrEmpty(order.TrailerNo) || string.IsNullOrWhiteSpace(order.TrailerNo))
        //        {
        //            ViewBag.Msg = "Trailer Number is required.";
        //            return View();
        //        }
        //        if (string.IsNullOrEmpty(order.TempNo) || string.IsNullOrWhiteSpace(order.TempNo))
        //        {
        //            ViewBag.Msg = "Temperature Number is required.";
        //            return View();
        //        }
        //        if (string.IsNullOrEmpty(order.BOLNo) || string.IsNullOrWhiteSpace(order.BOLNo))
        //        {
        //            ViewBag.Msg = "BOL Number is required.";
        //            return View();
        //        }
        //        if (order.ContainerTareWeight <= 0)
        //        {
        //            ViewBag.Msg = "Container Tare Weight is required and must be a valid number.";
        //            return View();
        //        }
        //        int transNo = service.CreateOrder(order, date.Value);

        //        return RedirectToAction("ScanBinOrPalletNo", new { transNo, trailerNo = order.TrailerNo, customerID = order.CustomerID });
        //    }
        //}

        //public ActionResult OutgoingList()
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("Index", "Login");
        //    }
        //    else
        //    {
        //        ViewBag.Trailers = service.GetOutgoingTrailerNumbers();
        //        ViewBag.Orders = service.GetOutgoingOrderNumbers();
        //        return View();
        //    }
        //}

        //public ActionResult OutgoingDetails(string trailerNo)
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("Index", "Login");
        //    }
        //    else
        //    {
        //        ViewBag.TotalBox = service.GetTotalBoxCount(trailerNo);
        //        int transNo = service.GetTransNo(trailerNo);
        //        ViewBag.TransNo = transNo;
        //        ViewBag.ShippedDate = service.GetShippedDate(transNo);
        //        return View(service.GetOutgoingDetails(trailerNo));
        //    }
        //}

        //public ActionResult Reprint(int transNo)
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("Index", "Login");
        //    }
        //    else
        //    {
        //        service.QueueForReprint(transNo);
        //        return RedirectToAction("OutgoingList");
        //    }
        //}

        //public ActionResult ReprintOrder(string orderNo)
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("Index", "Login");
        //    }
        //    else
        //    {
        //        List<int> trans = service.GetOrderTransNo(orderNo);
        //        foreach (int tran in trans)
        //        {
        //            service.QueueForReprint(tran);
        //        }

        //        return RedirectToAction("OutgoingList");
        //    }
        //}

        //public ActionResult OutgoingOrderDetails(string orderNo)
        //{
        //    if (Session["Username"] == null)
        //    {
        //        return RedirectToAction("Index", "Login");
        //    }
        //    else
        //    {
        //        ViewBag.OrderNo = orderNo;
        //        return View(service.GetOutgoing30PoundData(orderNo));
        //    }
        //}
        //#endregion
    }
}