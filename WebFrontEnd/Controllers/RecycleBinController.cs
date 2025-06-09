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

        #region Bins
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
        #endregion

        #region Palletes
        public ActionResult RestorePallets()
        {
            if (Session["Username"] != null)
            {
                List<Production30Pound> production30PoundInfo = service.GetDeletedProduction30PoundPallets();
                ViewBag.Count = production30PoundInfo.Count;
                ViewBag.ReportViewer = GenerateProduction30PoundReportRestore(production30PoundInfo);
                return View(production30PoundInfo);
            }
                return RedirectToAction("Index", "Login");
        }

        public ActionResult RestorePalletConfirm(int id)
        {
            if (Session["Username"] != null)
            {
                List<Production30Pound> production30PoundInfo = service.GetDeletedProduction30PoundPalletByID(id);
                ViewBag.Count = production30PoundInfo.Count;
                ViewBag.ReportViewer = GeneratePalletReport(production30PoundInfo);
                ViewBag.ID = id;
                return View(production30PoundInfo);
            }
                return RedirectToAction("Index", "Login");
        }

        [HttpPost]
        public ActionResult RestorePallet(int id)
        {
            try
            {
                service.RestorePallet(
                        id,
                        (string)Session["Username"],
                        IpAddressHelper.NormalizeToIPv4(Request.UserHostAddress)
                    );

                TempData["Success"] = "Pallet restored successfully.";
                return RedirectToAction("RestorePallets");
            }
            catch (Exception ex)
            {
                ViewBag.ID = id;
                TempData["Error"] = "There was a problem restoring the pallet, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.WriteLine(ex.Message);
                return RedirectToAction("RestorePalleteConfirm", new { id });
            }
        }
        #endregion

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
        private ReportViewer GenerateProduction30PoundReportRestore(List<Production30Pound> production30PoundInfo)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\Production30PoundReportRestore.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("Production30PoundInfo", production30PoundInfo));

            return reportViewer;
        }

        private ReportViewer GeneratePalletReport(List<Production30Pound> production30PoundInfo)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\Production30PoundPalleteReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("Production30PoundInfo", production30PoundInfo));

            return reportViewer;
        }
        #endregion
    }
}