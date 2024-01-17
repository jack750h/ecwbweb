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

        public ActionResult ViewQF26BReport()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Count = 0;
                return View();
            }
        }

        [HttpPost]
        public ActionResult ViewQF26BReport(string lotNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<QF26BReport> info = service.GetQF26BReport(lotNo);
                ViewBag.Years = years;
                ViewBag.Count = info.Count();
                ViewBag.ReportViewer = GenerateQF26BReport(info);

                return View();
            }
        }

        private ReportViewer GenerateQF26BReport(List<QF26BReport> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            //List<QF26BReport> info = new List<QF26BReport>();

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\Frm_QF26B.rdlc";


            ReportParameter[] pParam = new ReportParameter[19];

            pParam[0] = new ReportParameter("pDate", info[0].strDt.ToString("MM/dd/yyy"));
            pParam[1] = new ReportParameter("pCarrier", info[0].strCarrier);
            pParam[2] = new ReportParameter("pSupplier", info[0].strSupplier);
            pParam[3] = new ReportParameter("pProduct", info[0].strProduct);
            pParam[4] = new ReportParameter("pIsVehiculeSealed", info[0].strIsVehiculeSealed);
            pParam[5] = new ReportParameter("pIsSealIsLTL", info[0].strIsSealIsLTL);
            pParam[6] = new ReportParameter("pIsSealNoMatchDoc", info[0].strIsSealNoMatchDoc);
            pParam[7] = new ReportParameter("pIsDriverInfoRequired", info[0].strIsDriverInfoRequired);
            pParam[8] = new ReportParameter("pIsOrderMatchBOL", info[0].strIsOrderMatchBOL);
            pParam[9] = new ReportParameter("pIsDamageOdourFree", info[0].strIsDamageOdourFree);
            pParam[10] = new ReportParameter("pIsBCPAllergenFree", info[0].strIsBCPAllergenFree);
            pParam[11] = new ReportParameter("pIsProductClean", info[0].strIsProductClean);
            pParam[12] = new ReportParameter("pIsCFIAApproved", info[0].strIsCFIAApproved);
            pParam[13] = new ReportParameter("pTemperature", info[0].strTemperature);
            pParam[14] = new ReportParameter("pIsShipmentAcceptable", info[0].strIsShipmentAcceptable);
            pParam[15] = new ReportParameter("pLotNo", info[0].strLotNo);
            pParam[16] = new ReportParameter("pSealNo", info[0].strSealNo);
            pParam[17] = new ReportParameter("pReceiverName", info[0].strReceiver);
            pParam[18] = new ReportParameter("pTime", info[0].strDt.ToString("hh:mm tt"));

            reportViewer.LocalReport.SetParameters(pParam);

            //reportViewer.LocalReport.SetParameters(pDate, pCarrier, pSupplier, pProduct, pIsVehiculeSealed, pIsSealIsLTL, pIsSealNoMatchDoc, pIsDriverInfoRequired,
            //                    pIsOrderMatchBOL, pIsDamageOdourFree, pIsBCPAllergenFree, pIsProductClean, pIsCFIAApproved, pTemperature, pIsShipmentAcceptable, pLotNo, pSealNo, pReceiverName, pTime);

            return reportViewer;
        }

    }
}