//using System.Collections.Generic;
//using System.Data;
//using System.Data.Entity;
//using System.Data.Entity.Infrastructure;
//using System.Linq;
//using System.Net;
//using System.Net.Http;
//using System.Web.Http;
//using System.Web.Http.Description;
//using U_Collection.Models;
//using System;
//using System.Text.RegularExpressions;
//using System.Web.Script.Serialization;
//using Newtonsoft.Json; 
//using U_Collection.DataAccessLayer;

//namespace U_Collection.DAL
//{

//    public class Filter
//    {
//        public int page { get; set; }
//        public int pageSize { get; set; }
//        public string UserId { get; set; }
//        public string Prn { get; set; }
//    }

//    public class RegistrationDetails
//    {
//        public string Firstname { get; set; }
//        public string Lastname { get; set; }
//        public string Email { get; set; }
//        public string Phone { get; set; }
//        public string Username { get; set; }
//        public string Password { get; set; }
//        public string RegistrationID { get; set; }
//    }

//    public class CommonDataAccess : IDisposable
//    { 
//        private DataAccess da = new DataAccess(); 
//        public CommonDataAccess()
//        { 
//        }

//        #region Helper methodes
//        public GENERALPARAM getParam(string key)
//        {
//            return da.Single<GENERALPARAM>( p => p.ITEMKEY.Trim() == key.Trim());
//        }
//        public List<GENERALPARAM> getParams()
//        {
//            return da.Fetch<GENERALPARAM>();
//        }

//        public List<BANK> getBanks(int BankId = 0)
//        {
//            List<BANK> Banks = null;
//            if (BankId > 0)
//            {
//                Banks = da.Search<BANK>(x => x.BANKID == BankId); 
//            }
//            else
//            {
//                Banks = da.Fetch<BANK>();
//            }

//            return Banks;
//        }

//        public CUSTOMER getCustomer(int custID)
//        { 
//            return da.First<CUSTOMER>(x => x.CUSTOMERID == custID && x.STATUSID == 8, n => n.BRANCH);
//        }

         
 
//        public UTILITY getUtility(string name)
//        {
//            return da.Single<UTILITY>(x => x.NAME.Trim().ToUpper().Contains(name.Trim().ToUpper())); 
//        }

//        public List<BANK> getBanks(string BankName = "")
//        {
//            List<BANK> Banks = null;
//            if (BankName != "")
//            {
//                Banks = da.Search<BANK>(x => x.BANKNAME == BankName); 
//            }
//            else
//            {
//                Banks = da.Fetch<BANK>(); 
//            }

//            return Banks;
//        }

//        public List<BRANCH> getBraches(int BankId = 0)
//        {
//            List<BRANCH> Branches = null;
//            if (BankId > 0 )
//            {
//                Branches = da.Search<BRANCH>(x => x.BANKID == BankId); 
//            }
//            return Branches;
//        }

//        public List<BRANCH> getBraches(string BankName)
//        {
//            List<BRANCH> Branches = null;
//            BANK bk = da.Single<BANK>(x => x.BANKNAME == BankName); 
//            if (bk != null)
//            {
//                Branches = da.Search<BRANCH>(x => x.BANKID == bk.BANKID); 
//            }
             
//            return Branches;
//        }
 
//        public ACCOUNT getAccount(int Id)
//        {
//            return da.Single<ACCOUNT>(x => x.ID == Id); 
//        }

//        private RESULT validateAccount(string Acc_Name,string Acc_Number,string Acc_Branch)
//        {

//            RESULT result = new RESULT();
//            ACCOUNT account = new ACCOUNT();

