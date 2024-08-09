using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ReceivingService
    {
        private ReceivingRepo repo;

        public ReceivingService()
        {
            repo = new ReceivingRepo();
        }

        public bool DeleteReceivingRecord(string serialNo, string username)
        {
            return repo.DeleteReceivingRecord(serialNo, username);
        }

        public SeasonTotal GetReceivingScaleSeasonTotals(string year)
        {
            return repo.GetReceivingScaleSeasonTotals(year);
        }

        public List<ReceivingScale> GetReceivingScaleInfo()
        {
            return repo.GetReceivingScaleInfo();
        }

        public List<ReceivingScale> GetReceivingScaleInfoByDates(DateTime startDate, DateTime endDate)
        {
            return repo.GetReceivingScaleInfoByDates(startDate, endDate);
        }

        public List<ReceivingScale> GetReceivingScaleInfoByLotNumber(string lotNumber)
        {
            return repo.GetReceivingScaleInfoByLotNumber(lotNumber);
        }

        public List<ReceivingScale> GetReceivingScaleInfoBySupplier(int supplierID)
        {
            return repo.GetReceivingScaleInfoBySupplier(supplierID);
        }
        public ReceivingScale GetReceivingScaleLotByLotNumber(string lotNumber)
        {
            return repo.GetReceivingScaleLotByLotNumber(lotNumber);
        }

        public bool EditLot(ReceivingScale info, int pSupplierID, int pCarrierID)
        {
            return repo.EditLot(info, pSupplierID, pCarrierID);
        }
    }
}
