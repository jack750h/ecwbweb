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
    public class Production30PoundController : Controller
    {
        private readonly Production30PoundService service = new Production30PoundService();
        private List<string> years = new List<string>
        {
            "2024", "2023", "2022", "2021"
        };

        public string GetIPAddress()
        {
            IPHostEntry Host = default(IPHostEntry);
            string Hostname = null;
            string ip = "";
            Hostname = System.Environment.MachineName;
            Host = Dns.GetHostEntry(Hostname);
            foreach (IPAddress IP in Host.AddressList)
            {
                if (IP.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    ip = Convert.ToString(IP);
                }
            }
            return ip;
        }

        public ActionResult EditBinNumbers(string palletNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Pallet = palletNo;
                return View(service.GetBinNumbers(palletNo));
            }
        }

        public ActionResult Production30Pound()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<Production30Pound> production30PoundInfo = service.GetProduction30PoundInfo();
                ViewBag.Count = production30PoundInfo.Count;
                ViewBag.ReportViewer = GenerateProduction30PoundReport(production30PoundInfo);
                return View("Production30PoundReport");
            }
        }

        public ActionResult DeleteBinNoo(string binNo, string pallet)
        {
            try
            {
                if (Session["Username"] == null)
                {
                    return RedirectToAction("Index", "Login");
                }
                else
                {
                    service.DeleteBinNoo(binNo, pallet, Session["Username"].ToString(), GetIPAddress());
                    return RedirectToAction("Production30PoundDetailsDisplay", new { palletNo = pallet });
                }
            }
            catch (SqlException ex)
            {
                ViewBag.Msg = "There was a SQL problem.";
                return RedirectToAction("Production30PoundDetailsDisplay", new { palletNo = pallet });
            }
        }

        public ActionResult CreateBinNo(string palletNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Pallet = palletNo;
                return View();
            }
        }

        [HttpPost]
        public ActionResult CreateBinNo(string palletNo, string scan)
        {
            try
            {
                if (Session["Username"] == null)
                {
                    return RedirectToAction("Index", "Login");
                }
                else
                {
                    ViewBag.Pallet = palletNo;
                    Production30Pound data = service.Get30PoundPalletInfo(Convert.ToInt64(palletNo));
                    if (string.IsNullOrEmpty(scan) || string.IsNullOrWhiteSpace(scan))
                    {
                        ViewBag.Msg = "Bin Number is required!";
                        return View();
                    }
                    if (service.ValidateBinHasntBeenUsed(scan) > 0)
                    {
                        ViewBag.Msg = "Bin number has been used already!";
                        return View();
                    }
                    service.AddNewBin(scan, data.PalletNo, data.OrderNo, data.BatchNo);
                    return RedirectToAction("Production30PoundDetailsDisplay", new { palletNo = palletNo });
                }
            }
            catch (SqlException err)
            {
                ViewBag.Msg = "Bin number is already in use.";
                return View();
            }
        }

        [HttpPost]
        public ActionResult PalletLookup(long PalletNumber)
        {
            try
            {
                if (Session["Username"] == null)
                {
                    return RedirectToAction("Index", "Login");
                }
                else
                {
                    ViewBag.Pallet = PalletNumber;
                    return View("PalletLookupInfo", service.GetPalletInfo(PalletNumber));
                }
            }
            catch (SqlException err)
            {
                ViewBag.Msg = "Bin number is already in use.";
                return View();
            }
        }

        public ActionResult Production30PoundDetails(string palletNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return RedirectToAction("Production30PoundDetailsDisplay", new { palletNo });
            }
        }

        public ActionResult Production30PoundDetailsDisplay(string palletNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<Bin> bins = service.GetBinNumbers(palletNo);
                ViewBag.Pallet = palletNo;
                ViewBag.Count = bins.Count;
                ViewBag.ReportViewer = GenerateBinNumberReport(bins);
                return View();
            }
        }

        public ActionResult Production30PoundBatchNumber()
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
        public ActionResult Production30PoundBatchNumber(string batchNumber)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(batchNumber))
                {
                    ViewBag.Msg = "Batch Number is required.";
                    return View();
                }
                if (batchNumber.Length > 20)
                {
                    ViewBag.Msg = "Batch Number is invalid.";
                    return View();
                }
                return RedirectToAction("Production30PoundByBatchNumber", new { batchNumber });
            }
        }

        public ActionResult Production30PoundByBatchNumber(string batchNumber)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<Production30Pound> production30PoundInfo = service.GetProduction30PoundInfoByBatchNumber(batchNumber);
                ViewBag.Count = production30PoundInfo.Count;
                ViewBag.ReportViewer = GenerateProduction30PoundReport(production30PoundInfo);
                return View("Production30PoundReport");
            }
        }

        public ActionResult Production30PoundPalletNumber()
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
        public ActionResult Production30PoundPalletNumber(string palletNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(palletNo))
                {
                    ViewBag.Msg = "Pallet Number is required.";
                    return View();
                }
                if (palletNo.Length != 10)
                {
                    ViewBag.Msg = "Pallet Number is invalid.";
                    return View();
                }
                if(!long.TryParse(palletNo, out long palletNoConv))
                {
                    ViewBag.Msg = "Pallet Number must be numeric.";
                    return View();
                }
                return RedirectToAction("Production30PoundByPalletNumber", new { palletNo = palletNoConv });
            }
        }

        public ActionResult Production30PoundByPalletNumber(long palletNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<Production30Pound> production30PoundInfo = service.GetProduction30PoundInfoByPalletNo(palletNo);
                ViewBag.Count = production30PoundInfo.Count;
                ViewBag.ReportViewer = GenerateProduction30PoundReport(production30PoundInfo);
                return View("Production30PoundReport");
            }
        }

        public ActionResult Production30PoundOrderNumber()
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
        public ActionResult Production30PoundOrderNumber(string orderNumber)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(orderNumber))
                {
                    ViewBag.Msg = "Order Number is required.";
                    return View();
                }
                if (orderNumber.Length > 20)
                {
                    ViewBag.Msg = "Order Number is invalid.";
                    return View();
                }
                return RedirectToAction("Production30PoundByOrderNumber", new { orderNumber });
            }
        }

        public ActionResult Production30PoundByOrderNumber(string orderNumber)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<Production30Pound> production30PoundInfo = service.GetProduction30PoundInfoByOrderNumber(orderNumber);
                ViewBag.Count = production30PoundInfo.Count;
                ViewBag.ReportViewer = GenerateProduction30PoundReport(production30PoundInfo);
                return View("Production30PoundReport");
            }
        }

        public ActionResult Production30PoundDateTime()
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
        public ActionResult Production30PoundDateTime(string startDate, string endDate)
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
                return RedirectToAction("Production30PoundByDates", new { startDate = startDateConv, endDate = endDateConv });
            }
        }

        public ActionResult Production30PoundByDates(DateTime startDate, DateTime endDate)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<Production30Pound> production30PoundInfo = service.GetProduction30PoundInfoByDates(startDate, endDate);
                ViewBag.Count = production30PoundInfo.Count;
                ViewBag.ReportViewer = GenerateProduction30PoundReport(production30PoundInfo);
                return View("Production30PoundReport");
            }
        }

        public ActionResult Production30PoundLotNumber()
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
        public ActionResult Production30PoundLotNumber(string lotNumber)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(lotNumber))
                {
                    ViewBag.Msg = "Bin Number is required.";
                    return View();
                }
                if (lotNumber.Length > 10)
                {
                    ViewBag.Msg = "Bin Number is invalid.";
                    return View();
                }
                return RedirectToAction("Production30PoundByLotNumber", new { lotNumber });
            }
        }

        public ActionResult Production30PoundByLotNumber(string lotNumber)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                try
                {
                    List<Production30Pound> production30PoundInfo = service.GetProduction30PoundInfoByLotNumber(lotNumber);
                    ViewBag.Count = production30PoundInfo.Count;
                    ViewBag.ReportViewer = GenerateProduction30PoundReport(production30PoundInfo);
                    return View("Production30PoundReport");
                }
                catch (SqlException ex)
                {
                    ViewBag.Msg = "No Pallet with that Bin Number was found.";
                    return View("Production30PoundLotNumber");
                }
            }
        }

        public ActionResult Production30PoundReport()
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

        public ActionResult GetProduction30PoundSeasonTotals()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Years = years;

                return View(service.GetProduction30PoundSeasonTotals(DateTime.Now.Year.ToString()));
            }
        }

        [HttpPost]
        public ActionResult GetProduction30PoundSeasonTotals(string year)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Years = years;

                return View(service.GetProduction30PoundSeasonTotals(year));
            }
        }

        public ActionResult BoxSizeList()
        {
            if(Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {
                return View(service.GetAllBoxSizes());
            }
        }

        public ActionResult DeleteBoxSize(int boxID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {
                service.DeleteBox(boxID);

                return RedirectToAction("BoxSizeList");
            }
        }

        public ActionResult CreateNewBoxSize()
        {
            if(Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult CreateNewBoxSize(Box box)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {

                if(string.IsNullOrEmpty(box.BoxName) || string.IsNullOrWhiteSpace(box.BoxName))
                {
                    ViewBag.Msg = "Box name is requried";
                    return View();
                }
                if(box.BoxName.Length > 100)
                {
                    ViewBag.Msg = "Box Name cannot be longer than 100 characters";
                    return View();
                }
                if(box.BoxWeightLB <= 0)
                {
                    ViewBag.Msg = "Weight in Lbs cannot be 0 or less than 0";
                    return View();
                }
                if (box.BoxWeightKG <= 0)
                {
                    ViewBag.Msg = "Weight in KG cannot be 0 or less than 0";
                    return View();
                }
                if(box.BoxWeightLB < box.BoxWeightKG)
                {
                    ViewBag.Msg = "Somethings not right, Lbs can't be lower than KGs";
                    return View();
                }

                if (!service.AddNewBox(box))
                {
                    ViewBag.Msg = "There was a problem saving that box, please try again or contact your systems administrator!";
                    return View();
                }

                return RedirectToAction("BoxSizeList");
            }
        }

        //___________________________________________
        public ActionResult BagSizeList()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {
                return View(service.GetAllBagSizes());
            }
        }

        public ActionResult DeleteBagSize(int bagID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {
                service.DeleteBag(bagID);

                return RedirectToAction("BagSizeList");
            }
        }

        public ActionResult CreateNewBagSize()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult CreateNewBagSize(Bag bag)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {

                if (string.IsNullOrEmpty(bag.BagName) || string.IsNullOrWhiteSpace(bag.BagName))
                {
                    ViewBag.Msg = "Bag name is requried";
                    return View();
                }
                if (bag.BagName.Length > 100)
                {
                    ViewBag.Msg = "Bag Name cannot be longer than 100 characters";
                    return View();
                }
                if (bag.BagWeightLB <= 0)
                {
                    ViewBag.Msg = "Weight in Lbs cannot be 0 or less than 0";
                    return View();
                }
                if (bag.BagWeightKG <= 0)
                {
                    ViewBag.Msg = "Weight in KG cannot be 0 or less than 0";
                    return View();
                }
                if (bag.BagWeightLB < bag.BagWeightKG)
                {
                    ViewBag.Msg = "Somethings not right, Lbs can't be lower than KGs";
                    return View();
                }

                if (!service.AddNewBag(bag))
                {
                    ViewBag.Msg = "There was a problem saving that bag, please try again or contact your systems administrator!";
                    return View();
                }

                return RedirectToAction("BagSizeList");
            }
        }

        #region Delete Pallete
        public ActionResult DeletePalleteConfirm(int id)
        {
            if (Session["Username"] != null)
            {
                List<Production30Pound> production30PoundInfo = 
                    service.GetProduction30PoundInfoByID(id);
                ViewBag.Count = production30PoundInfo.Count;
                ViewBag.ReportViewer = GeneratePalleteReport(production30PoundInfo);
                ViewBag.ID = id;
                return View(production30PoundInfo);
            }

            return RedirectToAction("Index", "Login");
        }

        [HttpPost]
        public ActionResult DeletePallete(int id)
        {
            try
            {
                if (Session["Username"] != null)
                {
                    service.DeletePallete(
                        id,
                        (string)Session["Username"],
                        IpAddressHelper.NormalizeToIPv4(Request.UserHostAddress)
                    );

                    TempData["Success"] = "Pallete deleted successfully.";

                    return RedirectToAction("Production30Pound");
                }
                return RedirectToAction("Index", "Login");
            }
            catch (Exception ex)
            {
                ViewBag.ProdID = id;
                TempData["Error"] = "There was a problem deleting the pallete, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return RedirectToAction("DeletePalleteConfirm", new { id });
            }
        }
        #endregion

        //_______________________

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

        private ReportViewer GeneratePalleteReport(List<Production30Pound> production30PoundInfo)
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

        private ReportViewer GenerateBinNumberReport(List<Bin> bins)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\BinNumberReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("BinNumberInfo", bins));

            return reportViewer;
        }

        public ActionResult PalletLookup()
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

    }
}