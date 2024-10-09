using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class SetupRepo
    {
        private readonly DataAccess db;

        public SetupRepo()
        {
            db = new DataAccess();
        }

        public void InsertTXMessage(string txHead, string txStr)
        {
            List<Device> devices = GetDevices();

            foreach(Device device in devices)
            {
                string sql = $"INSERT INTO TxMaster(TxHead, TxStr, Status, DeviceID) VALUES ('{txHead}', '{txStr}', 0, {device.DeviceID});";

                db.SendData(sql, null, CommandType.Text);
            }
        }

        public void Reprint(string labelToReprint)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@Value", SqlDbType.VarChar, 20, labelToReprint, ParameterDirection.Input)
            };

            db.SendData("spReprintAnything", parms);
        }

        #region Products
        //get products
        public List<Product> GetProducts()
        {
            List<Product> data = new List<Product>();

            DataTable dt = db.GetData("spGetProducts");

            foreach(DataRow row in dt.Rows)
            {
                data.Add(
                        PopulateProductObj(row)
                    );
            }

            return data;
        }

        //get product
        public Product GetProduct(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProduct", parms);

            return PopulateProductObj(dt.Rows[0]);
        }

        //add product
        public bool AddProduct(Product item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EnglishTitle", SqlDbType.VarChar, 200, item.EnglishTitle, ParameterDirection.Input),
                new ParmStruct("@FrenchTitle", SqlDbType.VarChar, 200, item.FrenchTitle, ParameterDirection.Input),
                new ParmStruct("@CertLine1", SqlDbType.VarChar, 200, item.CertLine1, ParameterDirection.Input),
                new ParmStruct("@CertLine2", SqlDbType.VarChar, 200, item.CertLine2, ParameterDirection.Input)
            };

            return db.SendData("spAddProduct", parms) > 0;
        }

        //edit product
        public bool EditProduct(Product item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, item.ProductID, ParameterDirection.Input),
                new ParmStruct("@EnglishTitle", SqlDbType.VarChar, 200, item.EnglishTitle, ParameterDirection.Input),
                new ParmStruct("@FrenchTitle", SqlDbType.VarChar, 200, item.FrenchTitle, ParameterDirection.Input),
                new ParmStruct("@CertLine1", SqlDbType.VarChar, 200, item.CertLine1, ParameterDirection.Input),
                new ParmStruct("@CertLine2", SqlDbType.VarChar, 200, item.CertLine2, ParameterDirection.Input)
            };

            return db.SendData("spEditProduct", parms) > 0;
        }
        #endregion

        #region Product Codes
        //get product codes
        public List<ProductCode> GetProductCodes()
        {
            List<ProductCode> data = new List<ProductCode>();

            DataTable dt = db.GetData("spGetProductCodes");

            foreach (DataRow row in dt.Rows)
            {
                data.Add(
                        PopulateProductCodeObj(row)
                    );
            }

            return data;
        }

        //get product code

        public ProductCode GetProductCode(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductCodeID", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductCode", parms);

            return PopulateProductCodeObj(dt.Rows[0]);
        }

        //add product code
        public bool AddProductCode(ProductCode item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, item.ProductID, ParameterDirection.Input),
                new ParmStruct("@UsedIn", SqlDbType.Int, 0, item.UsedIn, ParameterDirection.Input),
                new ParmStruct("@ProductCode", SqlDbType.VarChar, 50, item.ProductCodeName, ParameterDirection.Input),
                new ParmStruct("@BoxID", SqlDbType.Int, 0, item.BoxID, ParameterDirection.Input),
                new ParmStruct("@BagID", SqlDbType.Int, 0, item.BagID, ParameterDirection.Input)
            };

            return db.SendData("spAddProductCode", parms) > 0;
        }

        //edit product code
        public bool EditProductCode(ProductCode item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CodeID", SqlDbType.Int, 0, item.ID, ParameterDirection.Input),
                new ParmStruct("@UsedIn", SqlDbType.Int, 0, item.UsedIn, ParameterDirection.Input),
                new ParmStruct("@ProductCode", SqlDbType.VarChar, 50, item.ProductCodeName, ParameterDirection.Input),
                new ParmStruct("@BoxID", SqlDbType.Int, 0, item.BoxID, ParameterDirection.Input),
                new ParmStruct("@BagID", SqlDbType.Int, 0, item.BagID, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.VarChar, 1, item.Enabledd, ParameterDirection.Input)
            };

            return db.SendData("spEditProductCode", parms) > 0;
        }
        #endregion

        #region Berry Grades
        //get berry grades
        public List<BerryGrade> GetBerryGrades()
        {
            List<BerryGrade> data = new List<BerryGrade>();

            DataTable dt = db.GetData("spGetBerryGrades");

            foreach (DataRow row in dt.Rows)
            {
                data.Add(
                        PopulateBerryGradeObj(row)
                    );
            }

            return data;
        }

        //get berry grade

        public BerryGrade GetBerryGrade(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BerryGradeID", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetBerryGrade", parms);

            return PopulateBerryGradeObj(dt.Rows[0]);
        }

        //add berry grade
        public bool AddBerryGrade(BerryGrade item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BerryGrade", SqlDbType.VarChar, 50, item.BerryGradeName, ParameterDirection.Input)
            };

            return db.SendData("spAddBerryGrade", parms) > 0;
        }

        //edit berry grade
        public bool EditBerryGrade(BerryGrade item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@GradeID", SqlDbType.Int, 0, item.GradeID, ParameterDirection.Input),
                new ParmStruct("@BerryGrade", SqlDbType.VarChar, 50, item.BerryGradeName, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.VarChar, 1, item.Enabled, ParameterDirection.Input)
            };

            return db.SendData("spEditBerryGrade", parms) > 0;
        }
        #endregion

        #region Carriers
        //get carriers
        public List<Carrier> GetCarriers()
        {
            List<Carrier> data = new List<Carrier>();

            DataTable dt = db.GetData("spGetCarriers");

            foreach (DataRow row in dt.Rows)
            {
                data.Add(
                        PopulateCarrierObj(row)
                    );
            }

            return data;
        }

        //get carrier
        public Carrier GetCarrier(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CarrierID", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetCarrier", parms);

            return PopulateCarrierObj(dt.Rows[0]);
        }

        //add carrier
        public bool AddCarrier(Carrier item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Name", SqlDbType.VarChar, 200, item.Name, ParameterDirection.Input),
                new ParmStruct("@Address", SqlDbType.VarChar, 200, item.Address, ParameterDirection.Input)
            };

            return db.SendData("spAddCarrier", parms) > 0;
        }

        //edit carrier
        public bool EditCarrier(Carrier item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CarrierID", SqlDbType.Int, 0, item.CarrierID, ParameterDirection.Input),
                new ParmStruct("@Name", SqlDbType.VarChar, 200, item.Name, ParameterDirection.Input),
                new ParmStruct("@Address", SqlDbType.VarChar, 200, item.Address, ParameterDirection.Input)
            };

            return db.SendData("spEditCarrier", parms) > 0;
        }
        #endregion

        #region Suppliers
        //get suppliers
        public List<Supplier> GetSuppliers()
        {
            List<Supplier> data = new List<Supplier>();

            DataTable dt = db.GetData("spGetSuppliers");

            foreach (DataRow row in dt.Rows)
            {
                data.Add(
                        PopulateSupplierObj(row)
                    );
            }

            return data;
        }

        //get supplier
        public Supplier GetSupplier(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@SupplierID", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetSupplier", parms);

            return PopulateSupplierObj(dt.Rows[0]);
        }

        //add supplier
        public bool AddSupplier(Supplier item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Name", SqlDbType.VarChar, 200, item.Name, ParameterDirection.Input),
                new ParmStruct("@Address", SqlDbType.VarChar, 200, item.Address, ParameterDirection.Input),
                new ParmStruct("@UsedAt", SqlDbType.Int, 0, item.UsedAt, ParameterDirection.Input),
                new ParmStruct("@Code", SqlDbType.VarChar, 1, item.Code, ParameterDirection.Input)
            };

            return db.SendData("spAddSupplier", parms) > 0;
        }

        //edit supplier
        public bool EditSupplier(Supplier item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@SupplierID", SqlDbType.Int, 0, item.SupplierID, ParameterDirection.Input),
                new ParmStruct("@Name", SqlDbType.VarChar, 200, item.Name, ParameterDirection.Input),
                new ParmStruct("@Address", SqlDbType.VarChar, 200, item.Address, ParameterDirection.Input),
                new ParmStruct("@UsedAt", SqlDbType.Int, 0, item.UsedAt, ParameterDirection.Input),
                new ParmStruct("@Code", SqlDbType.VarChar, 1, item.Code, ParameterDirection.Input)
            };

            return db.SendData("spEditSupplier", parms) > 0;
        }
        #endregion

        #region Customers
        //get customers
        public List<Customer> GetCustomers()
        {
            List<Customer> data = new List<Customer>();

            DataTable dt = db.GetData("spGetCustomers");

            foreach (DataRow row in dt.Rows)
            {
                data.Add(
                        PopulateCustomerObj(row)
                    );
            }

            return data;
        }

        //get customer
        public Customer GetCustomer(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CustomerID", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetCustomer", parms);

            return PopulateCustomerObj(dt.Rows[0]);
        }

        //add customer
        public bool AddCustomer(Customer item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Name", SqlDbType.VarChar, 200, item.CustomerName, ParameterDirection.Input),
                new ParmStruct("@Address", SqlDbType.VarChar, 200, item.Address, ParameterDirection.Input)
            };

            return db.SendData("spAddCustomer", parms) > 0;
        }

        //edit customer
        public bool EditCustomer(Customer item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CustomerID", SqlDbType.Int, 0, item.CustomerID, ParameterDirection.Input),
                new ParmStruct("@Name", SqlDbType.VarChar, 200, item.CustomerName, ParameterDirection.Input),
                new ParmStruct("@Address", SqlDbType.VarChar, 200, item.Address, ParameterDirection.Input)
            };

            return db.SendData("spEditCustomer", parms) > 0;
        }
        #endregion

        #region Devices
        //get devices
        public List<Device> GetDevices()
        {
            List<Device> data = new List<Device>();

            DataTable dt = db.GetData("spGetDevices");

            foreach (DataRow row in dt.Rows)
            {
                data.Add(
                        PopulateDeviceObj(row)
                    );
            }

            return data;
        }

        //get device
        public Device GetDevice(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DeviceID", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetDevice", parms);

            return PopulateDeviceObj(dt.Rows[0]);
        }

        //add device
        public bool AddDevice(Device item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@IP", SqlDbType.VarChar, 20, item.IP, ParameterDirection.Input),
                new ParmStruct("@DeviceName", SqlDbType.VarChar, 20, item.DeviceName, ParameterDirection.Input),
                new ParmStruct("@StationType", SqlDbType.Int, 0, item.StationType, ParameterDirection.Input)
            };

            return db.SendData("spAddDevice", parms) > 0;
        }

        //edit device
        public bool EditDevice(Device item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DeviceID", SqlDbType.Int, 0, item.DeviceID, ParameterDirection.Input),
                new ParmStruct("@IP", SqlDbType.VarChar, 20, item.IP, ParameterDirection.Input),
                new ParmStruct("@DeviceName", SqlDbType.VarChar, 20, item.DeviceName, ParameterDirection.Input),
                new ParmStruct("@StationType", SqlDbType.Int, 0, item.StationType, ParameterDirection.Input)
            };

            return db.SendData("spEditDevice", parms) > 0;
        }
        #endregion

        #region Receivers
        //get receivers
        public List<Receiver> GetReceivers()
        {
            List<Receiver> data = new List<Receiver>();

            DataTable dt = db.GetData("spGetReceivers");

            foreach (DataRow row in dt.Rows)
            {
                data.Add(
                        PopulateReceiverObj(row)
                    );
            }

            return data;
        }

        //get receiver
        public Receiver GetReceiver(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ReceiverID", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetReceiver", parms);

            return PopulateReceiverObj(dt.Rows[0]);
        }

        //add receiver
        public bool AddReceiver(Receiver item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Name", SqlDbType.VarChar, 50, item.RecvName, ParameterDirection.Input)
            };

            return db.SendData("spAddReceiver", parms) > 0;
        }

        //edit receiver
        public bool EditReceiver(Receiver item)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ID", SqlDbType.Int, 0, item.RecvID, ParameterDirection.Input),
                new ParmStruct("@Name", SqlDbType.VarChar, 50, item.RecvName, ParameterDirection.Input)
            };

            return db.SendData("spEditReceiver", parms) > 0;
        }
        #endregion

        #region Private Populate Methods
        private static Product PopulateProductObj(DataRow row)
        {
            return new Product
            {
                ProductID = Convert.ToInt32(row["ProductID"]),
                EnglishTitle = row["EnglishTitle"].ToString(),
                FrenchTitle = row["FrenchTitle"].ToString(),
                CertLine1 = row["CertLine1"].ToString(),
                CertLine2 = row["CertLine2"].ToString(),
                Enabledd = row["Enabledd"].ToString()
            };
        }

        private static ProductCode PopulateProductCodeObj(DataRow row)
        {
            return new ProductCode
            {
                ID = Convert.ToInt32(row["ID"]),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["EnglishTitle"].ToString(),
                ProductCodeName = row["ProductCode"].ToString(),
                Enabledd = row["Enabledd"].ToString(),
                UsedIn = Convert.ToInt32(row["UsedIn"]),
                UsedInName = row["LocationName"].ToString(),
                BoxID = Convert.ToInt32(row["BoxID"]),
                BoxCodeName = row["BoxName"].ToString(),
                BagID = Convert.ToInt32(row["BagID"]),
                BagCodeName = row["BagName"].ToString()
            };
        }

        private static BerryGrade PopulateBerryGradeObj(DataRow row)
        {
            return new BerryGrade
            {
                GradeID = Convert.ToInt32(row["GradeID"]),
                BerryGradeName = row["BerryGrade"].ToString(),
                Enabled = row["Enabled"].ToString()
            };
        }

        private static Carrier PopulateCarrierObj(DataRow row)
        {
            return new Carrier
            {
                CarrierID = Convert.ToInt32(row["CarrierID"]),
                Name = row["Name"].ToString(),
                Address = row["Address"].ToString()
            };
        }

        private static Supplier PopulateSupplierObj(DataRow row)
        {
            Supplier info = new Supplier
            {
                SupplierID = Convert.ToInt32(row["SupplierID"]),
                Name = row["Name"].ToString(),
                Address = row["Address"].ToString(),
                UsedAt = Convert.ToInt32(row["UsedAt"]),
                Code = row["Code"].ToString()
            };

            if (info.UsedAt == 2)
                info.UsedAtDisplay = "ECWB";
            else
                info.UsedAtDisplay = "TB & ECWB";

            return info;
        }

        private static Customer PopulateCustomerObj(DataRow row)
        {
            return new Customer
            {
                CustomerID = Convert.ToInt32(row["CustomerID"]),
                CustomerName = row["Name"].ToString(),
                Address = row["Address"].ToString()
            };
        }

        private static Device PopulateDeviceObj(DataRow row)
        {
            return new Device
            {
                IP = row["IP"].ToString(),
                DeviceID = Convert.ToInt32(row["DeviceID"]),
                Enabled = Convert.ToInt32(row["Enabled"]),
                DeviceName = row["DeviceName"].ToString(),
                StationType = Convert.ToInt32(row["StationType"]),
                LastMessage = Convert.ToDateTime(row["LastMessage"])
            };
        }

        private static Receiver PopulateReceiverObj(DataRow row)
        {
            return new Receiver
            {
                RecvID = Convert.ToInt32(row["RecvID"]),
                RecvName = row["RecvName"].ToString()
            };
        }
        #endregion
    }
}
