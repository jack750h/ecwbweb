using Microsoft.Reporting.WebForms;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [AllUsersAuthorize]
    public class ReceivingController : Controller
    {
        private readonly ReceivingService service = new ReceivingService();
        private readonly LookupsService lookupsService = new LookupsService();
        private List<string> years = new List<string>
        {
            "2023", "2022", "2021"
        };

        public ActionResult DeleteReceivingRecord(string serialNo)
        {
            service.DeleteReceivingRecord(serialNo, User.Identity.Name);

            return RedirectToAction("ReceivingScale");
        }

        public ActionResult ReceivingScale()
        {
            List<ReceivingScale> receivingScaleInfo = service.GetReceivingScaleInfo();
            ViewBag.Count = receivingScaleInfo.Count;
            ViewBag.ReportViewer = GenerateReceivingScaleReport(receivingScaleInfo);
            return View("ReceivingScaleReport");
        }

        public ActionResult ReceivingScaleSupplier()
        {
            ViewBag.Suppliers = lookupsService.GetAllSuppliers();
            return View();
        }

        [HttpPost]
        public ActionResult ReceivingScaleSupplier(int supplierID)
        {
            if (supplierID < 0)
            {
                ViewBag.Msg = "You must select a valid supplier";
                return View();
            }
            return RedirectToAction("ReceivingScaleBySupplier", new { supplierID });
        }

        public ActionResult ReceivingScaleBySupplier(int supplierID)
        {
            List<ReceivingScale> receivingScaleInfo = service.GetReceivingScaleInfoBySupplier(supplierID);
            ViewBag.Count = receivingScaleInfo.Count;
            ViewBag.ReportViewer = GenerateReceivingScaleReport(receivingScaleInfo);
            return View("ReceivingScaleReport");
        }

        public ActionResult ReceivingScaleLotNumber()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ReceivingScaleLotNumber(string lotNumber)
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
            return RedirectToAction("ReceivingScaleByLotNumber", new { lotNumber });
        }

        public ActionResult DeleteSerialConfirm(string id, string lotNo)
        {

            service.DeleteReceivingRecord(id, User.Identity.Name);
            if (string.IsNullOrEmpty(lotNo))
            {
                ViewBag.Msg = "Lot Number is required.";
                return View();
            }
            if (lotNo.Length > 10)
            {
                ViewBag.Msg = "Lot Number is invalid.";
                return View();
            }
            return RedirectToAction("ReceivingScaleByLotNumber", new { lotNumber = lotNo });
        }

        public ActionResult ReceivingScaleEditLot()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ReceivingScaleEditLot(string lotNumber)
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


            return RedirectToAction("ReceivingScaleEditLotPage", new { lotNumber });
        }

        public ActionResult ReceivingScaleEditLotPage(string lotNumber)
        {
            ViewBag.Supplier = lookupsService.GetAllSuppliers();
            ViewBag.Carrier = lookupsService.GetAllCarriers();
            ViewBag.LotNo = lotNumber;
            return View(service.GetReceivingScaleLotByLotNumber(lotNumber));
        }

        [HttpPost]
        public ActionResult ReceivingScaleEditLotPage(ReceivingScale info, int pSupplierID, int pCarrierID)
        {
            if (!service.EditLot(info, pSupplierID, pCarrierID))
            {
                ViewBag.Msg = "There was a problem editting this new Lot, please check your connection and try again or contact your system administrator.";
                return View(info);
            }

            return RedirectToAction("ReceivingScale");
        }

        public ActionResult ReceivingScaleByLotNumber(string lotNumber)
        {
            List<ReceivingScale> receivingScaleInfo = service.GetReceivingScaleInfoByLotNumber(lotNumber);
            ViewBag.Count = receivingScaleInfo.Count;
            ViewBag.ReportViewer = GenerateReceivingScaleReport(receivingScaleInfo);
            return View("ReceivingScaleReport");
        }

        public ActionResult ReceivingScaleDateTime()
        {
            ViewBag.StartDate = DateTime.Today.ToString("yyyy-MM-ddTHH:mm");
            ViewBag.EndDate = DateTime.Today.AddHours(23).AddMinutes(59).ToString("yyyy-MM-ddTHH:mm");

            return View();
        }

        [HttpPost]
        public ActionResult ReceivingScaleDateTime(string startDate, string endDate)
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
            return RedirectToAction("ReceivingScaleByDates", new { startDate = startDateConv, endDate = endDateConv });
        }

        public ActionResult ReceivingScaleByDates(DateTime startDate, DateTime endDate)
        {
            List<ReceivingScale> receivingScaleInfo = service.GetReceivingScaleInfoByDates(startDate, endDate);
            ViewBag.Count = receivingScaleInfo.Count;
            ViewBag.ReportViewer = GenerateReceivingScaleReport(receivingScaleInfo);
            return View("ReceivingScaleReport");
        }

        public ActionResult ReceivingScaleReport()
        {
            return View();
        }

        public ActionResult GetReceivingScaleSeasonTotals()
        {
            ViewBag.Years = years;

            return View(service.GetReceivingScaleSeasonTotals(DateTime.Now.Year.ToString()));
        }

        [HttpPost]
        public ActionResult GetReceivingScaleSeasonTotals(string year)
        {
            ViewBag.Years = years;

            return View(service.GetReceivingScaleSeasonTotals(year));
        }

        private ReportViewer GenerateReceivingScaleReport(List<ReceivingScale> receivingScaleInfo)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ReceivingScaleReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ReceivingScaleInfo", receivingScaleInfo));
            reportViewer.LocalReport.EnableHyperlinks = true;

            return reportViewer;
        }
    }
}