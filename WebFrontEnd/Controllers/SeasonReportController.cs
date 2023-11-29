using Microsoft.Reporting.WebForms;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class SeasonReportController : Controller
    {
        private readonly SeasonReportService service = new SeasonReportService();
        private List<string> years = new List<string>
        {
            "2023", "2022", "2021"
        };

        public ActionResult Index()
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

        public ActionResult ViewSeasonReceivingReport()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<SeasonReceivingReport> info = service.GetSeasonReceivingReport(DateTime.Now.Year.ToString());
                ViewBag.Years = years;
                ViewBag.Count = info.Count();
                ViewBag.ReportViewer = GenerateReceivingReport(info);

                return View();
            }
        }

        [HttpPost]
        public ActionResult ViewSeasonReceivingReport(string year)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<SeasonReceivingReport> info = service.GetSeasonReceivingReport(year);
                ViewBag.Years = years;
                ViewBag.Count = info.Count();
                ViewBag.ReportViewer = GenerateReceivingReport(info);

                return View();
            }
        }

        public ActionResult ViewSeasonGrowersReport()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<SeasonGrowerReport> info = service.GetGrowerReport(DateTime.Now.Year.ToString());
                List<SeasonGrowersTotal> totalInfo = service.GetGrowerReceptionTotals(DateTime.Now.Year.ToString());
                ViewBag.Years = years;
                ViewBag.Count = info.Count();
                ViewBag.ReportViewer = GenerateGrowersReport(info, totalInfo);

                return View();
            }
        }

        [HttpPost]
        public ActionResult ViewSeasonGrowersReport(string year)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<SeasonGrowerReport> info = service.GetGrowerReport(year);
                List<SeasonGrowersTotal> totalInfo = service.GetGrowerReceptionTotals(year);
                ViewBag.Years = years;
                ViewBag.Count = info.Count();
                ViewBag.ReportViewer = GenerateGrowersReport(info, totalInfo);

                return View();
            }
        }

        public ActionResult ViewSeasonProductionReport()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<SeasonProductionReport> info = service.GetSeasonProductionReport(DateTime.Now.Year.ToString());
                ViewBag.Years = years;
                ViewBag.Count = info.Count();
                ViewBag.ReportViewer = GenerateProductionReport(info);

                return View();
            }
        }

        [HttpPost]
        public ActionResult ViewSeasonProductionReport(string year)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<SeasonProductionReport> info = service.GetSeasonProductionReport(year);
                ViewBag.Years = years;
                ViewBag.Count = info.Count();
                ViewBag.ReportViewer = GenerateProductionReport(info);

                return View();
            }
        }

        public ActionResult ViewSeasonShipmentReport()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<SeasonShipmentInfo> info = service.GetSeasonShipmentInfo(DateTime.Now.Year.ToString());
                ViewBag.Years = years;
                ViewBag.Count = info.Count();
                ViewBag.ReportViewer = GenerateShipmentReport(info);

                return View();
            }
        }

        [HttpPost]
        public ActionResult ViewSeasonShipmentReport(string year)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<SeasonShipmentInfo> info = service.GetSeasonShipmentInfo(year);
                ViewBag.Years = years;
                ViewBag.Count = info.Count();
                ViewBag.ReportViewer = GenerateShipmentReport(info);

                return View();
            }
        }

        private ReportViewer GenerateReceivingReport(List<SeasonReceivingReport> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\SeasonReceivingReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ReceivingInfo", info));

            return reportViewer;
        }

        private ReportViewer GenerateShipmentReport(List<SeasonShipmentInfo> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\SeasonShipmentReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ShipmentInfo", info));

            return reportViewer;
        }

        private ReportViewer GenerateProductionReport(List<SeasonProductionReport> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\SeasonProductionReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProductionInfo", info));

            return reportViewer;
        }

        private ReportViewer GenerateGrowersReport(List<SeasonGrowerReport> info, List<SeasonGrowersTotal> totalInfo)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\SeasonGrowersReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("GrowersInfo", info));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("GrowersTotal", totalInfo));

            return reportViewer;
        }
    }
}