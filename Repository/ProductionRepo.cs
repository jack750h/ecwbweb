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
    public class ProductionRepo
    {
        private DataAccess db;

        public ProductionRepo()
        {
            db = new DataAccess();
        }

        public bool DeleteBin(int prodID, string username, string ip)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProductionID", SqlDbType.VarChar, int.MaxValue, prodID, ParameterDirection.Input),
                new ParmStruct("@DateTime", SqlDbType.DateTime, 0, DateTime.Now, ParameterDirection.Input),
                new ParmStruct("@Username", SqlDbType.VarChar, 50, username, ParameterDirection.Input),
                new ParmStruct("@Action", SqlDbType.VarChar, 50, $"DELETE Bin with Production ID {prodID}", ParameterDirection.Input),
                new ParmStruct("@IP", SqlDbType.VarChar, 50, ip, ParameterDirection.Input),

            };

            return db.SendData("spDeleteBinByProductionID", parms) > 0;
        }

        #region By-Product
        public SeasonTotal GetByProductSeasonTotals(string year)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 10, year, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetByProductSeasonTotals", parms);

            return new SeasonTotal
            {
                Gross = Convert.ToDecimal(dt.Rows[0]["Gross"]),
                Tare = Convert.ToDecimal(dt.Rows[0]["Tare"]),
                Net = Convert.ToDecimal(dt.Rows[0]["Net"])
            };
        }

        public List<ByProductTotals> GetByProductTotals(string year)
        {
            List<ByProductTotals> totals = new List<ByProductTotals>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 10, year, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetByProductTotalProduced", parms);

            foreach(DataRow row in dt.Rows)
            {
                totals.Add(
                        PopulateByProductTotalsObj(row)
                    );
            }

            return totals;
        }

        public List<ByProductTotals> GetByProductShipped(string year)
        {
            List<ByProductTotals> totals = new List<ByProductTotals>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 10, year, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetByProductTotalShipped", parms);

            foreach (DataRow row in dt.Rows)
            {
                totals.Add(
                        PopulateByProductTotalsObj(row)
                    );
            }

            return totals;
        }

        public List<ByProductTotals> GetByProductAvailable(string year)
        {
            List<ByProductTotals> totals = new List<ByProductTotals>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 10, year, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetByProductTotalAvailable", parms);

            foreach (DataRow row in dt.Rows)
            {
                totals.Add(
                        PopulateByProductTotalsObj(row)
                    );
            }

            return totals;
        }

        public List<ProductionTracker> GetByProductInfo()
        {
            List<ProductionTracker> productionTrackers = new List<ProductionTracker>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 10, DateTime.Now.Year, ParameterDirection.Input),
                new ParmStruct("@Month", SqlDbType.VarChar, 10, DateTime.Now.Month.ToString().PadLeft(2, '0'), ParameterDirection.Input),
                new ParmStruct("@Day", SqlDbType.VarChar, 10, DateTime.Now.Day.ToString().PadLeft(2, '0'), ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetByProductInfo", parms);

            foreach (DataRow row in dt.Rows)
            {
                productionTrackers.Add(PopulateProductionTrackerObj(row));
            }

            return productionTrackers;
        }

        public List<ProductionTracker> GetByProductInfoByBin(string binID)
        {
            List<ProductionTracker> production = new List<ProductionTracker>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BinNo", SqlDbType.VarChar, 20, binID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetByProductInfoByBin", parms);

            foreach (DataRow row in dt.Rows)
            {
                production.Add(PopulateProductionTrackerObj(row));
            }

            return production;
        }

        public List<ProductionTracker> GetByProductInfoByLotNumber(string lotNumber)
        {
            List<ProductionTracker> productionTrackers = new List<ProductionTracker>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LotNumber", SqlDbType.VarChar, 10, lotNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetByProductInfoByLotNumber", parms);

            foreach (DataRow row in dt.Rows)
            {
                productionTrackers.Add(PopulateProductionTrackerObj(row));
            }

            return productionTrackers;
        }

        public List<ProductionTracker> GetByProductInfoByDates(DateTime startDate, DateTime endDate)
        {
            List<ProductionTracker> productionTrackers = new List<ProductionTracker>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetByProductInfoByDates", parms);

            foreach (DataRow row in dt.Rows)
            {
                productionTrackers.Add(PopulateProductionTrackerObj(row));
            }

            return productionTrackers;
        }

        public List<ProductionTracker> GetByProductInfoByDatesAndCode(DateTime startDate, DateTime endDate, string productCode)
        {
            List<ProductionTracker> productionTrackers = new List<ProductionTracker>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input),
                new ParmStruct("@PCode", SqlDbType.VarChar, 50, productCode, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetByProductInfoByDatesAndCode", parms);

            foreach (DataRow row in dt.Rows)
            {
                productionTrackers.Add(PopulateProductionTrackerObj(row));
            }

            return productionTrackers;
        }

        public List<ProductionTracker> GetByProductCode(string productcode)
        {
            List<ProductionTracker> productionTrackers = new List<ProductionTracker>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PCode", SqlDbType.VarChar, 50, productcode, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetByProductInfoByCode", parms);

            foreach (DataRow row in dt.Rows)
            {
                productionTrackers.Add(PopulateProductionTrackerObj(row));
            }

            return productionTrackers;
        }

        private static ByProductTotals PopulateByProductTotalsObj(DataRow row)
        {
            return new ByProductTotals
            {
                Gross = Convert.ToDecimal(row["Gross"]),
                Tare = Convert.ToDecimal(row["Tare"]),
                Net = Convert.ToDecimal(row["Net"]),
                Amount = Convert.ToInt32(row["Amount"]),
                ProductCode = row["ProductCode"].ToString()
            };
        }
        #endregion

        #region Production
        public SeasonTotal GetProductionSeasonTotals(string year)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 10, year, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductionSeasonTotals", parms);

            return new SeasonTotal
            {
                Gross = Convert.ToDecimal(dt.Rows[0]["Gross"]),
                Tare = Convert.ToDecimal(dt.Rows[0]["Tare"]),
                Net = Convert.ToDecimal(dt.Rows[0]["Net"])
            };
        }

        public int GetProduced(string year)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 10, year, ParameterDirection.Input)
            };

            return (int)db.GetValue($"spGetProduced", parms);
        }

        public int GetShipped(string year)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 10, year, ParameterDirection.Input)
            };

            return (int)db.GetValue($"spGetShipped", parms);
        }

        public int GetAvailable(string year)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 10, year, ParameterDirection.Input)
            };

            return (int)db.GetValue($"spGetAvailable", parms);
        }

        public List<ProductionTracker> GetProductionTrackerInfoByProdID(int prodID)
        {
            List<ProductionTracker> production = new List<ProductionTracker>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProdID", SqlDbType.Int, 0, prodID, 
                ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductionTrackerInfoByProdID", parms);

            foreach (DataRow row in dt.Rows)
            {
                production.Add(PopulateProductionTrackerObj(row));
            }

            return production;
        }
        public List<ProductionTracker> GetProductionTrackerInfoByBin(string binID)
        {
            List<ProductionTracker> production = new List<ProductionTracker>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BinNo", SqlDbType.VarChar, 20, binID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductionTrackerInfoByBin", parms);

            foreach (DataRow row in dt.Rows)
            {
                production.Add(PopulateProductionTrackerObj(row));
            }

            return production;
        }

        public List<ProductionTracker> GetProductionTrackerInfo()
        {
            List<ProductionTracker> productionTrackers = new List<ProductionTracker>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 4, DateTime.Now.Year.ToString(), ParameterDirection.Input),
                new ParmStruct("@Month", SqlDbType.VarChar, 2, DateTime.Now.Month.ToString().PadLeft(2, '0'), ParameterDirection.Input),
                new ParmStruct("@Day", SqlDbType.VarChar, 2, DateTime.Now.Day.ToString().PadLeft(2, '0'), ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductionTrackerInfo", parms);

            foreach (DataRow row in dt.Rows)
            {
                productionTrackers.Add(PopulateProductionTrackerObj(row));
            }

            return productionTrackers;
        }

        public List<ProductionTracker> GetProductionTrackerInfoByCust(int customerID)
        {
            List<ProductionTracker> productionTrackers = new List<ProductionTracker>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CustomerID", SqlDbType.Int, 0, customerID, ParameterDirection.Input),
            };

            DataTable dt = db.GetData("spGetProductionTrackerInfoByCust", parms);

            foreach (DataRow row in dt.Rows)
            {
                productionTrackers.Add(PopulateProductionTrackerObj(row));
            }

            return productionTrackers;
        }

        public List<ProductionTracker> GetProductionTrackerInfoByLotNumber(string lotNumber)
        {
            List<ProductionTracker> productionTrackers = new List<ProductionTracker>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LotNumber", SqlDbType.VarChar, 10, lotNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductionTrackerInfoByLotNumber", parms);

            foreach (DataRow row in dt.Rows)
            {
                productionTrackers.Add(PopulateProductionTrackerObj(row));
            }

            return productionTrackers;
        }

        public List<ProductionTracker> GetProductionTrackerInfoByDates(DateTime startDate, DateTime endDate)
        {
            List<ProductionTracker> productionTrackers = new List<ProductionTracker>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductionTrackerInfoByDates", parms);

            foreach (DataRow row in dt.Rows)
            {
                productionTrackers.Add(PopulateProductionTrackerObj(row));
            }

            return productionTrackers;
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
        #endregion
    }
}
