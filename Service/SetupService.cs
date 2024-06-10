using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class SetupService
    {
        private readonly SetupRepo repo;

        public SetupService()
        {
            repo = new SetupRepo();
        }

        public void InsertTXMessage(string txHead, string txStr)
        {
            repo.InsertTXMessage(txHead, txStr);
        }

        public void Reprint(string labelToReprint)
        {
            repo.Reprint(labelToReprint);
        }

        #region Products
        //get products
        public List<Product> GetProducts()
        {
            return repo.GetProducts();
        }

        //get product

        public Product GetProduct(int id)
        {
            return repo.GetProduct(id);
        }

        //add product
        public bool AddProduct(Product item)
        {
            return repo.AddProduct(item);
        }

        //edit product
        public bool EditProduct(Product item)
        {
            return repo.EditProduct(item);
        }
        #endregion

        #region Product Codes
        //get product codes
        public List<ProductCode> GetProductCodes()
        {
            return repo.GetProductCodes();
        }

        //get product code

        public ProductCode GetProductCode(int id)
        {
            return repo.GetProductCode(id);
        }

        //add product code
        public bool AddProductCode(ProductCode item)
        {
            return repo.AddProductCode(item);
        }

        //edit product code
        public bool EditProductCode(ProductCode item)
        {
            return repo.EditProductCode(item);
        }
        #endregion

        #region Berry Grades
        //get berry grades
        public List<BerryGrade> GetBerryGrades()
        {
            return repo.GetBerryGrades();
        }

        //get berry grade

        public BerryGrade GetBerryGrade(int id)
        {
            return repo.GetBerryGrade(id);
        }

        //add berry grade
        public bool AddBerryGrade(BerryGrade item)
        {
            return repo.AddBerryGrade(item);
        }

        //edit berry grade
        public bool EditBerryGrade(BerryGrade item)
        {
            return repo.EditBerryGrade(item);
        }
        #endregion

        #region Carriers
        //get carriers
        public List<Carrier> GetCarriers()
        {
            return repo.GetCarriers();
        }

        //get carrier
        public Carrier GetCarrier(int id)
        {
            return repo.GetCarrier(id);
        }

        //add carrier
        public bool AddCarrier(Carrier item)
        {
            return repo.AddCarrier(item);
        }

        //edit carrier
        public bool EditCarrier(Carrier item)
        {
            return repo.EditCarrier(item);
        }
        #endregion

        #region Suppliers
        //get suppliers
        public List<Supplier> GetSuppliers()
        {
            return repo.GetSuppliers();
        }

        //get supplier
        public Supplier GetSupplier(int id)
        {
            return repo.GetSupplier(id);
        }

        //add supplier
        public bool AddSupplier(Supplier item)
        {
            return repo.AddSupplier(item);
        }

        //edit supplier
        public bool EditSupplier(Supplier item)
        {
            return repo.EditSupplier(item);
        }
        #endregion

        #region Customers
        //get customers
        public List<Customer> GetCustomers()
        {
            return repo.GetCustomers();
        }

        //get customer
        public Customer GetCustomer(int id)
        {
            return repo.GetCustomer(id);
        }

        //add customer
        public bool AddCustomer(Customer item)
        {
            return repo.AddCustomer(item);
        }

        //edit customer
        public bool EditCustomer(Customer item)
        {
            return repo.EditCustomer(item);
        }
        #endregion

        #region Devices
        //get devices
        public List<Device> GetDevices()
        {
            return repo.GetDevices();
        }

        //get device
        public Device GetDevice(int id)
        {
            return repo.GetDevice(id);
        }

        //add device
        public bool AddDevice(Device item)
        {
            return repo.AddDevice(item);
        }

        //edit device
        public bool EditDevice(Device item)
        {
            return repo.EditDevice(item);
        }
        #endregion

        #region Receivers
        //get receivers
        public List<Receiver> GetReceivers()
        {
            return repo.GetReceivers();
        }

        //get receiver
        public Receiver GetReceiver(int id)
        {
            return repo.GetReceiver(id);
        }

        //add receiver
        public bool AddReceiver(Receiver item)
        {
            return repo.AddReceiver(item);
        }

        //edit receiver
        public bool EditReceiver(Receiver item)
        {
            return repo.EditReceiver(item);
        }
        #endregion
    }
}
