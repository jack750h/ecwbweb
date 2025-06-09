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
    public class RecycleBinRepo
    {
        private DataAccess db;

        public RecycleBinRepo()
        {
            db = new DataAccess();
        }

        public List<ProductionTracker> GetDeletedProductionBins()
        {
            List<ProductionTracker> productionTrackers = new List<ProductionTracker>();

            DataTable dt = db.GetData("spGetDeletedProductionBins");

            foreach (DataRow row in dt.Rows)
            {
                productionTrackers.Add(PopulateProductionTrackerObj(row));
            }

            return productionTrackers;
        }

        public List<ProductionTracker> GetDeletedProductionBinByProdID(int prodID)
        {
            List<ProductionTracker> production = new List<ProductionTracker>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProdID", SqlDbType.Int, 0, prodID,
                ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetDeletedProductionBinByProdID", parms);

            foreach (DataRow row in dt.Rows)
            {
                production.Add(PopulateProductionTrackerObj(row));
            }

            return production;
        }
        public List<Production30Pound> GetDeletedProduction30PoundPallets()
        {
            List<Production30Pound> productions = new List<Production30Pound>();

            DataTable dt = db.GetData("spGetDeletedProduction30PoundPallets");

            foreach (DataRow row in dt.Rows)
            {
                productions.Add(PopulateProduction30PoundObj(row));
            }

            return productions;
        }
        public List<Production30Pound> GetDeletedProduction30PoundPalletByID(int id)
        {
            List<Production30Pound> productions = new List<Production30Pound>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ID", SqlDbType.Int, 0, id,
                ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetDeletedProduction30PoundPalletByID", parms);

            foreach (DataRow row in dt.Rows)
            {
                productions.Add(PopulateProduction30PoundObj(row));
            }

            return productions;
        }
        public bool RestoreBin(int prodID, string username, string ip)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductionID", SqlDbType.VarChar, int.MaxValue, prodID, ParameterDirection.Input),
                new ParmStruct("@DateTime", SqlDbType.DateTime, 0, DateTime.Now, ParameterDirection.Input),
                new ParmStruct("@Username", SqlDbType.VarChar, 50, username, ParameterDirection.Input),
                new ParmStruct("@Action", SqlDbType.VarChar, 50, $"RESTORE Bin with ProductionID {prodID}", ParameterDirection.Input),
                new ParmStruct("@IP", SqlDbType.VarChar, 50, ip, ParameterDirection.Input),

            };

            return db.SendData("spRestoreBin", parms) > 0;
        }

        public bool RestorePallete(int id, string username, string ip)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ID", SqlDbType.VarChar, int.MaxValue, id, ParameterDirection.Input),
                new ParmStruct("@DateTime", SqlDbType.DateTime, 0, DateTime.Now, ParameterDirection.Input),
                new ParmStruct("@Username", SqlDbType.VarChar, 50, username, ParameterDirection.Input),
                new ParmStruct("@Action", SqlDbType.VarChar, 50, $"RESTORE Pallete with Production30PoundID {id}", ParameterDirection.Input),
                new ParmStruct("@IP", SqlDbType.VarChar, 50, ip, ParameterDirection.Input),

            };

            return db.SendData("spRestorePallete", parms) > 0;
        }

        private static ProductionTracker PopulateProductionTrackerObj(DataRow row)
        {
            ProductionTracker data = new ProductionTracker();

            if (row.IsNull("ProductionID"))
                data.ProductionID = 0;
            else
                data.ProductionID = Convert.ToInt32(row["ProductionID"]);
            if (row.IsNull("RecNo"))
                data.RecNo = 0;
            else
                data.RecNo = Convert.ToInt32(row["RecNo"]);
            if (row.IsNull("ProductName"))
                data.ProductName = "";
            else
                data.ProductName = row["ProductName"].ToString();
            if (row.IsNull("CustomerName"))
                data.CustomerName = "";
            else
                data.CustomerName = row["CustomerName"].ToString();
            if (row.IsNull("SupplierName"))
                data.SupplierName = "";
            else
                data.SupplierName = row["SupplierName"].ToString();
            if (row.IsNull("Gross"))
                data.Gross = 0.00m;
            else
                data.Gross = Convert.ToDecimal(row["Gross"]);
            if (row.IsNull("Net"))
                data.Net = 0.00m;
            else
                data.Net = Convert.ToDecimal(row["Net"]);
            if (row.IsNull("Tare"))
                data.Tare = 0.00m;
            else
                data.Tare = Convert.ToDecimal(row["Tare"]);
            if (row.IsNull("TotalBox"))
                data.TotalBox = 0;
            else
                data.TotalBox = Convert.ToInt32(row["TotalBox"]);
            if (row.IsNull("TransNo"))
                data.TransNo = "";
            else
                data.TransNo = row["TransNo"].ToString();
            if (row.IsNull("LotNo"))
                data.LotNo = "";
            else
                data.LotNo = row["LotNo"].ToString();
            if (row.IsNull("BinID"))
                data.BinID = "";
            else
                data.BinID = row["BinID"].ToString();
            if (row.IsNull("RecDateTime"))
                data.RecDateTime = DateTime.Now;
            else
                data.RecDateTime = Convert.ToDateTime(row["RecDateTime"]);
            if (row.IsNull("Shipped"))
                data.Shipped = false;
            else
                data.Shipped = Convert.ToBoolean(row["Shipped"]);
            if (row.IsNull("PCodeName"))
                data.ProductCode = "";
            else
                data.ProductCode = row["PCodeName"].ToString();
            if (row.IsNull("rDate"))
                data.rDate = "";
            else
                data.rDate = row["rDate"].ToString();
            if (row.IsNull("rTime"))
                data.rTime = "";
            else
                data.rTime = row["rTime"].ToString();
            if (row.IsNull("OrderNo"))
                data.OrderNo = "";
            else
                data.OrderNo = row["OrderNo"].ToString();
            if (row.IsNull("OrderBatch"))
                data.OrderLotNo = "";
            else
                data.OrderLotNo = row["OrderBatch"].ToString();
            if (row.IsNull("CreatedDate"))
                data.CreatedDate = null;
            else
                data.CreatedDate = Convert.ToDateTime(row["CreatedDate"]);
            if (row.IsNull("ShippedDate"))
                data.ShippedDate = null;
            else
                data.ShippedDate = Convert.ToDateTime(row["ShippedDate"]);
            if (row.IsNull("TrailerNumber"))
                data.TrailerNumber = "";
            else
                data.TrailerNumber = row["TrailerNumber"].ToString();

            return data;
        }

        private Production30Pound PopulateProduction30PoundObj(DataRow row)
        {
            Production30Pound data = new Production30Pound();

            if (row.IsNull("ID"))
                data.ID = 0;
            else
                data.ID = Convert.ToInt32(row["ID"]);
            if (row.IsNull("LotNo"))
                data.LotNo = "";
            else
                data.LotNo = row["LotNo"].ToString();
            if (row.IsNull("PalletNo"))
                data.PalletNo = 0;
            else
                data.PalletNo = Convert.ToInt64(row["PalletNo"]);
            if (row.IsNull("OrderNo"))
                data.OrderNo = "";
            else
                data.OrderNo = row["OrderNo"].ToString();
            if (row.IsNull("BatchNo"))
                data.BatchNo = "";
            else
                data.BatchNo = row["BatchNo"].ToString();
            if (row.IsNull("Gross"))
                data.Gross = 0.00m;
            else
                data.Gross = Convert.ToDecimal(row["Gross"]);
            if (row.IsNull("Tare"))
                data.Tare = 0.00m;
            else
                data.Tare = Convert.ToDecimal(row["Tare"]);
            if (row.IsNull("Net"))
                data.Net = 0.00m;
            else
                data.Net = Convert.ToDecimal(row["Net"]);
            if (row.IsNull("NumCases"))
                data.NumCases = 0;
            else
                data.NumCases = Convert.ToInt32(row["NumCases"]);
            if (row.IsNull("Unit"))
                data.Unit = "";
            else
                data.Unit = row["Unit"].ToString();
            if (row.IsNull("RecDateTime"))
                data.RecDateTime = DateTime.Now;
            else
                data.RecDateTime = Convert.ToDateTime(row["RecDateTime"]);
            if (row.IsNull("InsDateTime"))
                data.InsDateTime = DateTime.Now;
            else
                data.InsDateTime = Convert.ToDateTime(row["InsDateTime"]);
            if (row.IsNull("StateCode"))
                data.StateCode = 0;
            else
                data.StateCode = Convert.ToInt32(row["StateCode"]);
            if (row.IsNull("PCodeName"))
                data.ProductCode = "";
            else
                data.ProductCode = row["PCodeName"].ToString();
            if (row.IsNull("BoxName"))
                data.BoxSize = "";
            else
                data.BoxSize = row["BoxName"].ToString();

            return data;
        }
    }
}
