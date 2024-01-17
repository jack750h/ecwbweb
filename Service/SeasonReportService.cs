using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class SeasonReportService
    {
        private SeasonReportRepo repo;

        public SeasonReportService()
        {
            repo = new SeasonReportRepo();
        }

        public List<SeasonReceivingReport> GetSeasonReceivingReport(string year)
        {
            return repo.GetSeasonReceivingReport(year);
        }

        public List<SeasonGrowerReport> GetGrowerReport(string year)
        {
            return repo.GetGrowerReport(year);
        }

        public List<SeasonGrowersTotal> GetGrowerReceptionTotals(string year)
        {
            return repo.GetGrowerReceptionTotals(year);
        }

        public List<SeasonProductionReport> GetSeasonProductionReport(string year)
        {
            return repo.GetSeasonProductionReport(year);
        }

        public List<SeasonShipmentInfo> GetSeasonShipmentInfo(string year)
        {
            return repo.GetSeasonShipmentInfo(year);
        }
        public List<QF26BReport> GetQF26BReport(string lotNo)
        {
            return repo.GetQF26BReport(lotNo);
        }
    }
}
