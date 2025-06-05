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
    public class ByProductController : Controller
    {
        private readonly ProductionService service = new ProductionService();
        private readonly LookupsService lookupsService = new LookupsService();
        private List<string> years = new List<string>
        {
            "2024", "2023", "2022", "2021"
        };

        public ActionResult ByProducts()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<ProductionTracker> productionTrackerInfo = service.GetByProductInfo();
                ViewBag.Count = productionTrackerInfo.Count;
                ViewBag.ReportViewer = GenerateByProductReport(productionTrackerInfo);
                return View("ByProductReport", productionTrackerInfo);
            }
        }

        public ActionResult ByProductLotNumber()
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
        public ActionResult ByProductLotNumber(string lotNumber)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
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
                return RedirectToAction("ByProductByLotNumber", new { lotNumber });
            }
        }

        public ActionResult ByProductByLotNumber(string lotNumber)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.LotNumber = lotNumber;
                List<ProductionTracker> productionTrackerInfo = service.GetByProductInfoByLotNumber(lotNumber);
                ViewBag.Count = productionTrackerInfo.Count;
                ViewBag.ReportViewer = GenerateByProductReport(productionTrackerInfo);
                return View("ByProductReport", productionTrackerInfo);
            }
        }

        public ActionResult DeleteProductionTrackerInfo(List<int> productionIDs, 
            string lotNumber)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                service.DeleteProductionTrackerInfo(productionIDs,
                    (string)Session["Username"],
                    IpAddressHelper.NormalizeToIPv4(Request.UserHostAddress));

                return RedirectToAction("ByProductReport", new { lotNumber });
            }
        }

        public ActionResult ByProductDateTime()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.StartDate = DateTime.Today.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.EndDate = DateTime.Today.AddHours(23).AddMinutes(59).ToString("yyyy-MM-ddTHH:mm");

                return View();
            }
        }

        [HttpPost]
        public ActionResult ByProductDateTime(string startDate, string endDate)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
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
                return RedirectToAction("ByProductByDates", new { startDate = startDateConv, endDate = endDateConv });
            }
        }

        public ActionResult ByProductByDates(DateTime startDate, DateTime endDate)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<ProductionTracker> productionTrackerInfo = service.GetByProductInfoByDates(startDate, endDate);
                ViewBag.Count = productionTrackerInfo.Count;
                ViewBag.ReportViewer = GenerateByProductReport(productionTrackerInfo);
                return View("ByProductReport");
            }
        }

        public ActionResult ByProductBinNo()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ByProductBinNo(string binNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(binNo))
                {
                    ViewBag.Msg = "Bin Number is required.";
                    return View();
                }
                return RedirectToAction("ByProductByBinNo", new { binNo });
            }
        }

        public ActionResult ByProductByBinNo(string binNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                try
                {
                    List<ProductionTracker> productionInfo = service.GetByProductInfoByBin(binNo);
                    ViewBag.Count = productionInfo.Count;
                    ViewBag.ReportViewer = GenerateByProductReport(productionInfo);
                    return View("ByProductReport");
                }
                catch (SqlException ex)
                {
                    ViewBag.Msg = "No production record with that Bin Number was found.";
                    return View("ByProductBinNo");
                }
            }
        }

        public ActionResult ByProductDateTimeProductCode()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Codes = lookupsService.GetCodesForBP();
                return View();
            }
        }

        [HttpPost]
        public ActionResult ByProductDateTimeProductCode(string startDate, string endDate, string productCode)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Codes = lookupsService.GetCodesForBP();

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

                return RedirectToAction("ByProductByDateTimeProductCode", new { startDate = startDateConv, endDate = endDateConv, productCode });
            }
        }

        public ActionResult ByProductByDateTimeProductCode(DateTime startDate, DateTime endDate, string productCode)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<ProductionTracker> productionTrackerInfo = service.GetByProductInfoByDatesAndCode(startDate, endDate, productCode);
                ViewBag.Count = productionTrackerInfo.Count;
                ViewBag.ReportViewer = GenerateByProductReport(productionTrackerInfo);
                return View("ByProductReport");
            }
        }

        public ActionResult ByProductProductCode()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Codes = lookupsService.GetCodesForBP();
                return View();
            }
        }

        [HttpPost]
        public ActionResult ByProductProductCode(string productCode)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return RedirectToAction("ByProductByProductCode", new { productCode });
            }
        }

        public ActionResult ByProductByProductCode(string productCode)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<ProductionTracker> productionTrackerInfo = service.GetByProductCode(productCode);
                ViewBag.Count = productionTrackerInfo.Count;
                ViewBag.ReportViewer = GenerateByProductReport(productionTrackerInfo);
                return View("ByProductReport");
            }
        }

        public ActionResult GetByProductSeasonTotals()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Totals = service.GetByProductTotals(DateTime.Now.Year.ToString());
                ViewBag.Shipped = service.GetByProductShipped(DateTime.Now.Year.ToString());
                ViewBag.Available = service.GetByProductAvailable(DateTime.Now.Year.ToString());
                ViewBag.Years = years;

                return View(service.GetByProductSeasonTotals(DateTime.Now.Year.ToString()));
            }
        }

        [HttpPost]
        public ActionResult GetByProductSeasonTotals(string year)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Totals = service.GetByProductTotals(year);
                ViewBag.Shipped = service.GetByProductShipped(year);
                ViewBag.Available = service.GetByProductAvailable(year);
                ViewBag.Years = years;

                return View(service.GetByProductSeasonTotals(year));
            }
        }

        public ActionResult ByProductReport()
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

        private ReportViewer GenerateByProductReport(List<ProductionTracker> productionTrackerInfo)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ProductionTrackerReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProductionTrackerInfo", productionTrackerInfo));

            return reportViewer;
        }
    }
}