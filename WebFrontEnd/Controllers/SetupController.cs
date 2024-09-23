using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class SetupController : Controller
    {
        private readonly SetupService service = new SetupService();
        private readonly LookupsService lookups = new LookupsService();

        public ActionResult Setup()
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

        public ActionResult ProductAndProductCode()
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

        public ActionResult ReprintLabel()
        {
            if (Session["Username"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        [HttpPost]
        public ActionResult ReprintLabel(string labelToReprint)
        {
            if (Session["Username"] == null)
                return RedirectToAction("Index", "Login");

            if (string.IsNullOrEmpty(labelToReprint) || string.IsNullOrWhiteSpace(labelToReprint) || labelToReprint.Length > 20)
            {
                ViewBag.Msg = "Label to Reprint is required and must not be more than 20 characters!";
                return View();
            }
            service.Reprint(labelToReprint);
            ViewBag.Msg2 = "Label Print commande has been sent successfully";
            return RedirectToAction("ReprintLabel", ViewBag.Msg2);
        }

        #region Load To Scales
        public ActionResult LoadSuppliers()
        {
            service.InsertTXMessage("~ZAPT-", "~ZAPT-SUPP");

            return RedirectToAction("ViewSuppliers");
        }

        public ActionResult LoadCustomers()
        {
            service.InsertTXMessage("~ZAPT-", "~ZAPT-CUST");

            return RedirectToAction("ViewCustomers");
        }

        public ActionResult LoadCarriers()
        {
            service.InsertTXMessage("~ZAPT-", "~ZAPT-CARR");

            return RedirectToAction("ViewCarriers");
        }

        public ActionResult LoadProducts()
        {
            service.InsertTXMessage("~ZAPT-", "~ZAPT-PROD");

            return RedirectToAction("ViewProducts");
        }

        public ActionResult LoadCodes()
        {
            service.InsertTXMessage("~ZAPT-", "~ZAPT-CODE");

            return RedirectToAction("ViewProductCodes");
        }

        public ActionResult LoadGrades()
        {
            service.InsertTXMessage("~ZAPT-", "~ZAPT-GRAD");

            return RedirectToAction("ViewBerryGrades");
        }

        public ActionResult LoadReceivers()
        {
            service.InsertTXMessage("~ZAPT-", "~ZAPT-RECV");

            return RedirectToAction("ViewReceivers");
        }
        #endregion

        #region Products
        public ActionResult CreateProduct()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(new Product());
            }
        }

        [HttpPost]
        public ActionResult CreateProduct(Product item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if(string.IsNullOrEmpty(item.EnglishTitle) || string.IsNullOrWhiteSpace(item.EnglishTitle) || item.EnglishTitle.Trim().Length > 200)
                {
                    ViewBag.Msg = "English Title is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.FrenchTitle) || string.IsNullOrWhiteSpace(item.FrenchTitle) || item.FrenchTitle.Trim().Length > 200)
                {
                    ViewBag.Msg = "French Title is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.CertLine1) || string.IsNullOrWhiteSpace(item.CertLine1) || item.CertLine1.Trim().Length > 200)
                {
                    ViewBag.Msg = "Certification Line 1 is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.CertLine2) || string.IsNullOrWhiteSpace(item.CertLine2) || item.CertLine2.Trim().Length > 200)
                {
                    ViewBag.Msg = "Certification Line 2 is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (!service.AddProduct(item))
                {
                    ViewBag.Msg = "There was a problem saving that product, please try again or contact your System Administrator.";
                    return View(item);
                }

                return RedirectToAction("ViewProducts");
            }
        }

        public ActionResult EditProduct(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetProduct(id));
            }
        }

        [HttpPost]
        public ActionResult EditProduct(Product item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(item.EnglishTitle) || string.IsNullOrWhiteSpace(item.EnglishTitle) || item.EnglishTitle.Trim().Length > 200)
                {
                    ViewBag.Msg = "English Title is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.FrenchTitle) || string.IsNullOrWhiteSpace(item.FrenchTitle) || item.FrenchTitle.Trim().Length > 200)
                {
                    ViewBag.Msg = "French Title is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.CertLine1) || string.IsNullOrWhiteSpace(item.CertLine1) || item.CertLine1.Trim().Length > 200)
                {
                    ViewBag.Msg = "Certification Line 1 is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.CertLine2) || string.IsNullOrWhiteSpace(item.CertLine2) || item.CertLine2.Trim().Length > 200)
                {
                    ViewBag.Msg = "Certification Line 2 is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (!service.EditProduct(item))
                {
                    ViewBag.Msg = "There was a problem editing that product, please try again or contact your System Administrator.";
                    return View(item);
                }

                return RedirectToAction("ViewProducts");
            }
        }

        public ActionResult ViewProducts()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetProducts());
            }
        }
        #endregion

        #region Product Codes
        public ActionResult CreateProductCode()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Products = lookups.GetProducts();
                ViewBag.UsedIn = lookups.GetUsedInValues();
                ViewBag.Boxes = lookups.GetBoxSizes();
                ViewBag.Bags = lookups.GetBagSizes();

                return View(new ProductCode());
            }
        }

        [HttpPost]
        public ActionResult CreateProductCode(ProductCode item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Products = lookups.GetProducts();
                ViewBag.UsedIn = lookups.GetUsedInValues();
                ViewBag.Boxes = lookups.GetBoxSizes();
                ViewBag.Bags = lookups.GetBagSizes();

                if (item.ProductID <= 0)
                {
                    ViewBag.Msg = "Product is required.";
                    return View(item);
                }
                if(string.IsNullOrEmpty(item.ProductCodeName) || string.IsNullOrWhiteSpace(item.ProductCodeName) || item.ProductCodeName.Trim().Length > 50)
                {
                    ViewBag.Msg = "Product Code is required and cannot be more than 50 characters.";
                    return View(item);
                }
                if (!service.AddProductCode(item))
                {
                    ViewBag.Msg = "There was a problem saving that product code, please try again or contact your System Administrator.";
                    return View(item);
                }

                return RedirectToAction("ViewProductCodes");
            }
        }

        public ActionResult EditProductCode(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.UsedIn = lookups.GetUsedInValues();
                ViewBag.Boxes = lookups.GetBoxSizes();
                ViewBag.Bags = lookups.GetBagSizes();
                //ViewBag.Enabled = lookups.GetEnabled();
                ViewBag.Enabled = lookups.GetEnabled_Y_N();
                return View(service.GetProductCode(id));
            }
        }

        [HttpPost]
        public ActionResult EditProductCode(ProductCode item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.UsedIn = lookups.GetUsedInValues();
                ViewBag.Boxes = lookups.GetBoxSizes();
                ViewBag.Bags = lookups.GetBagSizes();
                ViewBag.Enabled = lookups.GetEnabled_Y_N();

                if (item.ProductID <= 0)
                {
                    ViewBag.Msg = "Product is required.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.ProductCodeName) || string.IsNullOrWhiteSpace(item.ProductCodeName) || item.ProductCodeName.Trim().Length > 50)
                {
                    ViewBag.Msg = "Product Code is required and cannot be more than 50 characters.";
                    return View(item);
                }
                if (!service.EditProductCode(item))
                {
                    ViewBag.Msg = "There was a problem editing that product code, please try again or contact your System Administrator.";
                    return View(item);
                }

                return RedirectToAction("ViewProductCodes");
            }
        }

        public ActionResult ViewProductCodes()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetProductCodes());
            }
        }
        #endregion

        #region Berry Grades
        public ActionResult CreateBerryGrade()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(new BerryGrade());
            }
        }

        [HttpPost]
        public ActionResult CreateBerryGrade(BerryGrade item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if(string.IsNullOrEmpty(item.BerryGradeName) || string.IsNullOrWhiteSpace(item.BerryGradeName) || item.BerryGradeName.Trim().Length > 50)
                {
                    ViewBag.Msg = "Berry Grade is required and cannot be more than 50 characters.";
                    return View(item);
                }
                if (!service.AddBerryGrade(item))
                {
                    ViewBag.Msg = "There was a problem saving that berry grade, please try again or contact your System Administrator.";
                    return View(item);
                }

                return RedirectToAction("ViewBerryGrades");
            }
        }

        public ActionResult EditBerryGrade(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Enabled = lookups.GetEnabled();
                return View(service.GetBerryGrade(id));
            }
        }

        [HttpPost]
        public ActionResult EditBerryGrade(BerryGrade item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(item.BerryGradeName) || string.IsNullOrWhiteSpace(item.BerryGradeName) || item.BerryGradeName.Trim().Length > 50)
                {
                    ViewBag.Msg = "Berry Grade is required and cannot be more than 50 characters.";
                    return View(item);
                }
                if (!service.EditBerryGrade(item))
                {
                    ViewBag.Msg = "There was a problem editing that berry grade, please try again or contact your System Administrator.";
                    return View(item);
                }

                return RedirectToAction("ViewBerryGrades");
            }
        }

        public ActionResult ViewBerryGrades()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetBerryGrades());
            }
        }
        #endregion

        #region Carriers
        public ActionResult CreateCarrier()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(new Carrier());
            }
        }

        [HttpPost]
        public ActionResult CreateCarrier(Carrier item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(item.Name) || string.IsNullOrWhiteSpace(item.Name) || item.Name.Trim().Length > 200)
                {
                    ViewBag.Msg = "Carrier Name is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.Address) || string.IsNullOrWhiteSpace(item.Address) || item.Address.Trim().Length > 200)
                {
                    ViewBag.Msg = "Carrier Address is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (!service.AddCarrier(item))
                {
                    ViewBag.Msg = "There was a problem saving that carrier, please try again or contact your System Administrator.";
                    return View(item);
                }

                return RedirectToAction("ViewCarriers");
            }
        }

        public ActionResult EditCarrier(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetCarrier(id));
            }
        }

        [HttpPost]
        public ActionResult EditCarrier(Carrier item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(item.Name) || string.IsNullOrWhiteSpace(item.Name) || item.Name.Trim().Length > 200)
                {
                    ViewBag.Msg = "Carrier Name is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.Address) || string.IsNullOrWhiteSpace(item.Address) || item.Address.Trim().Length > 200)
                {
                    ViewBag.Msg = "Carrier Address is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (!service.EditCarrier(item))
                {
                    ViewBag.Msg = "There was a problem editing that carrier, please try again or contact your System Administrator.";
                    return View(item);
                }

                return RedirectToAction("ViewCarriers");
            }
        }

        public ActionResult ViewCarriers()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetCarriers());
            }
        }
        #endregion

        #region Suppliers
        public ActionResult CreateSupplier()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(new Supplier());
            }
        }

        [HttpPost]
        public ActionResult CreateSupplier(Supplier item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(item.Name) || string.IsNullOrWhiteSpace(item.Name) || item.Name.Trim().Length > 200)
                {
                    ViewBag.Msg = "Name is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.Address) || string.IsNullOrWhiteSpace(item.Address) || item.Address.Trim().Length > 200)
                {
                    ViewBag.Msg = "Address is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if(item.UsedAt <= 0 || item.UsedAt > 3)
                {
                    ViewBag.Msg = "Used At Location is invalid.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.Code) || string.IsNullOrWhiteSpace(item.Code) || item.Code.Trim().Length > 1)
                {
                    ViewBag.Msg = "Code is required and cannot be more than 1 character.";
                    return View(item);
                }
                if (!service.AddSupplier(item))
                {
                    ViewBag.Msg = "There was a problem saving that supplier, please try again or contact your System Administrator.";
                    return View(item);
                }

                return RedirectToAction("ViewSuppliers");
            }
        }

        public ActionResult EditSupplier(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetSupplier(id));
            }
        }

        [HttpPost]
        public ActionResult EditSupplier(Supplier item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(item.Name) || string.IsNullOrWhiteSpace(item.Name) || item.Name.Trim().Length > 200)
                {
                    ViewBag.Msg = "Name is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.Address) || string.IsNullOrWhiteSpace(item.Address) || item.Address.Trim().Length > 200)
                {
                    ViewBag.Msg = "Address is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (item.UsedAt <= 0 || item.UsedAt > 3)
                {
                    ViewBag.Msg = "Used At Location is invalid.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.Code) || string.IsNullOrWhiteSpace(item.Code) || item.Code.Trim().Length > 1)
                {
                    ViewBag.Msg = "Code is required and cannot be more than 1 character.";
                    return View(item);
                }
                if (!service.EditSupplier(item))
                {
                    ViewBag.Msg = "There was a problem editing that supplier, please try again or contact your System Administrator.";
                    return View(item);
                }

                return RedirectToAction("ViewSuppliers");
            }
        }

        public ActionResult ViewSuppliers()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetSuppliers());
            }
        }
        #endregion

        #region Customers
        public ActionResult CreateCustomer()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(new Customer());
            }
        }

        [HttpPost]
        public ActionResult CreateCustomer(Customer item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(item.CustomerName) || string.IsNullOrWhiteSpace(item.CustomerName) || item.CustomerName.Trim().Length > 200)
                {
                    ViewBag.Msg = "Name is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.Address) || string.IsNullOrWhiteSpace(item.Address) || item.Address.Trim().Length > 200)
                {
                    ViewBag.Msg = "Address is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (!service.AddCustomer(item))
                {
                    ViewBag.Msg = "There was a problem saving that customer, please try again or contact your System Administrator.";
                    return View(item);
                }

                return RedirectToAction("ViewCustomers");
            }
        }

        public ActionResult EditCustomer(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetCustomer(id));
            }
        }

        [HttpPost]
        public ActionResult EditCustomer(Customer item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(item.CustomerName) || string.IsNullOrWhiteSpace(item.CustomerName) || item.CustomerName.Trim().Length > 200)
                {
                    ViewBag.Msg = "Name is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (string.IsNullOrEmpty(item.Address) || string.IsNullOrWhiteSpace(item.Address) || item.Address.Trim().Length > 200)
                {
                    ViewBag.Msg = "Address is required and cannot be more than 200 characters.";
                    return View(item);
                }
                if (!service.EditCustomer(item))
                {
                    ViewBag.Msg = "There was a problem editing that customer, please try again or contact your System Administrator.";
                    return View(item);
                }

                return RedirectToAction("ViewCustomers");
            }
        }

        public ActionResult ViewCustomers()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetCustomers());
            }
        }
        #endregion

        #region Devices
        public ActionResult CreateDevice()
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
        public ActionResult CreateDevice(Device item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if(string.IsNullOrEmpty(item.IP) || string.IsNullOrWhiteSpace(item.IP) || item.IP.Trim().Length > 20)
                {
                    ViewBag.Msg = "IP is required and cannot be more than 20 characters.";
                    return View();
                }
                if (string.IsNullOrEmpty(item.DeviceName) || string.IsNullOrWhiteSpace(item.DeviceName) || item.DeviceName.Trim().Length > 20)
                {
                    ViewBag.Msg = "Device Name is required and cannot be more than 20 characters.";
                    return View();
                }
                if (!service.AddDevice(item))
                {
                    ViewBag.Msg = "There was a problem saving that device, please try again or contact your System Administrator.";
                    return View();
                }

                return RedirectToAction("ViewDevices");
            }
        }

        public ActionResult EditDevice(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetDevice(id));
            }
        }

        [HttpPost]
        public ActionResult EditDevice(Device item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(item.IP) || string.IsNullOrWhiteSpace(item.IP) || item.IP.Trim().Length > 20)
                {
                    ViewBag.Msg = "IP is required and cannot be more than 20 characters.";
                    return View();
                }
                if (string.IsNullOrEmpty(item.DeviceName) || string.IsNullOrWhiteSpace(item.DeviceName) || item.DeviceName.Trim().Length > 20)
                {
                    ViewBag.Msg = "Device Name is required and cannot be more than 20 characters.";
                    return View();
                }
                if (!service.EditDevice(item))
                {
                    ViewBag.Msg = "There was a problem editing that device, please try again or contact your System Administrator.";
                    return View();
                }

                return RedirectToAction("ViewDevices");
            }
        }

        public ActionResult ViewDevices()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetDevices());
            }
        }
        #endregion

        #region Receivers
        public ActionResult CreateReceiver()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(new Receiver());
            }
        }

        [HttpPost]
        public ActionResult CreateReceiver(Receiver item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(item.RecvName) || string.IsNullOrWhiteSpace(item.RecvName) || item.RecvName.Trim().Length > 50)
                {
                    ViewBag.Msg = "Receiver Name is required and cannot be more than 50 characters.";
                    return View(item);
                }
                if (!service.AddReceiver(item))
                {
                    ViewBag.Msg = "There was a problem saving that receiver, please try again or contact your System Administrator.";
                    return View(item);
                }

                return RedirectToAction("ViewReceivers");
            }
        }

        public ActionResult EditReceiver(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetReceiver(id));
            }
        }

        [HttpPost]
        public ActionResult EditReceiver(Receiver item)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(item.RecvName) || string.IsNullOrWhiteSpace(item.RecvName) || item.RecvName.Trim().Length > 50)
                {
                    ViewBag.Msg = "Receiver Name is required and cannot be more than 50 characters.";
                    return View(item);
                }
                if (!service.EditReceiver(item))
                {
                    ViewBag.Msg = "There was a problem editing that receiver, please try again or contact your System Administrator.";
                    return View(item);
                }

                return RedirectToAction("ViewReceivers");
            }
        }

        public ActionResult ViewReceivers()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetReceivers());
            }
        }
        #endregion
    }
}