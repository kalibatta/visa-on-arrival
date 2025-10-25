using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;
using System.Xml.Serialization;

namespace U_Collection.BusinessLogicLayer.BankInterface
{
     
    public class ACCOUNTREQUEST
    { 
        public string PROCESSING_CODE { get; set; } 
        public string DR_ACCT_NUM { get; set; } 
        public string TRAN_CRNCY_CODE { get; set; } 
        public string COUNTRY_CODE { get; set; } 
    }


    [XmlRoot("ACCOUNT_INFO")]
    public class ACCOUNT_INFO
    {

        [XmlElement("ACCT_NAME")]
        public string ACCT_NAME { get; set; }


        [XmlElement("ACCT_STATUS")]
        public string ACCT_STATUS { get; set; }


        [XmlElement("ACCT_SOL_ID")]
        public string ACCT_SOL_ID { get; set; }


        [XmlElement("SCHM_CODE")]
        public string SCHM_CODE { get; set; }


        [XmlElement("GL_SUB_HEAD")]
        public string GL_SUB_HEAD { get; set; }


        [XmlElement("LIEN_AMT")]
        public string LIEN_AMT { get; set; }
    }



    [XmlRoot("CUSTOMER_INFO")]
    public class CUSTOMER_INFO
    {

        [XmlElement("CUST_ID")]
        public string CUST_ID { get; set; }

        [XmlElement("CUST_NAME")]
        public string CUST_NAME { get; set; }

        [XmlElement("PHONENO")] 
        public string PHONENO { get; set; }

        [XmlElement("EMAIL")]
        public string EMAIL { get; set; }
    }


    [XmlRoot("C24TRANRES")]
    public class ACCOUNTRESPONSE
    {
        [XmlElement("ACTION_CODE")]
        public string ACTION_CODE  { get; set; }

        [XmlElement("STAN")]
        public string STAN { get; set; }

        [XmlElement("TRAN_DATE_TIME")]
        public string TRAN_DATE_TIME { get; set; }

        [XmlElement("AVAILABLE_BALANCE")]
        public string AVAILABLE_BALANCE { get; set; }

        [XmlElement("LEDGER_BALANCE")]
        public string LEDGER_BALANCE { get; set; }

        [XmlElement("BALANCE_CURRENCY")]
        public string BALANCE_CURRENCY { get; set; }

        [XmlElement("COUNTRY_CODE")]
        public string COUNTRY_CODE { get; set; }

        [XmlElement("ACCOUNT_INFO")]
        public  ACCOUNT_INFO  _ACCOUNT_INFO { get; set; }

        [XmlElement("CUSTOMER_INFO")]
        public CUSTOMER_INFO _CUSTOMER_INFO { get; set; }

        public ACCOUNTRESPONSE( )
        {
            _ACCOUNT_INFO = new ACCOUNT_INFO();
            _CUSTOMER_INFO = new CUSTOMER_INFO();

        }


    }


    public class TRANSACTIONREQUEST
    {
        public string PROCESSING_CODE { get; set; }
        public string TRAN_CRNCY_CODE { get; set; }
        public string DR_ACCT_NUM { get; set; }
        public string CR_ACCT_NUM { get; set; }
        public string VALUE_DATE { get; set; }
        public string TRAN_AMT { get; set; }
        public string RESERVED_FLD_1 { get; set; }
        public string TERMINAL_NAME_LOC { get; set; }
        public string TRAN_DATE_TIME { get; set; }
        public string STAN { get; set; }
        public string COUNTRY_CODE { get; set; }
        List<FEEREQUEST> FEE { get; set; }

        public TRANSACTIONREQUEST()
        {
            FEE = new List<FEEREQUEST>();
        }
    }


    public class FEEREQUEST
    {
        public string DR_ACCT_NO { get; set; }
        public string CR_ACCT_NO { get; set; }
        public string AMOUNT { get; set; }
    }


    [XmlRoot("C24TRANRES")]
    public class TRANSACTIONRESPONSE
    {
        [XmlElement("AVAILABLE_BALANCE")]
        public string AVAILABLE_BALANCE { get; set; }

        [XmlElement("LEDGER_BALANCE")]
        public string LEDGER_BALANCE { get; set; }

        [XmlElement("BALANCE_CURRENCY")]
        public string BALANCE_CURRENCY { get; set; }

        [XmlElement("ACTION_CODE")]
        public string ACTION_CODE { get; set; }

        [XmlElement("STAN")]
        public string STAN { get; set; }

        [XmlElement("TRAN_DATE_TIME")]
        public string TRAN_DATE_TIME { get; set; }

        [XmlElement("COUNTRY_CODE")]
        public string COUNTRY_CODE { get; set; }
    }
}