using Microsoft.Owin.Security;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using WebFrontEnd.Models;

namespace WebFrontEnd.Controllers
{
    public class LoginController : Controller
    {
        private readonly LoginService loginService = new LoginService();

        public ActionResult CheckPermission()
        {
            return View();
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Logout()
        {
            Request.GetOwinContext().Authentication.SignOut("ApplicationCookie");

            return RedirectToAction("Index", "Login");
        }

        [HttpPost]
        public ActionResult Index(string userID, string password)
        {
            try
            {
                if (userID == string.Empty || password == string.Empty)
                {
                    ViewBag.Msg = "Fields cannot be empty.";
                    return View();
                }
                Login log = loginService.ValidateUser(userID, password);
                if (log == null)
                {
                    ViewBag.Msg = "Account not found or username or password is incorrect, please try again.";
                    return View();
                }
                else
                {
                    TempData["Login"] = log;

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, log.UserID.ToString()),
                        new Claim(ClaimTypes.Name, log.Username),
                        new Claim(ClaimTypes.Role, log.Access == 2 ? "Admin" : "User")
                    };

                    var identity = new ClaimsIdentity(claims, "ApplicationCookie");
                    var ctx = Request.GetOwinContext();
                    var authManager = ctx.Authentication;

                    authManager.SignOut("ApplicationCookie");
                    authManager.SignIn(new AuthenticationProperties
                    { IsPersistent = false }, identity);

                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                return View("Error", new HandleErrorInfo(ex, "Login", "Index"));
            }
        }
    }
}