//            try
//            {
//                if ((Acc_Name.Equals("") || Acc_Name.Equals(null)) || (Acc_Number.Equals("") || Acc_Number.Equals(null)) || (Acc_Branch.Equals("") || Acc_Branch.Equals(null)))
//                {
//                    result = new RESULT { SUCCESS = false,  MESSAGE = "Some parameter missing", DESCRIPTION = ""  };
//                }
//                else
//                {
//                    account = da.First<ACCOUNT>(x => x.ACCOUNTNO == Regex.Replace(Acc_Number, "[0-9]", "")); 
//                    if (account != null)
//                    {
//                        account = da.First<ACCOUNT>(x => x.ACCOUNTNO == Regex.Replace(Acc_Number, "[0-9]", "") & x.ACCOUNTNAME.Trim().ToUpper().Contains(Acc_Name.Trim().ToUpper()));
//                        if (account != null)
//                        {
//                            account = da.First<ACCOUNT>(x => x.ACCOUNTNO == Regex.Replace(Acc_Number, "[0-9]", "") & x.ACCOUNTNAME.Trim().ToUpper().Contains(Acc_Name.Trim().ToUpper()));
//                            if (account != null)
//                            {
                                

//                                result = new RESULT { SUCCESS = true, MESSAGE = JsonConvert.SerializeObject(account), DESCRIPTION = "Valid Account" };
//                            }
//                            else
//                            {
//                                result = new RESULT { SUCCESS = false, MESSAGE = "Invalid Account Branch",  DESCRIPTION = ""  };
//                            }
//                        }
//                        else
//                        {
//                            result = new RESULT { SUCCESS = false,  MESSAGE = "Invalid Account Name",  DESCRIPTION = "" };
//                        }
//                    }
//                    else
//                    {
//                        result = new RESULT { SUCCESS = false,  MESSAGE = "Invalid Account Number",  DESCRIPTION = ""};
//                    }

//                }

//            }
//            catch (Exception e)
//            {
//                result = new RESULT {  SUCCESS = false,  MESSAGE = "An error occured",  DESCRIPTION = e.Message };
//            }
//            return result;
//        }


//        public string generateReceiptNo()
//        {
//            return da.Random((int)RandomType.Reciept);
//        }

//        public string generateTransactionNo()
//        {
//            return da.Random((int)RandomType.Transaction);
//        }
//        public string generateTrackingNo()
//        {
//            return da.Random((int)RandomType.Trace);
//        }

//        public PAYMENTTYPES getPaymentType(string payment)
//        {
//          return  da.Single<PAYMENTTYPES>(x => x.TYPE == payment);
//        }

//        public List<PAYMENTTYPES> allPaymentType()
//        {
//            return da.Fetch<PAYMENTTYPES>();
//        }

//        public List<NWSC_AREAS> allPaymentArea()
//        {
//            return da.Fetch<NWSC_AREAS>();
//        }

//        public void Dispose()
//        {
//            GC.SuppressFinalize(this);
//        }

//        #endregion

//        #region Notification
//        public List<NOTIFICATIONS> getNotification(Filter Filter)
//        {
//            List<NOTIFICATIONS> result = null;
//            if (Filter != null)
//            {
//                int userId = Convert.ToInt32(Filter.UserId.Trim());
//               result = da.Search<NOTIFICATIONS>(n => n.CUSTOMERID == userId, Filter.page, Filter.pageSize, o => o.CREATED).ToList();
               
//            }
//            return result; 
//        }
//        public  void  deleteNotification(Int32 id)
//        {
//            try
//            {
//                da.Delete<NOTIFICATIONS>(da.Single<NOTIFICATIONS>(n => n.ID == id));
//            }
//            catch (Exception e)
//            {

//            }
           
//        }
//        #endregion

//        #region Payments
//        public List<VW_ALLTRANSACTIONS> getPayments(Filter Filter)
//        {
//            List<VW_ALLTRANSACTIONS> result = null;

//            if (Filter != null)
//            {
//                if (Filter.Prn != null && Filter.Prn != "")
//                {
//                    result = da.Search<VW_ALLTRANSACTIONS>(n => n.MAKER.Trim() == Filter.UserId.Trim() && n.PRN.Contains(Filter.Prn.Trim()), Filter.page, Filter.pageSize, o => o.PAYDATE);
//                }
//                else
//                {
//                    result = da.Search<VW_ALLTRANSACTIONS>(n => n.MAKER.Trim() == Filter.UserId.Trim(), Filter.page, Filter.pageSize, o => o.PAYDATE);
//                }
//            }

