using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class QF26BReport
    {
        public DateTime strDt { get; set; }

        public string strCarrier { get; set; }

        public string strSupplier { get; set; }

        public string strProduct { get; set; }

        public string strLotNo { get; set; }

        public string strSealNo { get; set; }

        public string strIsVehiculeSealed { get; set; }

        public string strIsSealIsLTL { get; set; }

        public string strIsSealNoMatchDoc { get; set; }

        public string strIsDriverInfoRequired { get; set; }

        public string strIsOrderMatchBOL { get; set; }

        public string strIsDamageOdourFree { get; set; }

        public string strIsBCPAllergenFree { get; set; }

        public string strIsProductClean { get; set; }

        public string strIsCFIAApproved { get; set; }

        public string strIsShipmentAcceptable { get; set; }

        public string strTemperature { get; set; }

        public string strReceiver { get; set; }

        public string strTm { get; set; }

    }
}