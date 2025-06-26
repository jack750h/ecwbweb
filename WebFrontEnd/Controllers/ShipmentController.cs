using Microsoft.Reporting.WebForms;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [AllUsersAuthorize]
    public class ShipmentController : Controller
    {
        private readonly ShipmentService service = new ShipmentService();
        private readonly LookupsService lookupsService = new LookupsService();

        public ActionResult Index()
        {
            return View(service.GetTrailerNumbers());
        }

        public ActionResult ShipmentDetails(string trailerNumber)
        {
            List<Shipment> info = service.GetShipmentInformation(trailerNumber);
            ViewBag.TrailerNumber = trailerNumber;
            ViewBag.Count = info.Count();
            ViewBag.ReportViewer = GenerateOutgoingReport(info);

            return View();
        }

        public ActionResult AddItemToShipment(string trailerNumber)
        {
            ViewBag.TrailerNumber = trailerNumber;

            return View();
        }

        [HttpPost]
        public ActionResult AddItemToShipment(string scan, string trailerNumber)
        {
            ViewBag.TrailerNumber = trailerNumber;

            if (string.IsNullOrEmpty(scan) || string.IsNullOrWhiteSpace(scan) || scan.Length != 8 && scan.Length != 10)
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

            if (!service.AddItemToShipment(scan, info.TrailerNumber, info.BolNumber))
            {
                ViewBag.Msg = "There was a problem adding that item, please check your connection and try again or contact you systems administrator.";
                return View();
            }

            return RedirectToAction("AddItemToShipment", new { trailerNumber });
        }

        public ActionResult CreateShipment()
        {
            ViewBag.Customers = lookupsService.GetCustomers();

            return View(new Shipment());
        }

        [HttpPost]
        public ActionResult CreateShipment(Shipment info)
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

        public ActionResult QueueForReprint(string trailerNumber)
        {
            service.QueueForReprint(trailerNumber);

            return RedirectToAction("ShipmentDetails", new { trailerNumber });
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
    }
}