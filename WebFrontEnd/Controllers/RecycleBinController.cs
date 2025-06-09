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

        public ActionResult RestoreBins()
        {
            if (Session["Username"] != null)
            {
                List<ProductionTracker> productionTrackerInfo = service.GetDeletedProductionBins();
                ViewBag.Count = productionTrackerInfo.Count;
                ViewBag.ReportViewer = GenerateProductionTrackerReportRestore(productionTrackerInfo);
                return View(productionTrackerInfo);
            }
                return RedirectToAction("Index", "Login");
        }
        public ActionResult RestoreBinConfirm(int prodID)
        {
            if (Session["Username"] != null)
            {
                List<ProductionTracker> productionTrackerInfo = service.GetDeletedProductionBinByProdID(prodID);
                ViewBag.Count = productionTrackerInfo.Count;
                ViewBag.ReportViewer = GenerateBinReport(productionTrackerInfo);
                ViewBag.ProdID = prodID;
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
                return RedirectToAction("RestoreBins");
            }
            catch (Exception ex)
            {
                ViewBag.ProdID = prodID;
                TempData["Error"] = "There was a problem restoring the bin, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.WriteLine(ex.Message);

                return RedirectToAction("RestoreBinConfirm", new { prodID });
            }
        }

        public ActionResult RestorePalletes()
        {
            if (Session["Username"] != null)
            {
                List<Production30Pound> production30PoundInfo = service.GetDeletedProduction30PoundPalletes();
                ViewBag.Count = production30PoundInfo.Count;
                ViewBag.ReportViewer = GenerateProduction30PoundReportToRestore(production30PoundInfo);
                return View(production30PoundInfo);
            }
                return RedirectToAction("Index", "Login");
        }

        /*public ActionResult RestorePalleteConfirm(int id)
        {
            if (Session["Username"] != null)
            {
                List<Production30Pound> production30PoundInfo = service.GetProduction30PoundInfoByID(id);
                ViewBag.Count = production30PoundInfo.Count;
                ViewBag.ReportViewer = GenerateProduction30PoundReportToRestore(production30PoundInfo);
                return View(production30PoundInfo);
            }
                return RedirectToAction("Index", "Login");
        }*/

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

        #region Generate Reports
        private ReportViewer GenerateProductionTrackerReportRestore(List<ProductionTracker> productionTrackerInfo)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ProductionTrackerReportRestore.rdlc";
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
        private ReportViewer GenerateProduction30PoundReportToRestore(List<Production30Pound> production30PoundInfo)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\Production30PoundReportToRestore.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("Production30PoundInfo", production30PoundInfo));

            return reportViewer;
        }
        #endregion
    }
}