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
    public class SeasonReportRepo
    {
        private DataAccess db;

        public SeasonReportRepo()
        {
            db = new DataAccess();
        }

        public List<SeasonReceivingReport> GetSeasonReceivingReport(string year)
        {
            List<SeasonReceivingReport> info = new List<SeasonReceivingReport>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 4, year, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetSeasonReceivingReport", parms);

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateSeasonReceivingReportObj(row));
            }

            return info;
        }

        public List<SeasonGrowerReport> GetGrowerReport(string year)
        {
            List<SeasonGrowerReport> info = new List<SeasonGrowerReport>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 4, year, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetSeasonGrowersReport", parms);

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateSeasonGrowerReportObj(row));
            }

            return info;
        }

        public List<SeasonGrowersTotal> GetGrowerReceptionTotals(string year)
        {
            List<SeasonGrowersTotal> info = new List<SeasonGrowersTotal>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 4, year, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetSeasonGrowersReceptionReport", parms);

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateSeasonGrowersTotalObj(row));
            }

            return info;
        }

        public List<SeasonProductionReport> GetSeasonProductionReport(string year)
        {
            List<SeasonProductionReport> info = new List<SeasonProductionReport>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 4, year, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetSeasonProductionInfo", parms);

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateProductionReportObj(row));
            }

            return info;
        }

        public List<SeasonShipmentInfo> GetSeasonShipmentInfo(string year)
        {
            List<SeasonShipmentInfo> info = new List<SeasonShipmentInfo>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Year", SqlDbType.VarChar, 4, year, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spSeasonShipmentReport", parms);

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateShipmentInfoObj(row));
            }

            return info;
        }

        private static SeasonShipmentInfo PopulateShipmentInfoObj(DataRow row)
        {
            return new SeasonShipmentInfo
            {
                CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                ContainerTareWeight = Convert.ToDecimal(row["ContainerTareWeight"]),
                TrailerNumber = row["TrailerNumber"].ToString(),
                SealNumber = row["SealNumber"].ToString(),
                BOLNumber = row["BolNumber"].ToString(),
                Qty = Convert.ToInt32(row["Qty"])
            };
        }

        public List<QF26BReport> GetQF26BReport(string lotNo)
        {
            List<QF26BReport> info = new List<QF26BReport>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LotNo", SqlDbType.VarChar, 20, lotNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spQF26BReport", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateQF26BInfoObj(row));
            }

            return info;
        }

        private static QF26BReport PopulateQF26BInfoObj(DataRow row)
        {
            return new QF26BReport
            {
                strDt = Convert.ToDateTime(row["RecDateTime"]),
                strCarrier = row["CarrierName"].ToString(),
                strSupplier = row["SupplierName"].ToString(),
                strProduct = row["ProductName"].ToString(),
                strIsVehiculeSealed = row["isVehiculeSealed"].ToString(),
                strIsSealIsLTL = row["isSealIsLTL"].ToString(),
                strIsSealNoMatchDoc = row["isSealNoMatchDoc"].ToString(),
                strIsDriverInfoRequired = row["isDriverInfoRequired"].ToString(),
                strIsOrderMatchBOL = row["isOrderMatchBOL"].ToString(),
                strIsDamageOdourFree = row["isDamageOdourFree"].ToString(),
                strIsBCPAllergenFree = row["isBCPAllergenFree"].ToString(),
                strIsProductClean = row["isProductClean"].ToString(),
                strIsCFIAApproved = row["isCFIAApproved"].ToString(),
                strTemperature = row["temperature"].ToString(),
                strIsShipmentAcceptable = row["isShipmentAcceptable"].ToString(),
                strLotNo = row["LotNo"].ToString(),
                strSealNo = row["SealNo"].ToString(),
                strReceiver = ""
            };
        }

        private static SeasonProductionReport PopulateProductionReportObj(DataRow row)
        {
            SeasonProductionReport info = new SeasonProductionReport
            {
                DTDate = Convert.ToDateTime(row["Date"]),
                DTTime = Convert.ToDateTime(row["Time"]),
                Supplier = row["Name"].ToString(),
                Grade = row["BerryGrade"].ToString(),
                Gross = Convert.ToDecimal(row["Gross"]),
                Net = Convert.ToDecimal(row["Net"]),
                LotNo = row["LotNo"].ToString(),
                BinId = row["BinId"].ToString(),
                TransNo = row["TransNo"].ToString()
            };

            info.Date = info.DTDate.ToString("yyyy/MM/dd");
            info.Time = info.DTTime.ToString("hh:mm:ss tt");

            return info;
        }

        private SeasonGrowersTotal PopulateSeasonGrowersTotalObj(DataRow row)
        {
            return new SeasonGrowersTotal
            {
                Boxes = Convert.ToInt32(row["Boxes"]),
                Totes = Convert.ToInt32(row["Totes"]),
                Total = Convert.ToInt32(row["Total"])
            };
        }

        private SeasonGrowerReport PopulateSeasonGrowerReportObj(DataRow row)
        {
            SeasonGrowerReport info = new SeasonGrowerReport
            {
                Code = row["Code"].ToString()
            };

            decimal total = Convert.ToDecimal(db.GetValue($"SELECT COALESCE(SUM(Net), 0) FROM ReceivingScale WHERE CAST(ReceivingScale.InsDateTime AS DATE) LIKE '%{DateTime.Now.Year}%' AND ReceivingScale.Flag IS NULL;", null, CommandType.Text));

            switch (info.Code)
            {
                case "0":
                    info.Name = "Skye Mountain";
                    break;
                case "A":
                    info.Name = "Paul McLean";
                    break;
                case "D":
                    info.Name = "Doug MacCallum";
                    break;
                case "E":
                    info.Name = "Logan Langille";
                    break;
                case "I":
                    info.Name = "Tim Purdy";
                    break;
                case "K":
                    info.Name = "Hawkes";
                    break;
                case "L":
                    info.Name = "Millen Farms";
                    break;
                case "M":
                    info.Name = "Slack Farms";
                    break;
                case "N":
                    info.Name = "J&B Farms";
                    break;
                case "P":
                    info.Name = "Premier Blueberries";
                    break;
                case "T":
                    info.Name = "Terra Beata";
                    break;
                case "R":
                    info.Name = "Dunmore Farms";
                    break;
                case "U":
                    info.Name = "Blue Rose Farms";
                    break;
                case "V":
                    info.Name = "Van Dyke Enterprises";
                    break;
            }

            if (row.IsNull("Shrinkage"))
                info.Shrinkage = 0.0m;
            else
                info.Shrinkage = Convert.ToDecimal(row["Shrinkage"]);
            if (row.IsNull("VolumeProduced"))
                info.VolumeProduced = 0.0m;
            else
                info.VolumeProduced = Convert.ToDecimal(row["VolumeProduced"]);
            if (row.IsNull("VolumeDelivered"))
                info.VolumeDelivered = 0.0m;
            else
                info.VolumeDelivered = Convert.ToDecimal(row["VolumeDelivered"]);

            if(info.VolumeDelivered != 0 && total != 0)
            {
                info.Percentage = info.VolumeDelivered / total;
            }

            return info;
        }

        private SeasonReceivingReport PopulateSeasonReceivingReportObj(DataRow row)
        {
            SeasonReceivingReport info = new SeasonReceivingReport
            {
                DateTime = Convert.ToDateTime(row["DateTime"]),
                Supplier = row["Supplier"].ToString(),
                Field = row["Field"].ToString(),
                LotNo = row["LotNo"].ToString(),
                BlueTotesOrSmallBin = row["BlueTotesOrSmallBin"].ToString(),
                QuantityTotesBins = Convert.ToInt32(row["QuantityTotesBins"]),
                Tare = Convert.ToDecimal(row["Tare"]),
                Gross = Convert.ToDecimal(row["Gross"]),
                Net = Convert.ToDecimal(row["Net"])
            };

            info.Date = info.DateTime.ToString("yyyy/MM/dd");
            info.Time = info.DateTime.ToString("hh:mm:ss tt");

            return info;
        }
    }
}
