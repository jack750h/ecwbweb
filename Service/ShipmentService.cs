using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ShipmentService
    {
        private readonly ShipmentRepo repo;

        public ShipmentService()
        {
            repo = new ShipmentRepo();
        }

        public List<TrailerNumber> GetTrailerNumbers()
        {
            return repo.GetTrailerNumbers();
        }

        public List<Shipment> GetShipmentInformation(string trailerNumber)
        {
            return repo.GetShipmentInformation(trailerNumber);
        }

        public Shipment GetShipmentDetails(string trailerNumber)
        {
            return repo.GetShipmentDetails(trailerNumber);
        }

        public bool AddItemToShipment(string scan, string trailerNo, string bolNo)
        {
            return repo.AddItemToShipment(scan, trailerNo, bolNo);
        }

        public bool CreateShipment(Shipment info)
        {
            return repo.CreateShipment(info);
        }

        public int GetScanCount(string barcode)
        {
            return repo.GetScanCount(barcode);
        }

        public int ValidateScan(string barcode)
        {
            return repo.ValidateScan(barcode);
        }

        public bool QueueForReprint(string trailerNumber)
        {
            return repo.QueueForReprint(trailerNumber);
        }

        //#region OldCode
        //public List<string> GetWhatsOnShipment(string trailerNumber)
        //{
        //    return repo.GetWhatsOnShipment(trailerNumber);
        //}

        //public string GetShippedDate(int transNo)
        //{
        //    return repo.GetShippedDate(transNo);
        //}

        //public List<int> GetOrderTransNo(string orderNo)
        //{
        //    return repo.GetOrderTransNo(orderNo);
        //}

        //public List<Trailer> GetTrailerNumbers()
        //{
        //    return repo.GetTrailerNumbers();
        //}

        //public string GetTrailerNo(int transNo)
        //{
        //    return repo.GetTrailerNo(transNo);
        //}

        //public bool InsertPrintItems(int customerID, int transNo, string trailerNumber, string scan)
        //{
        //    return repo.InsertPrintItems(customerID, transNo, trailerNumber, scan);
        //}

        //public int GetCustomerID(int transNo)
        //{
        //    return repo.GetCustomerID(transNo);
        //}

        //public int ValidatePalletScan(string scan)
        //{
        //    return repo.ValidatePalletScan(scan);
        //}

        //public int ValidateScan(string scan)
        //{
        //    return repo.ValidateScan(scan);
        //}

        //public int ValidateDoubleScan(string scan, int transNo)
        //{
        //    return repo.ValidateDoubleScan(scan, transNo);
        //}

        //public bool DeleteShippedItem(string item)
        //{
        //    return repo.DeleteShippedItem(item);
        //}

        //public int GetTransNo(string trailerNo)
        //{
        //    return repo.GetTransNo(trailerNo);
        //}

        //public bool QueueForReprint(int transNo)
        //{
        //    return repo.QueueForReprint(transNo);
        //}

        //public int CreateOrder(Shipment order, DateTime date)
        //{
        //    return repo.CreateOrder(order, date);
        //}

        //public List<string> GetOutgoingTrailerNumbers()
        //{
        //    return repo.GetOutgoingTrailerNumbers();
        //}

        //public List<string> GetOutgoingOrderNumbers()
        //{
        //    return repo.GetOutgoingOrderNumbers();
        //}

        //public List<Outgoing> GetOutgoingDetails(string trailerNo)
        //{
        //    return repo.GetOutgoingDetails(trailerNo);
        //}

        //public int GetTotalBoxCount(string trailerNo)
        //{
        //    return repo.GetTotalBoxCount(trailerNo);
        //}

        //public List<Outgoing30Pound> GetOutgoing30PoundData(string orderNo)
        //{
        //    return repo.GetOutgoing30PoundData(orderNo);
        //}
        //#endregion
    }
}
