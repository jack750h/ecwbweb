using Microsoft.Reporting.WebForms;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [AllUsersAuthorize]
    public class ProductionController : Controller
    {
        private readonly ProductionService service = new ProductionService();
        private readonly LookupsService lookupsService = new LookupsService();
        private List<string> years = new List<string>
        {
            "2024", "2023", "2022", "2021"
        };

        public ActionResult ProductionTracker()
        {
            List<ProductionTracker> productionTrackerInfo = service.GetProductionTrackerInfo();
            ViewBag.Count = productionTrackerInfo.Count;
            ViewBag.ReportViewer = GenerateProductionTrackerReport(productionTrackerInfo);
            return View("ProductionTrackerReport", productionTrackerInfo);
        }

        public ActionResult ProductionTrackerBinNo()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ProductionTrackerBinNo(string binNo)
        {
            if (string.IsNullOrEmpty(binNo))
            {
                ViewBag.Msg = "Bin Number is required.";
                return View();
            }
            return RedirectToAction("ProductionTrackerByBinNo", new { binNo });
        }

        public ActionResult ProductionTrackerByBinNo(string binNo)
        {
            try
            {
                List<ProductionTracker> productionInfo = service.GetProductionTrackerInfoByBin(binNo);
                ViewBag.Count = productionInfo.Count;
                ViewBag.ReportViewer = GenerateProductionTrackerReport(productionInfo);
                return View("ProductionTrackerReport", productionInfo);
            }
            catch (SqlException ex)
            {
                ViewBag.Msg = "No production record with that Bin Number was found.";
                return View("ProductionTrackerBinNo");
            }
        }

        public ActionResult ProductionTrackerCustomer()
        {
            ViewBag.Customers = lookupsService.GetCustomers();
            return View();
        }

        [HttpPost]
        public ActionResult ProductionTrackerCustomer(int customerID)
        {
            ViewBag.Customers = lookupsService.GetCustomers();

            return RedirectToAction("ProductionTrackerByCustomer", new { customerID });
        }

        public ActionResult ProductionTrackerByCustomer(int customerID)
        {
            List<ProductionTracker> productionTrackerInfo = service.GetProductionTrackerInfoByCust(customerID);
            ViewBag.Count = productionTrackerInfo.Count;
            ViewBag.ReportViewer = GenerateProductionTrackerReport(productionTrackerInfo);
            return View("ProductionTrackerReport", productionTrackerInfo);
        }

        public ActionResult ProductionTrackerDateTime()
        {
            ViewBag.StartDate = DateTime.Today.ToString("yyyy-MM-ddTHH:mm");
            ViewBag.EndDate = DateTime.Today.AddHours(23).AddMinutes(59).ToString("yyyy-MM-ddTHH:mm");

            return View();
        }

        [HttpPost]
        public ActionResult ProductionTrackerDateTime(string startDate, string endDate)
        {
            ViewBag.StartDate = DateTime.Today.ToString("yyyy-MM-ddTHH:mm");
            ViewBag.EndDate = DateTime.Today.AddHours(23).AddMinutes(59).ToString("yyyy-MM-ddTHH:mm");

            if (string.IsNullOrEmpty(startDate) || string.IsNullOrEmpty(endDate))
            {
                ViewBag.Msg = "Both dates are required.";
                return View();
            }
            if (!DateTime.TryParse(startDate, out DateTime startDateConv))
            {
                ViewBag.Msg = "Start Date is not valid.";
                return View();
            }
            if (!DateTime.TryParse(endDate, out DateTime endDateConv))
            {
                ViewBag.Msg = "End Date is not valid.";
                return View();
            }
            if (endDateConv < startDateConv)
            {
                ViewBag.Msg = "End Date cannot be before Start Date.";
                return View();
            }
            return RedirectToAction("ProductionTrackerByDates", new { startDate = startDateConv, endDate = endDateConv });
        }

        public ActionResult ProductionTrackerByDates(DateTime startDate, DateTime endDate)
        {
            List<ProductionTracker> productionTrackerInfo = service.GetProductionTrackerInfoByDates(startDate, endDate);
            ViewBag.Count = productionTrackerInfo.Count;
            ViewBag.ReportViewer = GenerateProductionTrackerReport(productionTrackerInfo);
            return View("ProductionTrackerReport", productionTrackerInfo);
        }

        public ActionResult ProductionTrackerLotNumber()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ProductionTrackerLotNumber(string lotNumber)
        {
            if (string.IsNullOrEmpty(lotNumber))
            {
                ViewBag.Msg = "Lot Number is required.";
                return View();
            }
            if (lotNumber.Length > 10)
            {
                ViewBag.Msg = "Lot Number is invalid.";
                return View();
            }
            return RedirectToAction("ProductionTrackerByLotNumber", new { lotNumber });
        }

        public ActionResult ProductionTrackerByLotNumber(string lotNumber)
        {
            List<ProductionTracker> productionTrackerInfo = service.GetProductionTrackerInfoByLotNumber(lotNumber);
            ViewBag.Count = productionTrackerInfo.Count;
            ViewBag.ReportViewer = GenerateProductionTrackerReport(productionTrackerInfo);
            return View("ProductionTrackerReport", productionTrackerInfo);
        }

        public ActionResult ProductionTrackerReport()
        {
            return View();
        }

        public ActionResult GetProductionSeasonTotals()
        {
            ViewBag.Available = service.GetAvailable(DateTime.Now.Year.ToString());
            ViewBag.Shipped = service.GetShipped(DateTime.Now.Year.ToString());
            ViewBag.Produced = service.GetProduced(DateTime.Now.Year.ToString());
            ViewBag.Years = years;

            return View(service.GetProductionSeasonTotals(DateTime.Now.Year.ToString()));
        }

        [HttpPost]
        public ActionResult GetProductionSeasonTotals(string year)
        {
            ViewBag.Available = service.GetAvailable(year);
            ViewBag.Shipped = service.GetShipped(year);
            ViewBag.Produced = service.GetProduced(year);
            ViewBag.Years = years;

            return View(service.GetProductionSeasonTotals(year));
        }

        #region Delete Bin
        public ActionResult DeleteBinConfirm(int prodID)
        {
            List<ProductionTracker> productionTrackerInfo = service.GetProductionTrackerInfoByProdID(prodID);
            ViewBag.Count = productionTrackerInfo.Count;
            ViewBag.ReportViewer = GenerateBinReport(productionTrackerInfo);
            ViewBag.ProdID = prodID;
            return View(productionTrackerInfo);
        }

        [HttpPost]
        public ActionResult DeleteBin(int prodID)
        {
            try
            {
                service.DeleteBin(
                        prodID,
                        User.Identity.Name,
                        IpAddressHelper.NormalizeToIPv4(Request.UserHostAddress)
                    );

                TempData["Success"] = "Bin deleted successfully.";

                return RedirectToAction("ProductionTracker");
            }
            catch (Exception ex)
            {
                ViewBag.ProdID = prodID;
                TempData["Error"] = "There was a problem deleting the bin, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return RedirectToAction("DeleteBinConfirm", new { prodID });
            }
        }
        #endregion

        private ReportViewer GenerateProductionTrackerReport(List<ProductionTracker> productionTrackerInfo)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ProductionTrackerReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProductionTrackerInfo", productionTrackerInfo));

            return reportViewer;
        }
        private ReportViewer GenerateBinReport(List<ProductionTracker> productionTrackerInfo)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ProductionBinReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProductionTrackerInfo", productionTrackerInfo));

            return reportViewer;
        }
    }
}