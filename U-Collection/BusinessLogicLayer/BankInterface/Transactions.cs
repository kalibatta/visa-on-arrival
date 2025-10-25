using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using U_Collection.DataAccessLayer.Models;
using U_Collection.FinacleInterface;

namespace U_Collection.BusinessLogicLayer.BankInterface
{
    public class FinacleTransactions
    {
        Finacle finacle = new Finacle();


        private TRANSACTIONREQUEST TranObject(UPLOADDATA o)
        {
            return new TRANSACTIONREQUEST
            {
                COUNTRY_CODE = o.COUNTRY_CODE,
                CR_ACCT_NUM = o.CREDIT_ACCOUNT,
                DR_ACCT_NUM = o.DEBIT_ACCOUNT,
                PROCESSING_CODE = o.PROCESSING_CODE,
                RESERVED_FLD_1 = o.NARRATION,
                STAN = o.STANID,
                TRAN_AMT = (o.AMOUNT * 100).ToString("0"),
                TRAN_CRNCY_CODE = o.CURRENCY_CODE,
                TRAN_DATE_TIME = ((DateTime)o.PAY_DATE).ToString("yyyyMMddhhmmss"),
                VALUE_DATE = ((DateTime)o.VALUE_DATE).ToString("yyyyMMdd")
            };
        }

        public TRANSACTIONRESPONSE postTransaction(UPLOADDATA u)
        {  
            return makeTransaction(TranObject(u));
        }




        public ACCOUNTRESPONSE getAccountDetails(ACCOUNTREQUEST request)
        {
            ACCOUNTRESPONSE response = new ACCOUNTRESPONSE();
            try
            {
                string finreq = this.WrapperAccountRequest(request);
                var finresp = finacle.sendTransaction(finreq);

                if (!string.IsNullOrEmpty(finresp))
                {
                    response = DeserializeAccount(finresp);
                }

            }
            catch (Exception ex)
            {

            }

            return response;

        }

        public TRANSACTIONRESPONSE makeTransaction(TRANSACTIONREQUEST request)
        {
            TRANSACTIONRESPONSE response = new TRANSACTIONRESPONSE();

            string finreq = this.WrapperTransaction(request);
            var finresp = finacle.sendTransaction(finreq);

            if (!string.IsNullOrEmpty(finresp))
            { 
                response = DeserializeTransaction(finresp);
            }

            return response;

        }

        private string WrapperAccountRequest(ACCOUNTREQUEST request)
        {
            return string.Format("<![CDATA[<C24TRANREQ><PROCESSING_CODE>{0}</PROCESSING_CODE><DR_ACCT_NUM>{1}</DR_ACCT_NUM><TRAN_CRNCY_CODE>{2}</TRAN_CRNCY_CODE><COUNTRY_CODE>{3}</COUNTRY_CODE></C24TRANREQ>]]>", request.PROCESSING_CODE, request.DR_ACCT_NUM, request.TRAN_CRNCY_CODE, request.COUNTRY_CODE);
        }

        private string WrapperTransaction(TRANSACTIONREQUEST request)
        {
            return string.Format("<![CDATA[<C24TRANREQ><STAN>{0}</STAN><TRAN_DATE_TIME>{1}</TRAN_DATE_TIME><TRAN_AMT>{2}</TRAN_AMT><PROCESSING_CODE>{3}</PROCESSING_CODE><TRAN_CRNCY_CODE>{4}</TRAN_CRNCY_CODE><COUNTRY_CODE>{5}</COUNTRY_CODE><VALUE_DATE>{6}</VALUE_DATE><DR_ACCT_NUM>{7}</DR_ACCT_NUM><CR_ACCT_NUM>{8}</CR_ACCT_NUM><RESERVED_FLD_1>{9}</RESERVED_FLD_1></C24TRANREQ>]]>", request.STAN, request.TRAN_DATE_TIME, request.TRAN_AMT, request.PROCESSING_CODE, request.TRAN_CRNCY_CODE, request.COUNTRY_CODE, request.VALUE_DATE, request.DR_ACCT_NUM, request.CR_ACCT_NUM, request.RESERVED_FLD_1);
        }

