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
    public class HomeController : Controller
    {
        private readonly LookupsService lookups = new LookupsService();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ChangeFruitType()
        {
            ViewBag.Current = lookups.GetCurrentFruitType();

            return View();
        }

        public ActionResult Blueberries()
        {
            lookups.SetBlueberries();

            return Redirect(Request.UrlReferrer.ToString());
        }

        public ActionResult Cranberries()
        {
            lookups.SetCranberries();

            return Redirect(Request.UrlReferrer.ToString());
        }

        public ActionResult Both()
        {
            lookups.SetBoth();

            return Redirect(Request.UrlReferrer.ToString());
        }

        public ActionResult AdminPasswordScreen()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AdminPasswordScreen(string password)
        {
            if (password != "AdvatekSystems70909")
                return RedirectToAction("Index", "Home");

            Session["Password"] = true;
            return RedirectToAction("DeletePalletAndBins");
        }

        public ActionResult DeletePalletAndBins()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DeletePalletAndBins(string palletNo)
        {
            if (!long.TryParse(palletNo, out long palletNumber))
            {
                ViewBag.Msg = "That is not a valid pallet number!";
                return View();
            }

            lookups.DeletePalletAndBins(palletNumber);

            return RedirectToAction("Index", "Home");
        }
    }
}