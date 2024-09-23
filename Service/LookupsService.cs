using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class LookupsService
    {
        private LookupsRepo repo;

        public LookupsService()
        {
            repo = new LookupsRepo();
        }

        public List<Box> GetBoxSizes()
        {
            return repo.GetBoxSizes();
        }

        public List<Bag> GetBagSizes()
        {
            return repo.GetBagSizes();
        }

        public List<Enabled> GetEnabled()
        {
            return repo.GetEnabled();
        }
        
        public List<Enabled_Y_N> GetEnabled_Y_N()
        {
            return repo.GetEnabled_Y_N();
        }

        public List<Box> GetBoxSizesFromProdCodeName(string strProdCode)
        {
            return repo.GetBoxSizesFromProdCodeName(strProdCode);
        }

        public List<Bag> GetBagSizesFromProdCodeName(string strProdCode)
        {
            return repo.GetBagSizesFromProdCodeName(strProdCode);
        }

        public List<Supplier> GetAllSuppliers()
        {
            return repo.GetAllSuppliers();
        }
        
        public List<Carrier> GetAllCarriers()
        {
            return repo.GetAllCarriers();
        }

        public int GetProductIDForCode(int productCode)
        {
            return repo.GetProductIDForCode(productCode);
        }

        public List<ProductCode> GetCodes()
        {
            return repo.GetCodes();
        }

        public List<ProductCode> GetCodesFromProdCodeName(string strProdCode)
        {
            return repo.GetCodesFromProdCodeName(strProdCode);
        }

        public List<ProductCode> GetCodesForBP()
        {
            return repo.GetCodesForBP();
        }

        public List<Customer> GetCustomers()
        {
            return repo.GetCustomers();
        }
        
        public List<Customer> GetCustomersByCustomerID(string strCustomerID)
        {
            return repo.GetCustomersByCustomerID(strCustomerID);
        }

        public List<UsedIn> GetUsedInValues()
        {
            return repo.GetUsedInValues();
        }

        public List<Customer> GetAllCustomers()
        {
            return repo.GetAllCustomers();
        }
        
        public List<YesAndNo> GetYesAndNo()
        {
            return repo.GetYesAndNo();
        }

        public List<Product> GetProducts()
        {
            return repo.GetProducts();
        }

        public List<Product> GetProductsFromProdCodeName(string strProdCode)
        {
            return repo.GetProductsFromProdCodeName(strProdCode);
        }

        public void SetBlueberries()
        {
            repo.SetBlueberries();
        }

        public void SetCranberries()
        {
            repo.SetCranberries();
        }

        public void SetBoth()
        {
            repo.SetBoth();
        }

        public string GetCurrentFruitType()
        {
            return repo.GetCurrentFruitType();
        }

        public void DeletePalletAndBins(long palletNo)
        {
            repo.DeletePalletAndBins(palletNo);
        }

        public int GetBoxFromProdCodeName(string strProdCode)
        {
            return repo.GetBoxFromProdCodeName(strProdCode);
        }

        public int GetBagFromProdCodeName(string strProdCode)
        {
            return repo.GetBagFromProdCodeName(strProdCode);
        }
    }
}
