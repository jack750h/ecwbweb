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
    public class Production30PoundRepo
    {
        private DataAccess db;

        public Production30PoundRepo()
        {
            db = new DataAccess();
        }

        public bool DeletePallet(int id, string username, string ip)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ID", SqlDbType.VarChar, int.MaxValue, id, ParameterDirection.Input),
                new ParmStruct("@DateTime", SqlDbType.DateTime, 0, DateTime.Now, ParameterDirection.Input),
                new ParmStruct("@Username", SqlDbType.VarChar, 50, username, ParameterDirection.Input),
                new ParmStruct("@Action", SqlDbType.VarChar, 50, $"DELETE Pallet with Production30PoundID {id}", ParameterDirection.Input),
                new ParmStruct("@IP", SqlDbType.VarChar, 50, ip, ParameterDirection.Input),

            };

            return db.SendData("spDeletePalletByID", parms) > 0;
        }

        #region Boxes
        public List<Box> GetAllBoxSizes()
        {
            List<Box> boxes = new List<Box>();

            DataTable dt = db.GetData("spGetAllBoxSizes");

            foreach (DataRow row in dt.Rows)
            {
                boxes.Add(
                        PopulateBoxObj(row)
                    );
            }

            return boxes;
        }

        public bool AddNewBox(Box box)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BoxName", SqlDbType.VarChar, 100, box.BoxName, ParameterDirection.Input),
                new ParmStruct("@BoxWeightLB", SqlDbType.Decimal, 0, box.BoxWeightLB, ParameterDirection.Input),
                new ParmStruct("@BoxWeightKG", SqlDbType.Decimal, 0, box.BoxWeightKG, ParameterDirection.Input)
            };

            return db.SendData("spCreateBox", parms) > 0;
        }

        public bool DeleteBox(int boxID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BoxID", SqlDbType.Int, 0, boxID, ParameterDirection.Input)
            };

            return db.SendData("spDeleteBox", parms) > 0;
        }

        private static Box PopulateBoxObj(DataRow row)
        {
            return new Box
            {
                BoxID = Convert.ToInt32(row["BoxID"]),
                BoxName = row["BoxName"].ToString(),
                BoxWeightLB = Convert.ToDecimal(row["BoxWeightLB"]),
                BoxWeightKG = Convert.ToDecimal(row["BoxWeightKG"]),
                Enabled = row["Enabled"].ToString()
            };
        }
        #endregion

        #region Bags
        public List<Bag> GetAllBagSizes()
        {
            List<Bag> bags = new List<Bag>();

            DataTable dt = db.GetData("spGetAllBagSizes");

            foreach (DataRow row in dt.Rows)
            {
                bags.Add(
                        PopulateBagObj(row)
                    );
            }

            return bags;
        }

        public bool AddNewBag(Bag bag)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BagName", SqlDbType.VarChar, 100, bag.BagName, ParameterDirection.Input),
                new ParmStruct("@BagWeightLB", SqlDbType.Decimal, 0, bag.BagWeightLB, ParameterDirection.Input),
                new ParmStruct("@BagWeightKG", SqlDbType.Decimal, 0, bag.BagWeightKG, ParameterDirection.Input)
            };

            return db.SendData("spCreateBag", parms) > 0;
        }

        public bool DeleteBag(int bagID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BagID", SqlDbType.Int, 0, bagID, ParameterDirection.Input)
            };

            return db.SendData("spDeleteBag", parms) > 0;
        }

        private static Bag PopulateBagObj(DataRow row)
        {
            return new Bag
            {
                BagID = Convert.ToInt32(row["BagID"]),
                BagName = row["BagName"].ToString(),
                BagWeightLB = Convert.ToDecimal(row["BagWeightLB"]),
                BagWeightKG = Convert.ToDecimal(row["BagWeightKG"]),
                Enabled = row["Enabled"].ToString()
            };
        }
        #endregion

        #region 30-pound
        public List<Bin> GetBinNumbers(string palletNo)
        {
            List<Bin> bins = new List<Bin>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PalletNo", SqlDbType.VarChar, 20, palletNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetBinNumbers", parms);

            foreach (DataRow row in dt.Rows)
            {
                bins.Add(
                        new Bin
                        {
                            BinNo = row["BinNo"].ToString().ToUpper(),
                            PalletNo = row["OrderNo"].ToString()
                        }
                    );
            }

            return bins;
        }

        public int ValidateBinHasntBeenUsed(string binNo)
        {
            return (int)db.GetValue($"SELECT COUNT(*) FROM OrderBins WHERE BinNo = '{binNo}'", null, CommandType.Text);
        }

        public void AddNewBin(string scan, long pallet, string orderNo, string orderBatch)
        {
            db.SendData($"INSERT INTO OrderBins(OrderNo, OrderItemID, OrderBatch, BinNo, ScannedAt, PalletNo, Flag) VALUES ('{orderNo}', -1, '{orderBatch}', '{scan}', '{DateTime.Now}', {pallet}, 0)", null, CommandType.Text);
        }

        public void DeleteBinNoo(string binNo, string pallet, string userName, string ip)
        {
            db.SendData($"DELETE FROM OrderBins WHERE BinNo = '{binNo}' AND PalletNo = {pallet}", null, CommandType.Text);
            db.SendData($"INSERT INTO DeleteBins VALUES ('{binNo}')", null, CommandType.Text);
            db.SendData($"INSERT INTO AdminLog(Username, Action, ExecutedAt, Item, IP) VALUES ('{userName}', 'Delete Bin from Pallet 30-Pound', '{DateTime.Now}', 'BIN: {binNo} | PALLET: {pallet}', '{ip}')", null, CommandType.Text);
        }

        public SeasonTotal GetProduction30PoundSeasonTotals(string year)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 10, year, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProduction30PoundSeasonTotals", parms);

            return new SeasonTotal
            {
                Gross = Convert.ToDecimal(dt.Rows[0]["Gross"]),
                Tare = Convert.ToDecimal(dt.Rows[0]["Tare"]),
                Net = Convert.ToDecimal(dt.Rows[0]["Net"])
            };
        }

        public Production30Pound Get30PoundPalletInfo(long palletNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PalletNo", SqlDbType.BigInt, 0, palletNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGet30PoundPallet", parms);

            return PopulateProduction30PoundObj(dt.Rows[0]);
        }

        public List<Production30Pound> GetProduction30PoundInfo()
        {
            List<Production30Pound> productions = new List<Production30Pound>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 10, DateTime.Now.Year, ParameterDirection.Input),
                new ParmStruct("@Month", SqlDbType.VarChar, 10, DateTime.Now.Month.ToString().PadLeft(2, '0'), ParameterDirection.Input),
                new ParmStruct("@Day", SqlDbType.VarChar, 10, DateTime.Now.Day.ToString().PadLeft(2, '0'), ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProduction30PoundInfo", parms);

            foreach (DataRow row in dt.Rows)
            {
                productions.Add(PopulateProduction30PoundObj(row));
            }

            return productions;
        }

        public List<Production30Pound> GetProduction30PoundInfoByID(int prodID)
        {
            List<Production30Pound> productions = new List<Production30Pound>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ID", SqlDbType.Int, 0, prodID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProduction30PoundInfoByID", parms);

            foreach (DataRow row in dt.Rows)
            {
                productions.Add(PopulateProduction30PoundObj(row));
            }

            return productions;
        }

        public List<Production30Pound> GetProduction30PoundInfoByDates(DateTime startDate, DateTime endDate)
        {
            List<Production30Pound> productions = new List<Production30Pound>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProduction30PoundInfoByDates", parms);

            foreach (DataRow row in dt.Rows)
            {
                productions.Add(PopulateProduction30PoundObj(row));
            }

            return productions;
        }
        
        public List<Production30Pound> GetProduction30PoundInfoByInsertedDates(DateTime startDate, DateTime endDate)
        {
            List<Production30Pound> productions = new List<Production30Pound>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProduction30PoundInfoByInsertedDates", parms);

            foreach (DataRow row in dt.Rows)
            {
                productions.Add(PopulateProduction30PoundObj(row));
            }

            return productions;
        }

        public List<Production30Pound> GetProduction30PoundInfoByLotNumber(string lotNumber)
        {
            List<Production30Pound> productions = new List<Production30Pound>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LotNumber", SqlDbType.VarChar, 10, lotNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProduction30PoundInfoByLotNumber", parms);

            foreach (DataRow row in dt.Rows)
            {
                productions.Add(PopulateProduction30PoundObj(row));
            }

            return productions;
        }

        public List<Production30Pound> GetProduction30PoundInfoByPalletNo(long palletNo)
        {
            List<Production30Pound> productions = new List<Production30Pound>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PalletNo", SqlDbType.BigInt, 0, palletNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProduction30PoundInfoByPalletNo", parms);

            foreach (DataRow row in dt.Rows)
            {
                productions.Add(PopulateProduction30PoundObj(row));
            }

            return productions;
        }

        public List<Production30Pound> GetProduction30PoundInfoByBatchNumber(string batchNumber)
        {
            List<Production30Pound> productions = new List<Production30Pound>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BatchNumber", SqlDbType.VarChar, 20, batchNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProduction30PoundInfoByBatchNumber", parms);

            foreach (DataRow row in dt.Rows)
            {
                productions.Add(PopulateProduction30PoundObj(row));
            }

            return productions;
        }

        public List<Production30Pound> GetProduction30PoundInfoByOrderNumber(string orderNumber)
        {
            List<Production30Pound> productions = new List<Production30Pound>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@OrderNumber", SqlDbType.VarChar, 20, orderNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProduction30PoundInfoByOrderNumber", parms);

            foreach (DataRow row in dt.Rows)
            {
                productions.Add(PopulateProduction30PoundObj(row));
            }

            return productions;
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

        public List<PalletInfo> GetPalletInfo(long pallet)
        {
            List<PalletInfo> info = new List<PalletInfo>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PalletNo", SqlDbType.BigInt, 0, pallet, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetPalletInfo", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulatePalletInfoObj(row));
            }

            return info;
        }

        private PalletInfo PopulatePalletInfoObj(DataRow row)
        {
            PalletInfo data = new PalletInfo();

            if (row.IsNull("PalletNo"))
                data.PalletNo = 0;
            else
                data.PalletNo = Convert.ToInt32(row["PalletNo"]);
            if (row.IsNull("BatchNo"))
                data.BatchNo = "";
            else
                data.BatchNo = row["BatchNo"].ToString();
            if (row.IsNull("LotNo"))
                data.LotNo = "";
            else
                data.LotNo = row["LotNo"].ToString();
            if (row.IsNull("Tare"))
                data.Tare = 0.00m;
            else
                data.Tare = Convert.ToDecimal(row["Tare"]);
            if (row.IsNull("Gross"))
                data.Gross = 0.00m;
            else
                data.Gross = Convert.ToDecimal(row["Gross"]);
            if (row.IsNull("Net"))
                data.Net = 0.00m;
            else
                data.Net = Convert.ToDecimal(row["Net"]);
            if (row.IsNull("Unit"))
                data.Unit = "";
            else
                data.Unit = row["Unit"].ToString();
            if (row.IsNull("NumCases"))
                data.NumCases = 0;
            else
                data.NumCases = Convert.ToInt32(row["NumCases"]);
            if (row.IsNull("OrderNo"))
                data.OrderNo = "";
            else
                data.OrderNo = row["OrderNo"].ToString();
            if (row.IsNull("ProductID"))
                data.ProductID = 0;
            else
                data.ProductID = Convert.ToInt32(row["ProductID"]);
            if (row.IsNull("ProductCode"))
                data.ProductCode = 0;
            else
                data.ProductCode = Convert.ToInt32(row["ProductCode"]);
            if (row.IsNull("ProductGrade"))
                data.ProductGrade = 0;
            else
                data.ProductGrade = Convert.ToInt32(row["ProductGrade"]);
            if (row.IsNull("BoxSize"))
                data.BoxSize = 0;
            else
                data.BoxSize = Convert.ToInt32(row["BoxSize"]);
            if (row.IsNull("RecDateTime"))
                data.RecDateTime = DateTime.Now;
            else
                data.RecDateTime = Convert.ToDateTime(row["RecDateTime"]);
            if (row.IsNull("ShippedDate"))
                data.ShippedDate = DateTime.Now;
            else
                data.ShippedDate = Convert.ToDateTime(row["ShippedDate"]);
            if (row.IsNull("ScannedAt"))
                data.ScannedAt = DateTime.Now;
            else
                data.ScannedAt = Convert.ToDateTime(row["ScannedAt"]);
            if (row.IsNull("TrailerNumber"))
                data.TrailerNumber = "";
            else
                data.TrailerNumber = row["TrailerNumber"].ToString();
            if (row.IsNull("BolNumber"))
                data.BolNumber = "";
            else
                data.BolNumber = row["BolNumber"].ToString();
            return data;
        }
        #endregion



    }
}
