using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class HomeController : Controller
    {
        private readonly LookupsService lookups = new LookupsService();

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

        public ActionResult ChangeFruitType()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Current = lookups.GetCurrentFruitType();

                return View();
            }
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
        public ActionResult AdminPasswordScreen(string password)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (password != "AdvatekSystems70909")
                    return RedirectToAction("Index", "Home");

                Session["Password"] = true;
                return RedirectToAction("DeletePalletAndBins");
            }
        }

        public ActionResult DeletePalletAndBins()
        {
            if (Session["Username"] == null || Session["Password"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult DeletePalletAndBins(string palletNo)
        {
            if (Session["Username"] == null || Session["Password"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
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
}