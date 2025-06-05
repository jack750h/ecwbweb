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

namespace WebFrontEnd.Controllers
{
    public class RecycleBinController : Controller
    {
        private readonly RecycleBinService service = new RecycleBinService();
 
        public ActionResult Index()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<ProductionTracker> productionTrackerInfo = service.GetDeletedProductionTrackerInfo();
                ViewBag.Count = productionTrackerInfo.Count;
                ViewBag.ReportViewer = GenerateProductionTrackerReport(productionTrackerInfo);
                return View(productionTrackerInfo);
            }
        }

        [HttpPost]
        public ActionResult RestoreProductionTrackerInfo(List<int> productionIDs)
        {
            if (productionIDs != null && productionIDs.Any())
            {
                service.RestoreProductionTrackerInfo(
                        productionIDs,
                        (string)Session["Username"],
                        IpAddressHelper.NormalizeToIPv4(Request.UserHostAddress)
                    );

                string actionText = productionIDs.Count == 1
                ? $"Bin restored successfully."
                : $"Bins restored successfully.";

                TempData["Success"] = actionText;
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Msg = "Please select at least one bin to restore.";

            }

            List<ProductionTracker> productionTrackerInfo = service.GetDeletedProductionTrackerInfo();
            ViewBag.Count = productionTrackerInfo.Count;
            ViewBag.ReportViewer = GenerateProductionTrackerReport(productionTrackerInfo);
            return View("Index", productionTrackerInfo);
        }

        private ReportViewer GenerateProductionTrackerReport(List<ProductionTracker> productionTrackerInfo)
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