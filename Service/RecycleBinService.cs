using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class RecycleBinService
    {
        private RecycleBinRepo repo;

        public RecycleBinService()
        {
            repo = new RecycleBinRepo();
        }

        #region Bins
        public List<ProductionTracker> GetDeletedProductionBins()
        {
            return repo.GetDeletedProductionBins();
        }
        public List<ProductionTracker> GetDeletedProductionBinByProdID(int prodID)
        {
            return repo.GetDeletedProductionBinByProdID(prodID);
        }
        public bool RestoreBin(int prodID, string username, string ip)
        {
            return repo.RestoreBin(prodID, username, ip);
        }
        #endregion

        #region Palletes
        public List<Production30Pound> GetDeletedProduction30PoundPallets()
        {
            return repo.GetDeletedProduction30PoundPallets();
        }
        public List<Production30Pound> GetDeletedProduction30PoundPalletByID(int id)
        {
            return repo.GetDeletedProduction30PoundPalletByID(id);
        }
        public bool RestorePallet(int ID, string username, string ip)
        {
            return repo.RestorePallete(ID, username, ip);
        }
        #endregion
    }
}
