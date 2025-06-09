using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ProductionService
    {
        private ProductionRepo repo;

        public ProductionService()
        {
            repo = new ProductionRepo();
        }

        public bool DeleteBin(int prodID, string username, string ip)
        {
            return repo.DeleteBin(prodID, username, ip);
        }

        #region By-Product
        public SeasonTotal GetByProductSeasonTotals(string year)
        {
            return repo.GetByProductSeasonTotals(year);
        }

        public List<ByProductTotals> GetByProductTotals(string year)
        {
            return repo.GetByProductTotals(year);
        }

        public List<ByProductTotals> GetByProductShipped(string year)
        {
            return repo.GetByProductShipped(year);
        }

        public List<ByProductTotals> GetByProductAvailable(string year)
        {
            return repo.GetByProductAvailable(year);
        }

        public List<ProductionTracker> GetByProductInfo()
        {
            return repo.GetByProductInfo();
        }

        public List<ProductionTracker> GetByProductInfoByBin(string binID)
        {
            return repo.GetByProductInfoByBin(binID);
        }

        public List<ProductionTracker> GetByProductInfoByLotNumber(string lotNumber)
        {
            return repo.GetByProductInfoByLotNumber(lotNumber);
        }

        public List<ProductionTracker> GetByProductInfoByDates(DateTime startDate, DateTime endDate)
        {
            return repo.GetByProductInfoByDates(startDate, endDate);
        }

        public List<ProductionTracker> GetByProductInfoByDatesAndCode(DateTime startDate, DateTime endDate, string productCode)
        {
            return repo.GetByProductInfoByDatesAndCode(startDate, endDate, productCode);
        }

        public List<ProductionTracker> GetByProductCode(string productcode)
        {
            return repo.GetByProductCode(productcode);
        }
        #endregion

        #region Production
        public List<ProductionTracker> GetProductionTrackerInfoByProdID(int prodID)
        {
            return repo.GetProductionTrackerInfoByProdID(prodID);
        }
        public List<ProductionTracker> GetProductionTrackerInfoByBin(string binID)
        {
            return repo.GetProductionTrackerInfoByBin(binID);
        }

        public SeasonTotal GetProductionSeasonTotals(string year)
        {
            return repo.GetProductionSeasonTotals(year);
        }

        public int GetProduced(string year)
        {
            return repo.GetProduced(year);
        }

        public int GetShipped(string year)
        {
            return repo.GetShipped(year);
        }

        public int GetAvailable(string year)
        {
            return repo.GetAvailable(year);
        }

        public List<ProductionTracker> GetProductionTrackerInfo()
        {
            return repo.GetProductionTrackerInfo();
        }

        public List<ProductionTracker> GetProductionTrackerInfoByCust(int customerID)
        {
            return repo.GetProductionTrackerInfoByCust(customerID);
        }

        public List<ProductionTracker> GetProductionTrackerInfoByDates(DateTime startDate, DateTime endDate)
        {
            return repo.GetProductionTrackerInfoByDates(startDate, endDate);
        }

        public List<ProductionTracker> GetProductionTrackerInfoByLotNumber(string lotNumber)
        {
            return repo.GetProductionTrackerInfoByLotNumber(lotNumber);
        }
        #endregion
    }
}
