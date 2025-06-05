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

        public List<ProductionTracker> GetDeletedProductionTrackerInfo()
        {
            List<ProductionTracker> productionTrackers = new List<ProductionTracker>();

            DataTable dt = db.GetData("spGetDeletedProductionTrackerInfo");

            foreach (DataRow row in dt.Rows)
            {
                productionTrackers.Add(PopulateProductionTrackerObj(row));
            }

            return productionTrackers;
        }

        public bool RestoreProductionTrackerInfo(List<int> productionIDs, string username, string ip)
        {
            string idString = string.Join(",", productionIDs);

            string actionText = productionIDs.Count == 1
                ? $"RESTORE ProdID {idString}"
                : $"RESTORE ProdIDs {idString}";

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductionIDs", SqlDbType.VarChar, int.MaxValue, idString, ParameterDirection.Input),
                new ParmStruct("@DateTime", SqlDbType.DateTime, 0, DateTime.Now, ParameterDirection.Input),
                new ParmStruct("@Username", SqlDbType.VarChar, 50, username, ParameterDirection.Input),
                new ParmStruct("@Action", SqlDbType.VarChar, 50, actionText, ParameterDirection.Input),
                new ParmStruct("@IP", SqlDbType.VarChar, 50, ip, ParameterDirection.Input),

            };

            return db.SendData("spRestoreProductionTrackerInfo", parms) > 0;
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
    }
}
