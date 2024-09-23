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
    public class LookupsRepo
    {
        //fresh production and by-product production
        private const string blueBerries = "AND (ProductCode.ProductID = 2 OR ProductCode.ProductID = 7)";
        private const string cranBerries = "AND ProductCode.ProductID = 1";
        private const string bothBerries = "AND (ProductCode.ProductID = 1 OR ProductCode.ProductID = 2 OR ProductCode.ProductID = 7)";

        private DataAccess db;

        public LookupsRepo()
        {
            db = new DataAccess();
        }

        public void SetBlueberries()
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@FruitType", SqlDbType.VarChar, 0, blueBerries, ParameterDirection.Input)
            };

            db.SendData("spChangeFruitType", parms);
        }

        public void SetCranberries()
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@FruitType", SqlDbType.VarChar, 0, cranBerries, ParameterDirection.Input)
            };

            db.SendData("spChangeFruitType", parms);
        }

        public void SetBoth()
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@FruitType", SqlDbType.VarChar, 0, bothBerries, ParameterDirection.Input)
            };

            db.SendData("spChangeFruitType", parms);
        }

        public string GetCurrentFruitType()
        {
            string value = db.GetValue("SELECT * FROM FruitType", null, CommandType.Text).ToString();

            switch (value)
            {
                case blueBerries:
                    return "Blueberries";
                case cranBerries:
                    return "Cranberries";
                case bothBerries:
                    return "Both";
            }

            return "";
        }

        public int GetBoxFromProdCodeName(string strProdCode)
        {
            int value = Convert.ToInt32(db.GetValue("SELECT BoxCode FROM ProductCode where ProductCode=" + strProdCode, null, CommandType.Text)); 

            return value;
        }

        public int GetBagFromProdCodeName(string strProdCode)
        {
            int value = Convert.ToInt32(db.GetValue("SELECT BagCode FROM ProductCode where ProductCode=" + strProdCode, null, CommandType.Text).ToString());

            return value;
        }

        public List<UsedIn> GetUsedInValues()
        {
            List<UsedIn> info = new List<UsedIn>();

            DataTable dt = db.GetData("spGetUsedInValues");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(
                        new UsedIn
                        {
                            UsedInID = Convert.ToInt32(row["UsedInID"]),
                            LocationName = row["LocationName"].ToString()
                        }
                    );
            }

            return info;
        }

        public void DeletePalletAndBins(long palletNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PalletNo", SqlDbType.BigInt, 0, palletNo, ParameterDirection.Input)
            };

            db.SendData("spDeletePalletAndBins", parms);
        }

        public List<Supplier> GetAllSuppliers()
        {
            List<Supplier> suppliers = new List<Supplier>();

            DataTable dt = db.GetData("SELECT * FROM Supplier", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                suppliers.Add(
                        new Supplier
                        {
                            SupplierID = Convert.ToInt32(row["SupplierID"]),
                            Name = row["Name"].ToString(),
                            Address = row["Address"].ToString()
                        }
                    );
            }

            return suppliers;
        }

        public List<Carrier> GetAllCarriers()
        {
            List<Carrier> carriers = new List<Carrier>();

            DataTable dt = db.GetData("SELECT * FROM Carrier", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                carriers.Add(
                        new Carrier
                        {
                            CarrierID = Convert.ToInt32(row["CarrierID"]),
                            Name = row["Name"].ToString(),
                            Address = row["Address"].ToString()
                        }
                    );
            }

            return carriers;
        }

        public List<Customer> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();

            DataTable dt = db.GetData("SELECT * FROM Customer", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                customers.Add(
                        new Customer
                        {
                            CustomerID = Convert.ToInt32(row["CustomerID"]),
                            CustomerName = row["Name"].ToString(),
                            Address = row["Address"].ToString()
                        }
                    );
            }

            return customers;
        }

        public List<YesAndNo> GetYesAndNo()
        {
            List<YesAndNo> yesAndNo = new List<YesAndNo>();

            yesAndNo.Add(
                    new YesAndNo
                    {
                        YesAndNoID = 0,
                        YesAndNoName = "No"
                    }
                );
                yesAndNo.Add(
                    new YesAndNo
                    {
                        YesAndNoID = 1,
                        YesAndNoName = "Yes"
                    }
                );

            return yesAndNo;
        }

        public List<Box> GetBoxSizes()
        {
            List<Box> info = new List<Box>();

            DataTable dt = db.GetData("SELECT * FROM BoxSizes WHERE Enabled = 'Y'", null, CommandType.Text);

            foreach(DataRow row in dt.Rows)
            {
                info.Add(
                        new Box
                        {
                            BoxID = Convert.ToInt32(row["BoxID"]),
                            BoxName = row["BoxName"].ToString(),
                            BoxWeightLB = Convert.ToDecimal(row["BoxWeightLB"]),
                            BoxWeightKG = Convert.ToDecimal(row["BoxWeightKG"])
                        }
                    );
            }

            return info;
        }

        public List<Box> GetBoxSizesFromProdCodeName(string strProdCode)
        {
            List<Box> info = new List<Box>();

            int Box_ID = (int)db.GetValue($"SELECT BoxCode FROM ProductCode WHERE ID = {Convert.ToInt32(strProdCode)}", null, CommandType.Text);


            DataTable dt = db.GetData($"SELECT * FROM BoxSizes WHERE Enabled = 'Y' and BoxID = {Box_ID}", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new Box
                        {
                            BoxID = Convert.ToInt32(row["BoxID"]),
                            BoxName = row["BoxName"].ToString(),
                            BoxWeightLB = Convert.ToDecimal(row["BoxWeightLB"]),
                            BoxWeightKG = Convert.ToDecimal(row["BoxWeightKG"])
                        }
                    );
            }

            DataTable dt2 = db.GetData($"SELECT * FROM BoxSizes WHERE Enabled = 'Y' and BoxID <> {Box_ID}", null, CommandType.Text);

            foreach (DataRow row in dt2.Rows)
            {
                info.Add(
                        new Box
                        {
                            BoxID = Convert.ToInt32(row["BoxID"]),
                            BoxName = row["BoxName"].ToString(),
                            BoxWeightLB = Convert.ToDecimal(row["BoxWeightLB"]),
                            BoxWeightKG = Convert.ToDecimal(row["BoxWeightKG"])
                        }
                    );
            }

            return info;
        }


        public List<Bag> GetBagSizes()
        {
            List<Bag> info = new List<Bag>();

            DataTable dt = db.GetData("SELECT * FROM BagSizes WHERE Enabled = 'Y'", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new Bag
                        {
                            BagID = Convert.ToInt32(row["BagID"]),
                            BagName = row["BagName"].ToString(),
                            BagWeightLB = Convert.ToDecimal(row["BagWeightLB"]),
                            BagWeightKG = Convert.ToDecimal(row["BagWeightKG"])
                        }
                    );
            }

            return info;
        }

        public List<Enabled> GetEnabled()
        {
            List<Enabled> info = new List<Enabled>();

            //DataTable dt = db.GetData("spGetSuppliers");

            info.Add(PopulateEnabledObj(0));
            info.Add(PopulateEnabledObj(1));

            //info.RemoveAt(0);

            return info;
        }

        public List<Enabled_Y_N> GetEnabled_Y_N()
        {
            List<Enabled_Y_N> info = new List<Enabled_Y_N>();

            //DataTable dt = db.GetData("spGetSuppliers");

            info.Add(PopulateEnabled_Y_N_Obj("Y"));
            info.Add(PopulateEnabled_Y_N_Obj("N"));

            //info.RemoveAt(0);

            return info;
        }

        private Enabled PopulateEnabledObj(int asdf)
        {
            return new Enabled
            {
                Enable = Convert.ToInt32(asdf),
            };
        }

        private Enabled_Y_N PopulateEnabled_Y_N_Obj(string asdf)
        {
            return new Enabled_Y_N
            {
                Enabledd = asdf,
            };
        }

        public List<Bag> GetBagSizesFromProdCodeName(string strProdCode)
        {
            List<Bag> info = new List<Bag>();

            int Bag_ID = (int)db.GetValue($"SELECT BagCode FROM ProductCode WHERE ID = {Convert.ToInt32(strProdCode)}", null, CommandType.Text);


            DataTable dt = db.GetData($"SELECT * FROM BagSizes WHERE Enabled = 'Y' and BagID = {Bag_ID}", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new Bag
                        {
                            BagID = Convert.ToInt32(row["BagID"]),
                            BagName = row["BagName"].ToString(),
                            BagWeightLB = Convert.ToDecimal(row["BagWeightLB"]),
                            BagWeightKG = Convert.ToDecimal(row["BagWeightKG"])
                        }
                    );
            }

            DataTable dt2 = db.GetData($"SELECT * FROM BagSizes WHERE Enabled = 'Y' and BagID <> {Bag_ID}", null, CommandType.Text);

            foreach (DataRow row in dt2.Rows)
            {
                info.Add(
                        new Bag
                        {
                            BagID = Convert.ToInt32(row["BagID"]),
                            BagName = row["BagName"].ToString(),
                            BagWeightLB = Convert.ToDecimal(row["BagWeightLB"]),
                            BagWeightKG = Convert.ToDecimal(row["BagWeightKG"])
                        }
                    );
            }

            return info;
        }

        public int GetProductIDForCode(int productCode)
        {
            return (int)db.GetValue($"SELECT ProductID FROM ProductCode WHERE ID = {productCode}", null, CommandType.Text);
        }

        public List<Customer> GetCustomers()
        {
            List<Customer> customers = new List<Customer>();

            DataTable dt = db.GetData("SELECT * FROM Customer", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                customers.Add(
                        new Customer
                        {
                            CustomerID = Convert.ToInt32(row["CustomerID"]),
                            CustomerName = row["Name"].ToString()
                        }
                    );
            }

            return customers;
        }
        
        public List<Customer> GetCustomersByCustomerID(string strCustomerID)
        {
            List<Customer> customers = new List<Customer>();

            DataTable dt = db.GetData($"SELECT * FROM Customer WHERE CustomerID = {Convert.ToInt32(strCustomerID)}", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                customers.Add(
                        new Customer
                        {
                            CustomerID = Convert.ToInt32(row["CustomerID"]),
                            CustomerName = row["Name"].ToString()
                        }
                    );
            }

            DataTable dt2 = db.GetData("SELECT * FROM Customer", null, CommandType.Text);

            foreach (DataRow row in dt2.Rows)
            {
                customers.Add(
                        new Customer
                        {
                            CustomerID = Convert.ToInt32(row["CustomerID"]),
                            CustomerName = row["Name"].ToString()
                        }
                    );
            }

            return customers;
        }


        public List<ProductCode> GetCodes()
        {
            List<ProductCode> codes = new List<ProductCode>();

            DataTable dt = db.GetData("SELECT * FROM ProductCode WHERE Enabledd = 'Y'", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                codes.Add(
                        new ProductCode
                        {
                            ProductID = Convert.ToInt32(row["ID"]),
                            ProductCodeName = row["ProductCode"].ToString()
                        }
                    );
            }

            return codes;
        }

        public List<ProductCode> GetCodesFromProdCodeName(string strProdCode)
        {
            List<ProductCode> codes = new List<ProductCode>();

            //int ProdCode_ID = (int)db.GetValue($"SELECT ID FROM ProductCode WHERE ID = {Convert.ToInt32(strProdCode)}", null, CommandType.Text);

            DataTable dt = db.GetData($"SELECT * FROM ProductCode WHERE Enabledd = 'Y' and ID = {Convert.ToInt32(strProdCode)}", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                codes.Add(
                        new ProductCode
                        {
                            ProductID = Convert.ToInt32(row["ID"]),
                            ProductCodeName = row["ProductCode"].ToString()
                        }
                    );
            }

            DataTable dt2 = db.GetData($"SELECT * FROM ProductCode WHERE Enabledd = 'Y' and ID <> {Convert.ToInt32(strProdCode)}", null, CommandType.Text);

            foreach (DataRow row in dt2.Rows)
            {
                codes.Add(
                        new ProductCode
                        {
                            ProductID = Convert.ToInt32(row["ID"]),
                            ProductCodeName = row["ProductCode"].ToString()
                        }
                    );
            }

            return codes;
        }


        public List<ProductCode> GetCodesForBP()
        {
            List<ProductCode> codes = new List<ProductCode>();

            DataTable dt = db.GetData("SELECT * FROM ProductCode WHERE Enabledd = 'Y' AND UsedIn = 4", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                codes.Add(
                        new ProductCode
                        {
                            ProductID = Convert.ToInt32(row["ID"]),
                            ProductCodeName = row["ProductCode"].ToString()
                        }
                    );
            }

            return codes;
        }

        public List<Product> GetProducts()
        {
            List<Product> products = new List<Product>();

            DataTable dt = db.GetData("SELECT * FROM Product WHERE ProductID = 1 OR ProductID = 2", null, CommandType.Text);

            foreach(DataRow row in dt.Rows)
            {
                products.Add(
                        new Product
                        {
                            ProductID = Convert.ToInt32(row["ProductID"]),
                            EnglishTitle = row["EnglishTitle"].ToString()
                        }
                    );
            }

            return products;
        }

        public List<Product> GetProductsFromProdCodeName(string strProdCode)
        {
            List<Product> products = new List<Product>();

            int Prod_ID = (int)db.GetValue($"SELECT ProductID FROM ProductCode WHERE ID = {Convert.ToInt32(strProdCode)}", null, CommandType.Text);

            DataTable dt = db.GetData($"SELECT * FROM Product WHERE ProductID = {Prod_ID}", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                products.Add(
                        new Product
                        {
                            ProductID = Convert.ToInt32(row["ProductID"]),
                            EnglishTitle = row["EnglishTitle"].ToString()
                        }
                    );
            }

            DataTable dt2 = db.GetData("SELECT * FROM Product WHERE ProductID = 1 OR ProductID = 2 ", null, CommandType.Text);

            foreach (DataRow row in dt2.Rows)
            {
                if (Convert.ToInt32(row["ProductID"]) != Prod_ID )
                {
                    products.Add(
                            new Product
                            {
                                ProductID = Convert.ToInt32(row["ProductID"]),
                                EnglishTitle = row["EnglishTitle"].ToString()
                            }
                        );
                }

            }

            return products;
        }
    }
}
