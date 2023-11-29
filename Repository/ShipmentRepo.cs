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
    public class ShipmentRepo
    {
        private readonly DataAccess db;

        public ShipmentRepo()
        {
            db = new DataAccess();
        }

        public List<TrailerNumber> GetTrailerNumbers()
        {
            List<TrailerNumber> info = new List<TrailerNumber>();

            DataTable dt = db.GetData("spGetTrailerNumbers");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(new TrailerNumber { TrailerNo = row["TrailerNumber"].ToString() });
            }

            return info;
        }

        public List<Shipment> GetShipmentInformation(string trailerNumber)
        {
            List<Shipment> info = new List<Shipment>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@TrailerNumber", SqlDbType.VarChar, 50, trailerNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetShipmentInformation", parms);

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateShipmentObj(row));
            }

            return info;
        }

        public Shipment GetShipmentDetails(string trailerNumber)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@TrailerNumber", SqlDbType.VarChar, 50, trailerNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetShipmentDetails", parms);

            Shipment info = new Shipment
            {
                TrailerNumber = dt.Rows[0]["TrailerNumber"].ToString(),
                BolNumber = dt.Rows[0]["BolNumber"].ToString()
            };

            return info;
        }

        public bool AddItemToShipment(string scan, string trailerNo, string bolNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Scan", SqlDbType.VarChar, 10, scan, ParameterDirection.Input),
                new ParmStruct("@TrailerNumber", SqlDbType.VarChar, 50, trailerNo, ParameterDirection.Input),
                new ParmStruct("@BOLNo", SqlDbType.VarChar, 50, bolNo, ParameterDirection.Input)
            };

            return db.SendData("spAddItemToShipment", parms) > 0;
        }

        public bool CreateShipment(Shipment info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@TrailerNumber", SqlDbType.VarChar, 50, info.TrailerNumber, ParameterDirection.Input),
                new ParmStruct("@CustomerID", SqlDbType.Int, 0, info.CustomerID, ParameterDirection.Input),
                new ParmStruct("@ContainerTareWeight", SqlDbType.Decimal, 0, info.ContainerTareWeight, ParameterDirection.Input),
                new ParmStruct("@SealNumber", SqlDbType.VarChar, 50, info.SealNumber, ParameterDirection.Input),
                new ParmStruct("@TempuratureMonitorNumber", SqlDbType.VarChar, 50, info.TemperatureMonitorNumber, ParameterDirection.Input),
                new ParmStruct("@BolNo", SqlDbType.VarChar, 50, info.BolNumber, ParameterDirection.Input),
                new ParmStruct("@Scan", SqlDbType.VarChar, 50, info.Scan, ParameterDirection.Input)
            };

            return db.SendData("spCreateShipmentWithScan", parms) > 0;
        }

        public int GetScanCount(string barcode)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Barcode", SqlDbType.VarChar, 10, barcode, ParameterDirection.Input),
            };

            return (int)db.GetValue("spGetBarcodeCount", parms);
        }

        public int ValidateScan(string barcode)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Barcode", SqlDbType.VarChar, 10, barcode, ParameterDirection.Input),
            };

            return (int)db.GetValue("spGetBinPalletCount", parms);
        }

        public bool QueueForReprint(string trailerNumber)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@TrailerNo", SqlDbType.VarChar, 50, trailerNumber, ParameterDirection.Input)
            };

            return db.SendData("spQueueForReprint", parms) > 0;
        }

        private static Shipment PopulateShipmentObj(DataRow row)
        {
            return new Shipment
            {
                InfoID = Convert.ToInt32(row["InfoID"]),
                TrailerNumber = row["TrailerNumber"].ToString(),
                CustomerID = Convert.ToInt32(row["CustomerID"]),
                CustomerName = row["Name"].ToString(),
                ContainerTareWeight = Convert.ToDecimal(row["ContainerTareWeight"]),
                SealNumber = row["SealNumber"].ToString(),
                TemperatureMonitorNumber = row["TemperatureMonitorNumber"].ToString(),
                BolNumber = row["BolNumber"].ToString(),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                Completed = Convert.ToInt32(row["Completed"]),
                ScanID = Convert.ToInt32(row["ScanID"]),
                Scan = row["Scan"].ToString(),
                ScannedAt = Convert.ToDateTime(row["ScannedAt"])
            };
        }

        //#region OldCode
        //public List<string> GetOutgoingTrailerNumbers()
        //{
        //    List<string> trailerNumbers = new List<string>();

        //    DataTable dt = db.GetData("SELECT DISTINCT UPPER(TrailerNo) AS TrailerNo FROM OutgoingLoadsAndDetails", null, CommandType.Text);

        //    foreach (DataRow row in dt.Rows)
        //    {
        //        trailerNumbers.Add(
        //                row["TrailerNo"].ToString()
        //            );
        //    }

        //    return trailerNumbers;
        //}

        //public List<string> GetOutgoingOrderNumbers()
        //{
        //    List<string> trailerNumbers = new List<string>();

        //    DataTable dt = db.GetData("SELECT DISTINCT UPPER(Orders.OrderNo) AS OrderNo FROM Orders INNER JOIN Production30Pound ON Production30Pound.OrderNo = Orders.OrderNo WHERE OrderCompleted = 'Y' AND StateCode = 1", null, CommandType.Text);

        //    foreach (DataRow row in dt.Rows)
        //    {
        //        trailerNumbers.Add(
        //                row["OrderNo"].ToString()
        //            );
        //    }

        //    return trailerNumbers;
        //}

        //public int GetTransNo(string trailerNo)
        //{
        //    return Convert.ToInt32(db.GetValue($"SELECT TOP 1 TransNo FROM OutgoingLoadsAndDetails WHERE TrailerNo = '{trailerNo}'", null, CommandType.Text));
        //}

        //public List<int> GetOrderTransNo(string orderNo)
        //{
        //    List<string> trailers = new List<string>();
        //    List<int> trans = new List<int>();

        //    DataTable dt = db.GetData($"SELECT DISTINCT TrailerNo FROM Outgoing30PoundData WHERE OrderNo = '{orderNo}'", null, CommandType.Text);

        //    foreach (DataRow row in dt.Rows)
        //    {
        //        trailers.Add(row["TrailerNo"].ToString());
        //    }

        //    foreach (string trailer in trailers)
        //    {
        //        DataTable dtTran = db.GetData($"SELECT DISTINCT TransNo FROM PrintItems2 WHERE TrailerNo = '{trailer}'", null, CommandType.Text);

        //        foreach (DataRow row in dtTran.Rows)
        //        {
        //            trans.Add(Convert.ToInt32(row["TransNo"]));
        //        }
        //    }

        //    return trans;
        //}

        //public bool QueueForReprint(int transNo)
        //{
        //    return db.SendData($"UPDATE PrintTable2 SET ReadyToPrint = 'Y' WHERE TransNo = {transNo}", null, CommandType.Text) > 0;
        //}

        //public List<Outgoing> GetOutgoingDetails(string trailerNo)
        //{
        //    List<Outgoing> outgoingData = new List<Outgoing>();

        //    List<ParmStruct> parms = new List<ParmStruct>
        //    {
        //        new ParmStruct("@TrailerNo", SqlDbType.VarChar, 20, trailerNo, ParameterDirection.Input)
        //    };

        //    DataTable dt = db.GetData("spGetOutgoingDetails", parms);

        //    foreach (DataRow row in dt.Rows)
        //    {
        //        Outgoing data = new Outgoing
        //        {
        //            TransNo = Convert.ToInt32(row["TransNo"]),
        //            insDateTime = Convert.ToDateTime(row["insDateTime"]),
        //            SealNo = row["SealNo"].ToString(),
        //            TempNo = row["TempNo"].ToString(),
        //            BOLNo = row["BOLNo"].ToString(),
        //            PalletNo = row["PalletNo"].ToString(),
        //            TrailerNo = row["TrailerNo"].ToString(),
        //            CustomerID = Convert.ToInt32(row["CustomerID"]),
        //            Name = row["Name"].ToString(),
        //            LotNo = row["LotNo"].ToString(),
        //            TotalBox = Convert.ToInt32(row["TotalBox"])
        //        };

        //        if (row.IsNull("ContainerTareWeight"))
        //            data.ContainerTareWeight = 0.00m;
        //        else
        //            data.ContainerTareWeight = Convert.ToDecimal(row["ContainerTareWeight"]);

        //        outgoingData.Add(data);
        //    }

        //    return outgoingData;
        //}

        //public string GetShippedDate(int transNo)
        //{
        //    return Convert.ToDateTime(db.GetValue($"SELECT TOP 1 insDateTime FROM PrintTable2 WHERE TransNo = {transNo}", null, CommandType.Text)).ToString("dd, MMMM yyyy");
        //}

        //public List<Outgoing30Pound> GetOutgoing30PoundData(string orderNo)
        //{
        //    List<Outgoing30Pound> data = new List<Outgoing30Pound>();

        //    List<ParmStruct> parms = new List<ParmStruct>
        //    {
        //        new ParmStruct("@OrderNo", SqlDbType.VarChar, 20, orderNo, ParameterDirection.Input)
        //    };

        //    DataTable dt = db.GetData("spGetOutgoing30Details", parms);

        //    foreach (DataRow row in dt.Rows)
        //    {
        //        Outgoing30Pound thing = new Outgoing30Pound
        //        {
        //            PalletNo = row["PalletNo"].ToString(),
        //            RecDateTime = Convert.ToDateTime(row["RecDateTime"]),
        //            TrailerNo = row["TrailerNo"].ToString(),
        //            OrderNo = row["OrderNo"].ToString(),
        //            NumCases = Convert.ToInt32(row["NumCases"]),
        //            CustomerID = Convert.ToInt32(row["CustomerID"]),
        //            CustomerName = row["CustomerName"].ToString(),
        //            ProductCode = Convert.ToInt32(row["ProductCode"]),
        //            ProductCodeName = row["ProductCodeName"].ToString()
        //        };

        //        List<ParmStruct> parmsas = new List<ParmStruct>
        //        {
        //            new ParmStruct("@PalletNo", SqlDbType.VarChar, 20, thing.PalletNo, ParameterDirection.Input)
        //        };

        //        DataTable dtLots = db.GetData("spGetBinsForPallet", parmsas);

        //        thing.LotNumbers = new List<string>();

        //        foreach (DataRow roww in dtLots.Rows)
        //        {
        //            thing.LotNumbers.Add(roww["BinNo"].ToString());
        //        }

        //        data.Add(thing);
        //    }

        //    return data;
        //}

        //public int GetTotalBoxCount(string trailerNo)
        //{
        //    List<ParmStruct> parms = new List<ParmStruct>
        //    {
        //        new ParmStruct("@TrailerNo", SqlDbType.VarChar, 20, trailerNo, ParameterDirection.Input)
        //    };

        //    return (int)db.GetValue("spGetTotalBoxCountForOrder", parms);
        //}

        //public List<string> GetWhatsOnShipment(string trailerNumber)
        //{
        //    List<string> pallets = new List<string>();

        //    DataTable dt = db.GetData($"SELECT PalletNo FROM PrintItems2 WHERE TrailerNo = '{trailerNumber}'", null, CommandType.Text);

        //    foreach (DataRow row in dt.Rows)
        //    {
        //        pallets.Add(
        //                row["PalletNo"].ToString()
        //            );
        //    }

        //    return pallets;
        //}

        //public List<Trailer> GetTrailerNumbers()
        //{
        //    List<Trailer> trailers = new List<Trailer>();

        //    DataTable dt = db.GetData("SELECT DISTINCT TransNo, CONCAT(TrailerNo, ' - ', FORMAT(insDateTime, 'dddd, MMMM dd, yyyy')) AS TrailerNo FROM PrintItems2 ORDER BY TransNo DESC", null, CommandType.Text);

        //    foreach (DataRow row in dt.Rows)
        //    {
        //        trailers.Add(
        //                new Trailer
        //                {
        //                    TransNo = Convert.ToInt32(row["TransNo"]),
        //                    TrailerNo = row["TrailerNo"].ToString()
        //                }
        //            );
        //    }

        //    return trailers;
        //}

        //public string GetTrailerNo(int transNo)
        //{
        //    return db.GetValue($"SELECT DISTINCT TrailerNo FROM PrintItems2 WHERE TransNo = {transNo}", null, CommandType.Text).ToString();
        //}

        //public bool InsertPrintItems(int customerID, int transNo, string trailerNumber, string scan)
        //{
        //    DateTime t = (DateTime)db.GetValue($"SELECT TOP 1 COALESCE(insDateTime, '2000-01-01 00:00:00') insDateTime FROM PrintTable2 WHERE TransNo = {transNo}", null, CommandType.Text);

        //    if (t == Convert.ToDateTime("2000-01-01 00:00:00"))
        //        t = DateTime.Now;

        //    List<ParmStruct> parms = new List<ParmStruct>
        //    {
        //        new ParmStruct("@CustomerID", SqlDbType.Int, 0, customerID, ParameterDirection.Input),
        //        new ParmStruct("@TrailerNo", SqlDbType.VarChar, 20, trailerNumber, ParameterDirection.Input),
        //        new ParmStruct("@TransNo", SqlDbType.Int, 0, transNo, ParameterDirection.Input),
        //        new ParmStruct("@PalletNo", SqlDbType.VarChar, 20, scan, ParameterDirection.Input),
        //        new ParmStruct("@DateTime", SqlDbType.DateTime, 0, t, ParameterDirection.Input)
        //    };

        //    if (scan.Length == 8)
        //        db.SendData($"UPDATE Production SET Shipped = 1, Flag = 0 WHERE BinId = '{scan}'", null, CommandType.Text);
        //    if (scan.Length == 10)
        //        db.SendData($"UPDATE Production30Pound SET StateCode = 1, Flag = 0 WHERE PalletNo = '{scan}'", null, CommandType.Text);

        //    return db.SendData("spInsertPrint2ItemsAfter", parms) > 0;
        //}

        //public int GetCustomerID(int transNo)
        //{
        //    return (int)db.GetValue($"SELECT DISTINCT CustomerID FROM PrintItems2 WHERE TransNo = {transNo}", null, CommandType.Text);
        //}

        //public int ValidateScan(string scan)
        //{
        //    return (int)db.GetValue($"SELECT COUNT(*) FROM Production WHERE BinId = '{scan}'", null, CommandType.Text);
        //}

        //public int ValidatePalletScan(string scan)
        //{
        //    return (int)db.GetValue($"SELECT COUNT(*) FROM Production30Pound WHERE PalletNo = '{scan}'", null, CommandType.Text);
        //}

        //public int ValidateDoubleScan(string scan, int transNo)
        //{
        //    return (int)db.GetValue($"SELECT COUNT(*) FROM PrintItems2 WHERE PalletNo = '{scan}' AND TransNo = {transNo}", null, CommandType.Text);
        //}

        //public bool DeleteShippedItem(string item)
        //{
        //    List<ParmStruct> parms = new List<ParmStruct>
        //    {
        //        new ParmStruct("@PalletNo", SqlDbType.VarChar, 50, item, ParameterDirection.Input)
        //    };

        //    return db.SendData("spDeleteShippedItem", parms) > 0;
        //}

        //public int CreateOrder(Shipment order, DateTime date)
        //{
        //    List<ParmStruct> parms = new List<ParmStruct>
        //    {
        //        new ParmStruct("@CustomerID", SqlDbType.Int, 0, order.CustomerID, ParameterDirection.Input),
        //        new ParmStruct("@TrailerNo", SqlDbType.VarChar, 50, order.TrailerNo, ParameterDirection.Input),
        //        new ParmStruct("@SealNo", SqlDbType.VarChar, 50, order.SealNo, ParameterDirection.Input),
        //        new ParmStruct("@TempNo", SqlDbType.VarChar, 50, order.TempNo, ParameterDirection.Input),
        //        new ParmStruct("@BOLNo", SqlDbType.VarChar, 50, order.BOLNo, ParameterDirection.Input),
        //        new ParmStruct("@TareWeight", SqlDbType.Decimal, 0, order.ContainerTareWeight, ParameterDirection.Input),
        //        new ParmStruct("@DateTime", SqlDbType.DateTime, 0, date, ParameterDirection.Input),
        //        new ParmStruct("@TransNo", SqlDbType.Int, 0, order.TransNo, ParameterDirection.Output)
        //    };

        //    db.SendData("spCreateOutgoingShipment", parms);

        //    return (int)parms.Where(x => x.Name == "@TransNo").FirstOrDefault().Value;
        //}
        //#endregion
    }
}
