using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class Production30PoundService
    {
        private Production30PoundRepo repo;

        public Production30PoundService()
        {
            repo = new Production30PoundRepo();
        }

        public bool DeletePallet(int id, string username, string ip)
        {
            return repo.DeletePallet(id, username, ip);
        }

        #region Boxes
        public List<Box> GetAllBoxSizes()
        {
            return repo.GetAllBoxSizes();
        }

        public bool AddNewBox(Box box)
        {
            return repo.AddNewBox(box);
        }

        public bool DeleteBox(int boxID)
        {
            return repo.DeleteBox(boxID);
        }
        #endregion

        #region Bags
        public List<Bag> GetAllBagSizes()
        {
            return repo.GetAllBagSizes();
        }

        public bool AddNewBag(Bag bag)
        {
            return repo.AddNewBag(bag);
        }

        public bool DeleteBag(int bagID)
        {
            return repo.DeleteBag(bagID);
        }
        #endregion

        #region 30-pound
        public Production30Pound Get30PoundPalletInfo(long palletNo)
        {
            return repo.Get30PoundPalletInfo(palletNo);
        }
        public List<Bin> GetBinNumbers(string palletNo)
        {
            return repo.GetBinNumbers(palletNo);
        }

        public SeasonTotal GetProduction30PoundSeasonTotals(string year)
        {
            return repo.GetProduction30PoundSeasonTotals(year);
        }

        public List<Production30Pound> GetProduction30PoundInfo()
        {
            return repo.GetProduction30PoundInfo();
        }

        public List<Production30Pound> GetProduction30PoundInfoByID(int id)
        {
            return repo.GetProduction30PoundInfoByID(id);
        }
        public List<Production30Pound> GetProduction30PoundInfoByDates(DateTime startDate, DateTime endDate)
        {
            return repo.GetProduction30PoundInfoByDates(startDate, endDate);
        }
        
        public List<Production30Pound> GetProduction30PoundInfoByInsertedDates(DateTime startDate, DateTime endDate)
        {
            return repo.GetProduction30PoundInfoByInsertedDates(startDate, endDate);
        }

        public List<Production30Pound> GetProduction30PoundInfoByLotNumber(string lotNumber)
        {
            return repo.GetProduction30PoundInfoByLotNumber(lotNumber);
        }

        public List<Production30Pound> GetProduction30PoundInfoByPalletNo(long palletNo)
        {
            return repo.GetProduction30PoundInfoByPalletNo(palletNo);
        }

        public List<Production30Pound> GetProduction30PoundInfoByBatchNumber(string batchNumber)
        {
            return repo.GetProduction30PoundInfoByBatchNumber(batchNumber);
        }

        public List<Production30Pound> GetProduction30PoundInfoByOrderNumber(string orderNumber)
        {
            return repo.GetProduction30PoundInfoByOrderNumber(orderNumber);
        }

        public void DeleteBinNoo(string binNo, string pallet, string userName, string ip)
        {
            repo.DeleteBinNoo(binNo, pallet, userName, ip);
        }

        public int ValidateBinHasntBeenUsed(string binNo)
        {
            return repo.ValidateBinHasntBeenUsed(binNo);
        }

        public void AddNewBin(string scan, long pallet, string orderNo, string orderBatch)
        {
            repo.AddNewBin(scan, pallet, orderNo, orderBatch);
        }

        public List<PalletInfo> GetPalletInfo(long pallet)
        {
            return repo.GetPalletInfo(pallet);
        }

        #endregion
    }
}
