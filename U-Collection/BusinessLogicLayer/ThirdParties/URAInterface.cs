
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;
using U_Collection.Properties;
using U_Collection.URAGateway;
using U_Collection.URAPRNGenerator;

namespace U_Collection.BusinessLogicLayer.ThirdParties
{

    public class UraEncryption
    {
        public static string EncryptedData(string PlainStringToEncrypt, X509Certificate2 x509Cert_2)
        {
            string str2;
            try
            {
                if (x509Cert_2 == null)
                {
                    throw new Exception("Certificate x509Cert_2 can not be null");
                }
                string s = PlainStringToEncrypt.Trim();
                byte[] bytes = Encoding.ASCII.GetBytes(s);
                RSACryptoServiceProvider key = (RSACryptoServiceProvider)x509Cert_2.PublicKey.Key;
                str2 = Convert.ToBase64String(key.Encrypt(bytes, false));
            }
            catch (Exception exception)
            {
                throw exception;
            }
            return str2;
        }

        public static byte[] SignData(string data, X509Certificate2 x509Cert_2)
        {
            byte[] rgbSignature;
            try
            {
                if (x509Cert_2 == null)
                    throw new Exception("Certificate x509Cert_2 can not be null");
                RSACryptoServiceProvider privateKey = x509Cert_2.PrivateKey as RSACryptoServiceProvider;
                byte[] hash = new SHA1Managed().ComputeHash(new UnicodeEncoding().GetBytes(data));
                byte[] rgbHash = hash;
                rgbSignature = privateKey.SignHash(rgbHash, "SHA1");
                (x509Cert_2.PublicKey.Key as RSACryptoServiceProvider).VerifyHash(hash, CryptoConfig.MapNameToOID("SHA1"), rgbSignature);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return rgbSignature;
        }
    }



    public class URAInterface
    {
        private X509Certificate2 x509Cert_ura = new X509Certificate2(HttpContext.Current.Server.MapPath(Settings.Default.URACertificate));
        private X509Certificate2 x509Cert_bnk = new X509Certificate2(HttpContext.Current.Server.MapPath(Settings.Default.BankCertificate), Settings.Default.BankPassword, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable);
        private string APIUserName = Settings.Default.APIUserName;
        private string APIPassword = Settings.Default.APIPassword;
        private string BOULOGINID = Settings.Default.BOUPassword;
        private string BANK_SHORT_CODE = Settings.Default.BankCode;
        private UraPmtService service;

        public URAInterface()
        {
            this.service = new UraPmtService();
        }

