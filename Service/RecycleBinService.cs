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
        public List<ProductionTracker> GetDeletedProductionBins()
        {
            return repo.GetDeletedProductionBins();
        }
        public List<ProductionTracker> GetDeletedProductionBinByProdID(int prodID)
        {
            return repo.GetDeletedProductionBinByProdID(prodID);
        }

        public List<Production30Pound> GetDeletedProduction30PoundPalletes()
        {
            return repo.GetDeletedProduction30PoundPalletes();
        }
        public bool RestoreBin(int prodID, string username, string ip)
        {
            return repo.RestoreBin(prodID, username, ip);
        }

        public bool RestorePallete(int ID, string username, string ip)
        {
            return repo.RestorePallete(ID, username, ip);
        }
    }
}