        //private Dictionary<string, string> Digest(string Text)
        //{
        //    Dictionary<string, string> response = null;
        //    XDocument xmlresponse = XDocument.Parse(Text);
        //    response = xmlresponse.Root.Elements().ToDictionary(e => e.Name.LocalName, e => e.Value);
        //    return response;

        //}

        private ACCOUNTRESPONSE DeserializeAccount(string text)
        {
            ACCOUNTRESPONSE response = null;
            XmlSerializer serializer = new XmlSerializer(typeof(ACCOUNTRESPONSE));
            using (TextReader reader = new StringReader(text))
            {
                response = (ACCOUNTRESPONSE)serializer.Deserialize(reader);
            }
            return response;
        }
        private TRANSACTIONRESPONSE DeserializeTransaction(string text)
        {
            TRANSACTIONRESPONSE response = null;
            XmlSerializer serializer = new XmlSerializer(typeof(TRANSACTIONRESPONSE));
            using (TextReader reader = new StringReader(text))
            {
                response = (TRANSACTIONRESPONSE)serializer.Deserialize(reader);
            }
            return response;

        }


        public string FinacleError(string Error)
        {
            string Reason = "";
            switch (Error)
            {
                case "000":
                    Reason = "Successful";
                    break;
                case "111":
                    Reason = "Invalid scheme type";
                    break;
                case "114":
                    Reason = "Invalid account number ";
                    break;
                case "115":
                    Reason = "Requested function not supported (First two digits of processing code or Function code is invalid)";
                    break;
                case "116":
                    Reason = "Insufficient funds ";
                    break;
                case "119":
                    Reason = "Transaction not permitted to card holder";
                    break;
                case "121":
                    Reason = "Withdrawal amount limit exceeded. ";
                    break;
                case "163":
                    Reason = "Invalid Cheque Status";
                    break;
                case "180":
                    Reason = "Transfer Limit Exceeded ";
                    break;
                case "181":
                    Reason = "Cheques are in different books";
                    break;
                case "182":
                    Reason = "Not all cheques could be stopped";
                    break;
                case "183":
                    Reason = "Cheque not issued to this account";
                    break;
                case "184":
                    Reason = "Requested Block operation failed since Account is closed/frozen. Account status is sent in ISO field 125. Note that brokerage requests can be processed on a Credit freeze account and not permitted on Total Freeze/Debit freeze/Closed Accounts.";
                    break;
                case "185":
                    Reason = "Invalid Currency/Transaction Amount";
                    break;
                case "186":
                    Reason = "Block Not does";
                    break;
                case "187":
                    Reason = "Cheque Stopped";
                    break;
                case "188":
                    Reason = "Invalid Rate Currency Combination";
                    break;
                case "189":
                    Reason = "Cheque Book Already Issued";
                    break;
                case "190":
                    Reason = "DD Already Paid";
                    break;
                case "800":
                    Reason = "Network message was accepted";
                    break;
                case "902":
                    Reason = "Invalid transaction (Invalid function code within network management messages)";
                    break;
                case "904":
                    Reason = "Format Error (Any format related errors etc) ";
                    break;
                case "906":
                    Reason = "Cut-over in progress (When Stand-in Server is handing over control to FiNACLE. ";
                    break;
                case "907":
                    Reason = "Card issuer inoperative (When BancsConnect cannot contact FiNACLE and cannot do stand-in processing.) ";
                    break;
                case "909":
                    Reason = "System malfunction (Sent by BancsConnect for errors like database corrupted) ";
                    break;
                case "911":
                    Reason = "Card issuer timed out (BancsConnect contacts FiNACLE and FiNACLE times out and BancsConnect cannot do stand-in processing)";
                    break;
                case "913":
                    Reason = "Duplicate transmission. This error is returned if a duplicate message is received and the transaction amount is different. ";
                    break;
                default:
                    Reason = "Unknown Error";
                    break;
            }

            return Reason;
        }

    }
}