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
        public List<ProductionTracker> GetDeletedProductionTrackerInfo()
        {
            return repo.GetDeletedProductionTrackerInfo();
        }

        public bool RestoreProductionTrackerInfo(List<int> productionIDs, string username, string ip)
        {
            return repo.RestoreProductionTrackerInfo(productionIDs, username, ip);
        }
    }
}
