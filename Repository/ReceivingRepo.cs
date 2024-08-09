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
    public class ReceivingRepo
    {
        private DataAccess db;

        public ReceivingRepo()
        {
            db = new DataAccess();
        }

        public bool DeleteReceivingRecord(string serialNo, string username)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@SerialNo", SqlDbType.VarChar, 20, serialNo, ParameterDirection.Input),
                new ParmStruct("@DateTime", SqlDbType.DateTime, 20, serialNo, ParameterDirection.Input),
                new ParmStruct("@Username", SqlDbType.VarChar, 50, username, ParameterDirection.Input),
                new ParmStruct("@Action", SqlDbType.VarChar, 50, $"DELETE SerialNo {serialNo}", ParameterDirection.Input),
            };

            return db.SendData("spDeleteReceivingScaleInfo", parms) > 0;
        }

        public SeasonTotal GetReceivingScaleSeasonTotals(string year)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 10, year, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetReceivingScaleSeasonTotals", parms);

            return new SeasonTotal
            {
                Gross = Convert.ToDecimal(dt.Rows[0]["Gross"]),
                Tare = Convert.ToDecimal(dt.Rows[0]["Tare"]),
                Net = Convert.ToDecimal(dt.Rows[0]["Net"])
            };
        }

        public List<ReceivingScale> GetReceivingScaleInfo()
        {
            List<ReceivingScale> receivingScales = new List<ReceivingScale>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 10, DateTime.Now.Year, ParameterDirection.Input),
                new ParmStruct("@Month", SqlDbType.VarChar, 10, DateTime.Now.Month.ToString().PadLeft(2, '0'), ParameterDirection.Input),
                new ParmStruct("@Day", SqlDbType.VarChar, 10, DateTime.Now.Day.ToString().PadLeft(2, '0'), ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetReceivingScaleInfo", parms);

            foreach (DataRow row in dt.Rows)
            {
                receivingScales.Add(PopulateReceivingScaleInfoObj(row));
            }

            return receivingScales;
        }
        public List<ReceivingScale> GetReceivingScaleInfoByDates(DateTime startDate, DateTime endDate)
        {
            List<ReceivingScale> receivingScales = new List<ReceivingScale>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetReceivingScaleInfoByDates", parms);

            foreach (DataRow row in dt.Rows)
            {
                receivingScales.Add(PopulateReceivingScaleInfoObj(row));
            }

            return receivingScales;
        }

        public List<ReceivingScale> GetReceivingScaleInfoByLotNumber(string lotNumber)
        {
            List<ReceivingScale> receivingScales = new List<ReceivingScale>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LotNumber", SqlDbType.VarChar, 10, lotNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetReceivingScaleInfoByLotNumber", parms);

            foreach (DataRow row in dt.Rows)
            {
                receivingScales.Add(PopulateReceivingScaleInfoObj(row));
            }

            return receivingScales;
        }

        public ReceivingScale GetReceivingScaleLotByLotNumber(string lotNumber)
        {

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LotNumber", SqlDbType.VarChar, 10, lotNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetReceivingScaleInfoByLotNumber", parms);


            return PopulateReceivingScaleInfoObj(dt.Rows[0]);
        }

        public List<ReceivingScale> GetReceivingScaleInfoBySupplier(int supplierID)
        {
            List<ReceivingScale> receivingScales = new List<ReceivingScale>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@SupplierID", SqlDbType.Int, 0, supplierID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetReceivingScaleInfoBySupplier", parms);

            foreach (DataRow row in dt.Rows)
            {
                receivingScales.Add(PopulateReceivingScaleInfoObj(row));
            }

            return receivingScales;
        }

        private static ReceivingScale PopulateReceivingScaleInfoObj(DataRow row)
        {
            ReceivingScale data = new ReceivingScale();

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
            if (row.IsNull("DeviceID"))
                data.DeviceID = 0;
            else
                data.DeviceID = Convert.ToInt32(row["DeviceID"]);
            if (row.IsNull("LotNo"))
                data.LotNo = "";
            else
                data.LotNo = row["LotNo"].ToString();
            if (row.IsNull("SerialNo"))
                data.SerialNo = "";
            else
                data.SerialNo = row["SerialNo"].ToString();
            if (row.IsNull("CarrierID"))
                data.CarrierID = 0;
            else
                data.CarrierID = Convert.ToInt32(row["CarrierID"]);
            if (row.IsNull("CarrierName"))
                data.CarrierName = "";
            else
                data.CarrierName = row["CarrierName"].ToString();
            if (row.IsNull("SupplierID"))
                data.SupplierID = 0;
            else
                data.SupplierID = Convert.ToInt32(row["SupplierID"]);
            if (row.IsNull("SupplierName"))
                data.SupplierName = "";
            else
                data.SupplierName = row["SupplierName"].ToString();
            if (row.IsNull("ProductID"))
                data.ProductID = 0;
            else
                data.ProductID = Convert.ToInt32(row["ProductID"]);
            if (row.IsNull("ProductName"))
                data.ProductName = "";
            else
                data.ProductName = row["ProductName"].ToString();
            if (row.IsNull("BlueTotesOrSmallBin"))
                data.BlueTotesOrSmallBins = "";
            else
                data.BlueTotesOrSmallBins = row["BlueTotesOrSmallBin"].ToString();
            if (row.IsNull("QuantityTotesBins"))
                data.QuantityTotesBins = 0;
            else
                data.QuantityTotesBins = Convert.ToInt32(row["QuantityTotesBins"]);
            if (row.IsNull("Status"))
                data.Status = 0;
            else
                data.Status = Convert.ToInt32(row["Status"]);
            if (row.IsNull("RecDateTime"))
                data.RecDateTime = DateTime.Now;
            else
                data.RecDateTime = Convert.ToDateTime(row["RecDateTime"]);
            if (row.IsNull("InsDateTime"))
                data.InsDateTime = DateTime.Now;
            else
                data.InsDateTime = Convert.ToDateTime(row["InsDateTime"]);
            if (row.IsNull("PalletWeight"))
                data.PalletWeight = 0.00m;
            else
                data.PalletWeight = Convert.ToDecimal(row["PalletWeight"]);

            return data;
        }

        public bool EditLot(ReceivingScale info, int pSupplierID, int pCarrierID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LotNo", SqlDbType.VarChar, 20, info.LotNo, ParameterDirection.Input),
                new ParmStruct("@SupplierID", SqlDbType.Int, 0, pSupplierID, ParameterDirection.Input),
                new ParmStruct("@CarrierID", SqlDbType.Int, 0, pCarrierID, ParameterDirection.Input)
            };

            return db.SendData("spEditReceivingLot", parms) > 0;
        }
    }
}