        public PaymentRegEntity PullRegistrationDetails(string PRN)
        {
            PaymentRegEntity paymentRegEntity = new PaymentRegEntity();
            try
            {
                return this.service.GetPRNDetails(this.APIUserName, UraEncryption.EncryptedData(this.APIPassword, this.x509Cert_ura), this.BANK_SHORT_CODE, PRN);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string NotifyURAPayment(
          string PRN,
          string TIN,
          string AMOUNT,
          DateTime PAYMENTDATE,
          DateTime VALUEDATE,
          string BANKSTATUS,
          string BOUBRANCH,
          string TRANREF,
          string CHEQUENO = "",
          string REASON = "")
        {
            try
            {
                TransactionEntity[] transEntityArr = new TransactionEntity[1];
                TransactionEntity transactionEntity = new TransactionEntity();
                transEntityArr.Initialize();
                transactionEntity.Bank_cd = this.BANK_SHORT_CODE;
                transactionEntity.Prn = UraEncryption.EncryptedData(PRN, this.x509Cert_ura);
                transactionEntity.Tin = UraEncryption.EncryptedData(TIN, this.x509Cert_ura);
                transactionEntity.Amount = UraEncryption.EncryptedData(AMOUNT, this.x509Cert_ura);
                transactionEntity.Paid_dt = PAYMENTDATE.ToString("dd-MMM-yy");
                transactionEntity.Value_dt = VALUEDATE.ToString("dd-MMM-yy");
                transactionEntity.Status = BANKSTATUS;
                transactionEntity.Bank_branch_cd = BOUBRANCH;
                transactionEntity.Bank_tr_no = TRANREF;
                transactionEntity.Chq_no = CHEQUENO;
                transactionEntity.Reason = REASON;
                byte[] numArray = UraEncryption.SignData(transactionEntity.Bank_cd + transactionEntity.Prn + transactionEntity.Tin + transactionEntity.Amount + transactionEntity.Paid_dt + transactionEntity.Value_dt + transactionEntity.Status + transactionEntity.Bank_branch_cd + transactionEntity.Bank_tr_no + transactionEntity.Chq_no + transactionEntity.Reason, this.x509Cert_bnk);
                transactionEntity.Signature = numArray;
                transEntityArr[0] = transactionEntity;
                return this.service.NotifyUraPayment(this.APIUserName, UraEncryption.EncryptedData(this.APIPassword, this.x509Cert_ura), transEntityArr)[0];
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public BouEntity NotifyURABOUTransfer(
          string AMOUNT,
          string ACCOUNT,
          DateTime BOUDATE,
          DateTime BANKDATE)
        {
            BouEntity bouEntity = new BouEntity();
            try
            {
                return this.service.NotifyBouTransfer(this.APIUserName, UraEncryption.EncryptedData(this.APIPassword, this.x509Cert_ura), new BouEntity()
                {
                    Amount = UraEncryption.EncryptedData(AMOUNT, this.x509Cert_ura),
                    Bank_cd = this.BOULOGINID,
                    Bou_value_dt = BOUDATE.ToString("dd-MMM-yy"),
                    Coll_value_dt = BANKDATE.ToString("dd-MMM-yy"),
                    Source_acc_no = UraEncryption.EncryptedData(ACCOUNT, this.x509Cert_ura)
                });
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
    public class URAPRNInterface
    {
        private X509Certificate2 x509Cert_ura = new X509Certificate2(HttpContext.Current.Server.MapPath(Settings.Default.URACertificate2));
        private X509Certificate2 x509Cert_bnk = new X509Certificate2(HttpContext.Current.Server.MapPath(Settings.Default.BankCertificate2), Settings.Default.BankPassword2, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable);
        private string APIUserName = Settings.Default.APIUserName2;
        private string APIPassword = Settings.Default.APIPassword2;
        private string BANK_SHORT_CODE = Settings.Default.BankCode;
        private URAPaymentServices services2;

        public URAPRNInterface()
        {
            this.services2 = new URAPaymentServices();
        }

        public PRNStatusDataContractPRNStatus CheckPRNStatus(string strPRN)
        {
            string str = UraEncryption.EncryptedData(this.APIUserName + this.APIPassword, this.x509Cert_ura);
            byte[] concatenatedUsernamePasswordSignature = UraEncryption.SignData(str, this.x509Cert_bnk);
            return this.services2.CheckPRNStatus(strPRN, concatenatedUsernamePasswordSignature, str, this.APIUserName);
        }

        public PaymentRegistrationDetailDataContractPaymentRegistrationDetail GetPRN(
          PmtRegistrationDataContractPaymentRegistration PRNRequest)
        {
            string str = UraEncryption.EncryptedData(this.APIUserName + this.APIPassword, this.x509Cert_ura);
            byte[] concatenatedUsernamePasswordSignature = UraEncryption.SignData(str, this.x509Cert_bnk);
            return this.services2.GetPRN(PRNRequest, concatenatedUsernamePasswordSignature, str, this.APIUserName);
        }

        public BankAccountDetailsContractBankAccountDetails GetURABankAccountDetails(
          string BankCode)
        {
            string str = UraEncryption.EncryptedData(this.APIUserName + this.APIPassword, this.x509Cert_ura);
            byte[] concatenatedUsernamePasswordSignature = UraEncryption.SignData(str, this.x509Cert_bnk);
            return this.services2.GetURABankAccountDetails(BankCode, concatenatedUsernamePasswordSignature, str, this.APIUserName);
        }

        public ClientRegistration GetClientRegistration(string TIN)
        {
            string str = UraEncryption.EncryptedData(this.APIUserName + this.APIPassword, this.x509Cert_ura);
            byte[] concatenatedUsernamePasswordSignature = UraEncryption.SignData(str, this.x509Cert_bnk);
            return this.services2.GetClientRegistration(TIN, concatenatedUsernamePasswordSignature, str, this.APIUserName);
        }

        //public UpdateBankResponse UpdateBank(string prnData, string bankCode)
        //{
        //    string str = UraEncryption.EncryptedData(this.APIUserName + this.APIPassword, this.x509Cert_ura);
        //    byte[] concatenatedUsernamePasswordSignature = UraEncryption.SignData(str, this.x509Cert_bnk);
        //    return this.services2.UpdateBank(prnData, bankCode, concatenatedUsernamePasswordSignature, str, this.APIUserName);
        //}

        public PaymentRegistrationDetailDataContractPaymentRegistrationDetail GetPRN_Foreign_Currency(
          PmtRegistrationDataContractPaymentRegistration PRNRequest)
        {
            string str = UraEncryption.EncryptedData(this.APIUserName + this.APIPassword, this.x509Cert_ura);
            byte[] concatenatedUsernamePasswordSignature = UraEncryption.SignData(str, this.x509Cert_bnk);
            return this.services2.GetPRN_Foreign_Currency(PRNRequest, concatenatedUsernamePasswordSignature, str, this.APIUserName);
        }

        public AssessmentDataContractNTRAssessment[] GetAssessmentAmount(
          GetAssessmentDataContractGetNTRAssessment[] ntrRequest)
        {
            string str = UraEncryption.EncryptedData(this.APIUserName + this.APIPassword, this.x509Cert_ura);
            byte[] concatenatedUsernamePasswordSignature = UraEncryption.SignData(str, this.x509Cert_bnk);
            return this.services2.GetAssessmentAmount(ntrRequest, concatenatedUsernamePasswordSignature, str, this.APIUserName);
        }
    }

}