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
        private readonly ProductionService serviceP = new ProductionService();
        private readonly Production30PoundService serviceP30 = new Production30PoundService();

        public ActionResult RestoreBin()
        {
            if (Session["Username"] != null)
            {
                List<ProductionTracker> productionTrackerInfo = service.GetDeletedProductionBins();
                ViewBag.Count = productionTrackerInfo.Count;
                ViewBag.ReportViewer = GenerateProductionTrackerReport(productionTrackerInfo);
                return View(productionTrackerInfo);
            }
                return RedirectToAction("Index", "Login");
        }
        public ActionResult RestoreBinDisplay(int id)
        {
            if (Session["Username"] != null)
            {
                List<ProductionTracker> productionTrackerInfo = serviceP.GetProductionTrackerInfoByProdID(id);
                ViewBag.Count = productionTrackerInfo.Count;
                ViewBag.ReportViewer = GenerateProductionTrackerReport(productionTrackerInfo);
                return View(productionTrackerInfo);
            }
                return RedirectToAction("Index", "Login");
        }

        [HttpPost]
        public ActionResult RestoreBin(int prodID)
        {
            try
            {
                service.RestoreBin(
                        prodID,
                        (string)Session["Username"],
                        IpAddressHelper.NormalizeToIPv4(Request.UserHostAddress)
                    );

                TempData["Success"] = "Bin restored successfully.";
                return RedirectToAction("RestoreBin");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Bin not restored.";
                return RedirectToAction("RestoreBinDisplay", new { prodID });
            }
        }

        public ActionResult RestorePallete()
        {
            if (Session["Username"] != null)
            {
                List<Production30Pound> production30PoundInfo = service.GetDeletedProduction30PoundPalletes();
                ViewBag.Count = production30PoundInfo.Count;
                ViewBag.ReportViewer = GenerateProduction30PoundReport(production30PoundInfo);
                return View(production30PoundInfo);
            }
                return RedirectToAction("Index", "Login");
        }

        public ActionResult RestorePalleteDisplay(int id)
        {
            if (Session["Username"] != null)
            {
                List<Production30Pound> production30PoundInfo = serviceP30.GetProduction30PoundInfoByID(id);
                ViewBag.Count = production30PoundInfo.Count;
                ViewBag.ReportViewer = GenerateProduction30PoundReport(production30PoundInfo);
                return View(production30PoundInfo);
            }
                return RedirectToAction("Index", "Login");
        }
        [HttpPost]
        public ActionResult RestorePallete(int id)
        {
            try
            {
                service.RestorePallete(
                        id,
                        (string)Session["Username"],
                        IpAddressHelper.NormalizeToIPv4(Request.UserHostAddress)
                    );

                TempData["Success"] = "Pallete restored successfully.";
                return RedirectToAction("RestorePallete");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Pallete not restored.";
                return RedirectToAction("RestorePalleteDisplay", new { id });
            }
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
        private ReportViewer GenerateProduction30PoundReport(List<Production30Pound> production30PoundInfo)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\Production30PoundReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("Production30PoundInfo", production30PoundInfo));

            return reportViewer;
        }
    }
}