//            return result;
//        }
//        #endregion

//        #region Registration
//        public RESULT Register(RegistrationDetails customer)
//        {
            
//            RESULT result = new RESULT();
//            try
//            {
//                CUSTOMER cust = getCustomerRegId(customer.RegistrationID);
//                if (cust != null)
//                {
//                    if (customer.Firstname.Trim().ToUpper() == cust.SURNAME.Trim().ToUpper()
//                        && customer.Lastname.Trim().ToUpper() == cust.OTHERNAMES.Trim().ToUpper()
//                        && cust.PHONENO.Trim().ToUpper().Contains(customer.Phone.Trim().ToUpper()))
//                    {

//                        cust.PASSWORD = DataLogic.Encrypt(customer.Password);
//                        cust.USERNAME = customer.Username;
//                        cust.MODIFIED = DateTime.Now;
//                        cust.STATUSID = 8;
//                        da.Update<CUSTOMER>(cust);
//                        result.SUCCESS = true;
//                        result.MESSAGE = "Successful";
//                    }
//                    else
//                    {
//                        result.SUCCESS = false;
//                        result.MESSAGE = "Invalid Details";
//                    }

                    

//                }
//                else
//                {
//                    result.SUCCESS = false;
//                    result.MESSAGE = "Invalid Registration ID";
//                }
                 
//            }
//            catch (Exception e)
//            {
//                result.SUCCESS = false;
//                result.MESSAGE = "Failed";
//                result.DESCRIPTION = e.Message;
//            }

//            return result;
//        }

//        public RESULT Login(RegistrationDetails user)
//        {
//            RESULT result = new RESULT();
//            try
//            {
//                CUSTOMER User =  da.Single<CUSTOMER>( u => u.USERNAME.Trim().ToLower() == user.Username.Trim().ToLower() && u.STATUSID == 8);
//                if (User != null)
//                {
//                    if (User.PASSWORD ==DataLogic.Encrypt(user.Password.Trim()))
//                    {
//                        result.SUCCESS = true;
//                        result.MESSAGE = User.CUSTOMERID.ToString();
//                        User.FAILEDATTEMPTS = 0;
//                    }
//                    else
//                    {
//                        result.SUCCESS = false;
//                        result.MESSAGE = "Invalid password";
//                        User.FAILEDATTEMPTS = User.FAILEDATTEMPTS + 1;
//                        if (User.FAILEDATTEMPTS > 4)
//                        {
//                            User.STATUSID = 6;
//                            result.MESSAGE = "Exceeded maximum login Attempts. Account Locked";
//                        }

//                    }

//                    da.Update<CUSTOMER>(User);
                   
//                }
//                else
//                {
//                    result.SUCCESS = false;
//                    result.MESSAGE = "User not found";
//                }
               
//            }
//            catch (Exception e)
//            {
//                result.SUCCESS = false;
//                result.MESSAGE = "Failed";
//                result.DESCRIPTION = e.Message;
//            }

//            return result;
//        }

//        public CUSTOMER getCustomerRegId(string Regid)
//        {
//            return da.Single<CUSTOMER>(b => b.REGISTRATIONID == Regid && b.STATUSID == 1);
//        }

//        public DEVICES getDeviceCustomer(int CustomerId)
//        {
//            return da.Single<DEVICES>(b => b.CUSTOMERID == CustomerId);
//        }

//        public DEVICES registerDevice(int CustomerId,string DeviceType,string InstallationId)
//        {
//            DEVICES device = new DEVICES();
//            device = this.getDeviceCustomer(CustomerId);
//            if (device != null)
//            {
//                device.TYPE = DeviceType;
//                device.KEY = InstallationId;
//                da.Update<DEVICES>(device);
//            }
//            else
//            {
//                device = new DEVICES
//                {
//                    CUSTOMERID = CustomerId,
//                    TYPE = DeviceType,
//                    KEY = InstallationId
//                };
//                da.Insert<DEVICES>(device);

//            }

//            return device;
//        }

//        #endregion

//    }


//}