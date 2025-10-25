
using System.Collections.Generic;
using System;
using System.Web.UI.WebControls;
using System.Data;
using System.Linq;
using System.Data.SqlClient;
using U_Collection.DataAccessLayer;
using U_Collection.DataAccessLayer.Models;

namespace U_Collection.BusinessLogicLayer.DataLogic
{
    public class DataMap
    {
        private DataAccess da = new DataAccess();
        public DataMap() { }

        public void LoadOperators(DropDownList d)
        {
            d.DataSource = (object)Common.Operators();
            d.DataTextField = "Label";
            d.DataValueField = "Operator";
            d.DataBind();
        }

        public void LoadLisItems(DropDownList d, List<ItemList> l, bool add = false)
        {
            if (add)
                l.Insert(0, new ItemList()
                {
                    Text = "---SELECT---",
                    Value = ""
                });
            d.DataSource = (object)l;
            d.DataTextField = "Text";
            d.DataValueField = "Value";
            d.DataBind();
        }

        public void LoadLisItems(CheckBoxList d, List<ItemList> l, bool add = false)
        {
            if (add)
                l.Insert(0, new ItemList()
                {
                    Text = "---SELECT---",
                    Value = ""
                });
            d.DataSource = (object)l;
            d.DataTextField = "Text";
            d.DataValueField = "Value";
            d.DataBind();
        }

        public void LoadLisItems(RadioButtonList d, List<ItemList> l, bool add = false)
        {
            if (add)
                l.Insert(0, new ItemList()
                {
                    Text = "---SELECT---",
                    Value = ""
                });
            d.DataSource = (object)l;
            d.DataTextField = "Text";
            d.DataValueField = "Value";
            d.DataBind();
        }

        public void LoadLisItems(ListBox d, List<ItemList> l, bool add = false)
        {
            if (add)
                l.Insert(0, new ItemList()
                {
                    Text = "---SELECT---",
                    Value = ""
                });
            d.DataSource = (object)l;
            d.DataTextField = "Text";
            d.DataValueField = "Value";
            d.DataBind();
        }

        public List<STATUS> getStatus()
        {
            return this.da.Fetch<STATUS>();
        }

        public List<BANK> getBanks(List<SearchParam> filter)
        {
            return this.da.Search<BANK>(PredicateBuilder.BuildPredicate<BANK>(filter));
        }

        public List<BANK> getBanks()
        {
            return this.da.Fetch<BANK>();
        }

        public List<BANK> getBanks(string key)
        {
            return this.da.Search<BANK>((s => s.BANKCODE.Trim().ToUpper().Contains(key.Trim().ToUpper()) || s.BANKNAME.Trim().ToUpper().Contains(key.Trim().ToUpper())));
        }

        public BANK getBankCode(string bankcode)
        {
            return this.da.Single<BANK>((b => b.BANKCODE == bankcode));
        }

        public BANK getBankId(int entityid)
        {
            return this.da.Single<BANK>((b => b.BANKID == entityid));
        }

        public void deleteBank(BANK entity)
        {
            this.da.Delete<BANK>(new BANK[1] { entity });
        }

        public void addBank(BANK entity)
        {
            this.da.Insert<BANK>(new BANK[1] { entity });
        }

        public void updateBank(BANK entity)
        {
            this.da.Update<BANK>(new BANK[1] { entity });
        }

        public List<BRANCH> getBranchs(List<SearchParam> parameters)
        {
            return this.da.Search<BRANCH>(PredicateBuilder.BuildPredicate<BRANCH>(parameters), (b => b.BANK));
        }

        public List<BRANCH> getBranchs(int bankId)
        {
            return this.da.Search<BRANCH>((b => b.BANKID == bankId));
        }

        public List<BRANCH> getBranchsByBankCode(string Bankcode)
        {
            return this.da.Search<BRANCH>((b => b.BANK.BANKCODE == Bankcode));
        }

        public List<BRANCH> getBranchs()
        {
            return this.da.Fetch<BRANCH>((b => b.BANK));
        }

        public List<BRANCH> getBranchsBank()
        {
            int bkid = this.getBankCode(this.getConfig("BANK_CODE").SYSCONFIGVALUE.Trim()).BANKID;
            return this.da.Search<BRANCH>((b => b.BANKID == bkid));
        }

        public List<BRANCH> getBranchSearch(List<SearchParam> parameters)
        {
            return this.da.Search<BRANCH>(PredicateBuilder.BuildPredicate<BRANCH>(parameters), (b => b.BANK));
        }

        public BRANCH getBranchId(int branchid)
        {
            return this.da.First<BRANCH>((b => b.BRANCHID == branchid), (x => x.BANK));
        }

        public BRANCH getBranchCode(string branchcode)
        {
            return this.da.Single<BRANCH>((b => b.BRANCHCODE == branchcode));
        }

        public void deleteBranch(BRANCH branch)
        {
            this.da.Delete<BRANCH>(new BRANCH[1] { branch });
        }

        public void addBranch(BRANCH branch)
        {
            this.da.Insert<BRANCH>(new BRANCH[1] { branch });
        }

        public void updateBranch(BRANCH branch)
        {
            this.da.Update<BRANCH>(new BRANCH[1] { branch });
        }

        public byte[] getImage(int id = 0)
        {
            return this.da.First<UTILITY>((x => x.UTILITYID == id)).LOGO;
        }

        public URAPAYMENTS getURAPaymentPRN(string prn)
        {
            return this.da.Single<URAPAYMENTS>((b => b.PRN.Trim() == prn.Trim()));
        }

        public IMIGRATIONPAYMENTS getVisaPaymentPRN(string prn)
        {
            return this.da.Single<IMIGRATIONPAYMENTS>((b => b.PRN.Trim() == prn.Trim() && b.PAID == false));
        }

        public RENTALPAYMENTS getRentalPayment(string tenantCode, DateTime startDate)
        {
            return this.da.Single<RENTALPAYMENTS>((b => b.TENANTCODE.Trim() == tenantCode.Trim() && b.START_DATE == startDate && b.PAYMENT_STATUS.Trim() != "X"));
        }

        public RENTALPAYMENTS getRentalPayment(string bankRef)
        {
            return this.da.Single<RENTALPAYMENTS>((b => b.BANK_REFERENCE == bankRef));
        }

        public List<VW_URAPAYMENTS> getURAPaymentSearch(List<SearchParam> parameters)
        {
            return this.da.Search<VW_URAPAYMENTS>(PredicateBuilder.BuildPredicate<VW_URAPAYMENTS>(parameters));
        }

        public List<VW_IMIGRATIONPAYMENTS> getVisaPaymentSearch(
          List<SearchParam> parameters)
        {
            return this.da.Search<VW_IMIGRATIONPAYMENTS>(PredicateBuilder.BuildPredicate<VW_IMIGRATIONPAYMENTS>(parameters));
        }

        public List<VW_RENTALPAYMENTS> getRentalPaymentSearch(
          List<SearchParam> parameters)
        {
            return this.da.Search<VW_RENTALPAYMENTS>(PredicateBuilder.BuildPredicate<VW_RENTALPAYMENTS>(parameters));
        }

        public List<VW_RENTAL_TRANSACTION_TOAUTHORIZE> getRentalAuthorizePaymentSearch(
          List<SearchParam> parameters)
        {
            return this.da.Search<VW_RENTAL_TRANSACTION_TOAUTHORIZE>(PredicateBuilder.BuildPredicate<VW_RENTAL_TRANSACTION_TOAUTHORIZE>(parameters));
        }

        public List<VW_URA_TRANSACTION_TOAUTHORIZE> getURAAuthorizePaymentSearch(
          List<SearchParam> parameters)
        {
            return this.da.Search<VW_URA_TRANSACTION_TOAUTHORIZE>(PredicateBuilder.BuildPredicate<VW_URA_TRANSACTION_TOAUTHORIZE>(parameters));
        }

        public List<VW_URA_CLEARING_TRANSACTION> getURAClearingPaymentSearch(
          List<SearchParam> parameters)
        {
            return this.da.Search<VW_URA_CLEARING_TRANSACTION>(PredicateBuilder.BuildPredicate<VW_URA_CLEARING_TRANSACTION>(parameters));
        }

        public List<VW_RENTAL_CLEARING_TRANSACTION> getRentalClearingPaymentSearch(
          List<SearchParam> parameters)
        {
            return this.da.Search<VW_RENTAL_CLEARING_TRANSACTION>(PredicateBuilder.BuildPredicate<VW_RENTAL_CLEARING_TRANSACTION>(parameters));
        }

        public URAPAYMENTS getURAPaymentId(int id)
        {
            return this.da.Single<URAPAYMENTS>((b => b.PAYMENTID == id));
        }

        public RENTALPAYMENTS getRentalPaymentId(int id)
        {
            return this.da.Single<RENTALPAYMENTS>((b => b.PAYMENTID == (Decimal)id));
        }

        public IMIGRATIONPAYMENTS getVisaPaymentId(int id)
        {
            return this.da.Single<IMIGRATIONPAYMENTS>((b => b.TRANSACTIONID == (Decimal)id));
        }

        public void addURAPayment(URAPAYMENTS entity)
        {
            this.da.Insert<URAPAYMENTS>(new URAPAYMENTS[1]
            {
        entity
            });
        }

        public void addVisaPayment(IMIGRATIONPAYMENTS entity)
        {
            this.da.Insert<IMIGRATIONPAYMENTS>(new IMIGRATIONPAYMENTS[1]
            {
        entity
            });
        }

        public void addRentalPayment(RENTALPAYMENTS entity)
        {
            this.da.Insert<RENTALPAYMENTS>(new RENTALPAYMENTS[1]
            {
        entity
            });
        }

        public void updateURAPayment(URAPAYMENTS entity)
        {
            this.da.Update<URAPAYMENTS>(new URAPAYMENTS[1]
            {
        entity
            });
        }

        public void updateVisaPayment(IMIGRATIONPAYMENTS entity)
        {
            this.da.Update<IMIGRATIONPAYMENTS>(new IMIGRATIONPAYMENTS[1]
            {
        entity
            });
        }

        public void updateRentalPayment(RENTALPAYMENTS entity)
        {
            this.da.Update<RENTALPAYMENTS>(new RENTALPAYMENTS[1]
            {
        entity
            });
        }

        public List<UTILITY> getUtilities()
        {
            return this.da.Fetch<UTILITY>();
        }

        public UTILITY getUtilityByName(string key)
        {
            return this.da.Single<UTILITY>((b => b.COMPANY == key));
        }

        public UTILITY getUtilityId(int id)
        {
            return this.da.Single<UTILITY>((b => b.UTILITYID == id));
        }

        public void deleteUtility(UTILITY entity)
        {
            this.da.Delete<UTILITY>(new UTILITY[1]
            {
        entity
            });
        }

        public void addUtility(UTILITY entity)
        {
            this.da.Insert<UTILITY>(new UTILITY[1]
            {
        entity
            });
        }

        public void updateUtility(UTILITY entity)
        {
            this.da.Update<UTILITY>(new UTILITY[1]
            {
        entity
            });
        }

        public List<CURRENCY> getCurrencySearch(List<SearchParam> parameters)
        {
            return this.da.Search<CURRENCY>(PredicateBuilder.BuildPredicate<CURRENCY>(parameters));
        }

        public List<RENTALCLIENTS> getRentalClientSearch(List<SearchParam> parameters)
        {
            return this.da.Search<RENTALCLIENTS>(PredicateBuilder.BuildPredicate<RENTALCLIENTS>(parameters));
        }

        public List<CURRENCY> getCurrencys()
        {
            return this.da.Fetch<CURRENCY>();
        }

        public CURRENCY getCurrencyId(int id)
        {
            return this.da.Single<CURRENCY>((b => b.CURRENCYID == id));
        }

        public RENTALCLIENTS getRentalClientId(int id)
        {
            return this.da.Single<RENTALCLIENTS>((b => b.CLIENTID == (Decimal)id));
        }

        public CURRENCY getCurrencyByCode(string iso)
        {
            return this.da.Single<CURRENCY>((b => b.ISOCODE == iso));
        }

        public RENTALCLIENTS getRentalClientCode(string code)
        {
            return this.da.Single<RENTALCLIENTS>((b => b.CLIENTCODE == code));
        }

        public void deleteCurrency(CURRENCY entity)
        {
            this.da.Delete<CURRENCY>(new CURRENCY[1]
            {
        entity
            });
        }

        public void deleteRentalClient(RENTALCLIENTS entity)
        {
            this.da.Delete<RENTALCLIENTS>(new RENTALCLIENTS[1]
            {
        entity
            });
        }

        public void addCurrency(CURRENCY entity)
        {
            this.da.Insert<CURRENCY>(new CURRENCY[1]
            {
        entity
            });
        }

        public void addRentalClient(RENTALCLIENTS entity)
        {
            this.da.Insert<RENTALCLIENTS>(new RENTALCLIENTS[1]
            {
        entity
            });
        }

        public void updateCurrency(CURRENCY entity)
        {
            this.da.Update<CURRENCY>(new CURRENCY[1]
            {
        entity
            });
        }

        public void updateRentalClient(RENTALCLIENTS entity)
        {
            this.da.Update<RENTALCLIENTS>(new RENTALCLIENTS[1]
            {
        entity
            });
        }

        public List<UPLOADPARAM> getUploadparamSearch(List<SearchParam> parameters)
        {
            return this.da.Search<UPLOADPARAM>(PredicateBuilder.BuildPredicate<UPLOADPARAM>(parameters),(x => x.CURRENCY)  );
        }

        public List<UPLOADPARAM> getUploadparamByBranch(int branchId)
        {
            return this.da.Search<UPLOADPARAM>((x => x.BRANCHID == branchId), (x => x.CURRENCY));
        }

        public List<UPLOADPARAM> getUploadparams()
        {
            return this.da.Fetch<UPLOADPARAM>();
        }

        public UPLOADPARAM getUploadparamId(int id)
        {
            return this.da.Single<UPLOADPARAM>((b => b.CURRENCYID == id));
        }

        public void deleteUploadparam(UPLOADPARAM entity)
        {
            this.da.Delete<UPLOADPARAM>(new UPLOADPARAM[1]
            {
        entity
            });
        }

        public void addUploadparam(UPLOADPARAM entity)
        {
            this.da.Insert<UPLOADPARAM>(new UPLOADPARAM[1]
            {
        entity
            });
        }

        public void updateUploadparam(UPLOADPARAM entity)
        {
            this.da.Update<UPLOADPARAM>(new UPLOADPARAM[1]
            {
        entity
            });
        }

        public void updateUpload(UPLOADDATA entity)
        {
            this.da.Update<UPLOADDATA>(new UPLOADDATA[1]
            {
        entity
            });
        }

        public List<TELLERLIMITS> getTellerLimits(int id)
        {
            return this.da.Search<TELLERLIMITS>((x => x.USERID == id), (y => y.CURRENCY) );
        }

        public TELLERLIMITS getTellerLimitId(int id)
        {
            return this.da.Single<TELLERLIMITS>((b => b.LIMITID == id));
        }

        public void deleteTellerLimit(TELLERLIMITS entity)
        {
            this.da.Delete<TELLERLIMITS>(new TELLERLIMITS[1]
            {
        entity
            });
        }

        public void addTellerLimit(TELLERLIMITS entity)
        {
            this.da.Insert<TELLERLIMITS>(new TELLERLIMITS[1]
            {
        entity
            });
        }

        public void updateTellerLimit(TELLERLIMITS entity)
        {
            this.da.Update<TELLERLIMITS>(new TELLERLIMITS[1]
            {
        entity
            });
        }

        public List<HOLIDAY> getHolidaySearch(List<SearchParam> parameters)
        {
            return this.da.Search<HOLIDAY>(PredicateBuilder.BuildPredicate<HOLIDAY>(parameters), (x => x.STATUS) );
        }

        public List<HOLIDAY> getHolidays()
        {
            return this.da.Fetch<HOLIDAY>();
        }

        public HOLIDAY getHolidayId(int id)
        {
            return this.da.Single<HOLIDAY>((b => b.HOLIDAYID == id));
        }

        public void deleteHoliday(HOLIDAY entity)
        {
            this.da.Delete<HOLIDAY>(new HOLIDAY[1]
            {
        entity
            });
        }

        public void addHoliday(HOLIDAY entity)
        {
            this.da.Insert<HOLIDAY>(new HOLIDAY[1]
            {
        entity
            });
        }

        public void updateHoliday(HOLIDAY entity)
        {
            this.da.Update<HOLIDAY>(new HOLIDAY[1]
            {
        entity
            });
        }

        public List<URAPAYMENTTYPES> getUraPaymentTypeSearch( List<SearchParam> parameters)
        {
            return this.da.Search<URAPAYMENTTYPES>(PredicateBuilder.BuildPredicate<URAPAYMENTTYPES>(parameters));
        }

        public List<URAPAYMENTTYPES> getUraPaymentTypes()
        {
            return this.da.Search<URAPAYMENTTYPES>((x => x.ACTIVE == true));
        }

        public URAPAYMENTTYPES getUraPaymentTypeId(int id)
        {
            return this.da.Single<URAPAYMENTTYPES>((b => b.URAPAYMENTTYPEID == id));
        }


        public List<COUNTRY> getUraCountrySearch( List<SearchParam> parameters)
        {
            return this.da.Search<COUNTRY>(PredicateBuilder.BuildPredicate<COUNTRY>(parameters));
        }

        public List<COUNTRY> getUraCountry()
        {
            return this.da.Fetch<COUNTRY>();
        }

        public COUNTRY getUraCountryId(int id)
        {
            return this.da.Single<COUNTRY>((b => b.COUNTRYID == id));
        }




        public List<DCICENTRYPOINTS> getDcicEntryPointSearch(
          List<SearchParam> parameters)
        {
            return this.da.Search<DCICENTRYPOINTS>(PredicateBuilder.BuildPredicate<DCICENTRYPOINTS>(parameters));
        }

        public List<DCICENTRYPOINTS> getDcicEntryPoints(int branchId)
        {
            return this.da.Fetch<DCICENTRYPOINTS>();
        }

        public DCICENTRYPOINTS getDcicEntryPointId(int id)
        {
            return this.da.Single<DCICENTRYPOINTS>((b => b.DCICENTRYPOINTID == id));
        }

        public List<CONTRACT> getContracts()
        {
            return this.da.Fetch<CONTRACT>();
        }

        public List<CONTRACT> getContractsByCompany(string businessname)
        {
            return this.da.Search<CONTRACT>((x => x.UTILITY.BUSINESSNAME == businessname), (x => x.CURRENCY) );
        }

        public List<CONTRACT> getContractsSearch(List<SearchParam> parameters)
        {
            return this.da.Search<CONTRACT>(PredicateBuilder.BuildPredicate<CONTRACT>(parameters), (x => x.CURRENCY) );
        }

        public CONTRACT getContractId(int id)
        {
            return this.da.Single<CONTRACT>((b => b.CONTRACTID == id));
        }

        public void deleteContract(CONTRACT entity)
        {
            this.da.Delete<CONTRACT>(new CONTRACT[1]
            {
        entity
            });
        }

        public void addContract(CONTRACT entity)
        {
            this.da.Insert<CONTRACT>(new CONTRACT[1]
            {
        entity
            });
        }

        public void updateContract(CONTRACT entity)
        {
            this.da.Update<CONTRACT>(new CONTRACT[1]
            {
        entity
            });
        }

        public List<GENERALPARAM> getParameters()
        {
            return this.da.Fetch<GENERALPARAM>();
        }

        public GENERALPARAM getParameterId(int id)
        {
            return this.da.Single<GENERALPARAM>( (b => b.ID == id));
        }

        public GENERALPARAM getParameterKey(string key)
        {
            return this.da.Single<GENERALPARAM>( (b => b.ITEMKEY == key));
        }

        public List<GENERALPARAM> getParameter(string key)
        {
            return this.da.Search<GENERALPARAM>( (b => b.ITEMKEY == key));
        }

        public void deleteParameter(GENERALPARAM entity)
        {
            this.da.Delete<GENERALPARAM>(new GENERALPARAM[1]
            {
        entity
            });
        }

        public void addParameter(GENERALPARAM entity)
        {
            this.da.Insert<GENERALPARAM>(new GENERALPARAM[1]
            {
        entity
            });
        }

        public void updateParameter(GENERALPARAM entity)
        {
            this.da.Update<GENERALPARAM>(new GENERALPARAM[1]
            {
        entity
            });
        }

        public List<GENERALPARAM> getParameterSearch(string key = "", string value = "")
        {
            List<GENERALPARAM> generalparamList = new List<GENERALPARAM>();
            if (key != "" && key != null)
                generalparamList = this.da.Search<GENERALPARAM>( (b => b.ITEMKEY.Trim().ToUpper().Contains(key.Trim().ToUpper())));
            else if (value != "" && value != null)
                generalparamList = this.da.Search<GENERALPARAM>( (b => b.ITEMVALUE.Trim().ToUpper().Contains(value.Trim().ToUpper())));
            return generalparamList;
        }

        public List<SECURITYPARAM> getSecuritys()
        {
            return this.da.Fetch<SECURITYPARAM>();
        }

        public SECURITYPARAM getSecurityId(int id)
        {
            return this.da.Single<SECURITYPARAM>( (b => b.SECURITYPARAMID == id));
        }

        public SECURITYPARAM getSecurityKey(string key)
        {
            return this.da.Single<SECURITYPARAM>( (b => b.PARAMNAME == key));
        }

        public List<SECURITYPARAM> getSecurity(string key)
        {
            return this.da.Search<SECURITYPARAM>( (b => b.PARAMNAME == key));
        }

        public void deleteSecurity(SECURITYPARAM entity)
        {
            this.da.Delete<SECURITYPARAM>(new SECURITYPARAM[1]
            {
        entity
            });
        }

        public void addSecurity(SECURITYPARAM entity)
        {
            this.da.Insert<SECURITYPARAM>(new SECURITYPARAM[1]
            {
        entity
            });
        }

        public void updateSecurity(SECURITYPARAM entity)
        {
            this.da.Update<SECURITYPARAM>(new SECURITYPARAM[1]
            {
        entity
            });
        }

        public List<SECURITYPARAM> getSecuritySearch(string key = "", string value = "")
        {
            List<SECURITYPARAM> securityparamList = new List<SECURITYPARAM>();
            if (key != "" && key != null)
                securityparamList = this.da.Search<SECURITYPARAM>((b => b.PARAMNAME.Trim().ToUpper().Contains(key.Trim().ToUpper())));
            else if (value != "" && value != null)
                securityparamList = this.da.Search<SECURITYPARAM>((b => b.PARAMVALUE.Trim().ToUpper().Contains(value.Trim().ToUpper())));
            return securityparamList;
        }

        public SYSCONGFIG getConfig(string key)
        {
            return this.da.Single<SYSCONGFIG>((b => b.SYSCONFIGNAME == key));
        }

        public SECURITYPARAM getSetting(string key)
        {
            return this.da.Single<SECURITYPARAM>((b => b.PARAMNAME == key));
        }

        public List<SYSCONGFIG> getConfigs()
        {
            return this.da.Fetch<SYSCONGFIG>();
        }

        public SYSCONGFIG getConfigId(int id)
        {
            return this.da.Single<SYSCONGFIG>((b => b.SYSCONGFIGID == id));
        }

        public SYSCONGFIG getConfigKey(string key)
        {
            return this.da.Single<SYSCONGFIG>((b => b.SYSCONFIGNAME == key));
        }

        public void deleteConfig(SYSCONGFIG entity)
        {
            this.da.Delete<SYSCONGFIG>(new SYSCONGFIG[1]
            {
        entity
            });
        }

        public void addConfig(SYSCONGFIG entity)
        {
            this.da.Insert<SYSCONGFIG>(new SYSCONGFIG[1]
            {
        entity
            });
        }

        public void updateConfig(SYSCONGFIG entity)
        {
            this.da.Update<SYSCONGFIG>(new SYSCONGFIG[1]
            {
        entity
            });
        }

        public List<SYSCONGFIG> getConfigSearch(string key = "")
        {
            return this.da.Search<SYSCONGFIG>((b => b.SYSCONFIGNAME.Trim().ToUpper().Contains(key.Trim().ToUpper()) || b.SYSCONFIGVALUE.Trim().ToUpper().Contains(key.Trim().ToUpper())));
        }

        public bool HasAccess(int profileId, string page)
        {
            return this.da.First<ACCESSRIGHT>((x => x.PROFILEID == profileId & x.ACTIVE == true & x.MENU.MENUURL.Contains(page)),   (m => m.MENU) ) != null;
        }

        public List<ACCESSRIGHT> getAccessRightsActive(int profileid)
        {
            return this.da.Search<ACCESSRIGHT>( (p => p.PROFILEID == profileid && p.ACTIVE == true), (m => m.MENU), (o => o.MENU.MENUCATEGORY)
            );
        }

        public List<ACCESSRIGHT> getAccessRightProfile(int profileid)
        {
            return this.da.Search<ACCESSRIGHT>( (p => p.PROFILEID == profileid),  (o => o.MENU.MENUCATEGORY),  (m => m.MENU), (o => o.MENU.MENUCATEGORY) );
        }

        public void deleteAccessRights(ACCESSRIGHT AccessRight)
        {
            this.da.Delete<ACCESSRIGHT>(new ACCESSRIGHT[1]
            {
        AccessRight
            });
        }

        public void addAccessRights(ACCESSRIGHT AccessRight)
        {
            this.da.Insert<ACCESSRIGHT>(new ACCESSRIGHT[1]
            {
        AccessRight
            });
        }

        public void updateAccessRights(ACCESSRIGHT AccessRight)
        {
            this.da.Update<ACCESSRIGHT>(new ACCESSRIGHT[1]
            {
        AccessRight
            });
        }

        public void AccessRights(int profile, int user)
        {
            this.da.AccessRights(profile, user);
        }

        public List<ACCESSRIGHT> ProfileMenus(int profileId)
        {
            return this.da.Search<ACCESSRIGHT>((p => p.PROFILEID == profileId & p.ACTIVE == true), (x => x.MENU), (y => y.MENU.MENUCATEGORY)).ToList<ACCESSRIGHT>();
        }

        public List<ACCESSRIGHT> ProfileMenus(int profileId, int catId)
        {
            return this.da.Search<ACCESSRIGHT>((p => p.PROFILEID == profileId & p.MENU.MENUCATEGORYID == catId & !p.MENU.MAINMENU & p.MENU.FUNCTIONAL), (x => x.MENU), (y => y.MENU.MENUCATEGORY)).ToList<ACCESSRIGHT>();
        }

        public List<MENU> getMenus()
        {
            return this.da.Fetch<MENU>();
        }

        public List<MENU> getMenusCategory(int id)
        {
            return this.da.Search<MENU>((c => c.MENUID == id));
        }

        public List<MENU> getMenuCats()
        {
            return this.da.Fetch<MENU>();
        }

        public List<PROFILE> getProfiles()
        {
            return this.da.Fetch<PROFILE>();
        }

        public List<PROFILE> getProfilesX()
        {
            return this.da.Search<PROFILE>( x=> x.STATUSID != 5);
        }

        public PROFILE getProfileId(int id)
        {
            return this.da.First<PROFILE>((p => p.PROFILEID == id));
        }

        public bool checkProfileCode(string code)
        {
            return this.da.Exists<PROFILE>((p => p.PROFILECODE == code.Trim()));
        }

        public PROFILE getProfileCode(string code)
        {
            return this.da.First<PROFILE>((p => p.PROFILECODE == code.Trim()));
        }

        public void deleteProfile(PROFILE Profile)
        {
            this.da.Delete<PROFILE>(new PROFILE[1]
            {
        Profile
            });
        }

        public void addProfile(PROFILE Profile)
        {
            this.da.Insert<PROFILE>(new PROFILE[1]
            {
        Profile
            });
        }

        public void updateProfile(PROFILE Profile)
        {
            this.da.Update<PROFILE>(new PROFILE[1]
            {
        Profile
            });
        }

        public List<GENERALPARAM> getSysParam()
        {
            return this.da.Fetch<GENERALPARAM>();
        }

        public List<GENERALPARAM> SysParamSearch(List<SearchParam> l)
        {
            return this.da.Search<GENERALPARAM>(PredicateBuilder.BuildPredicate<GENERALPARAM>(l)).ToList<GENERALPARAM>();
        }

        public GENERALPARAM GetSysParamByName(string key)
        {
            return this.da.Single<GENERALPARAM>((b => b.ITEMKEY == key));
        }

        public GENERALPARAM getSysparamId(int entityid)
        {
            return this.da.Single<GENERALPARAM>((b => b.ID == entityid));
        }

        public SYSCONGFIG GetSysConfigByName(string key)
        {
            return this.da.Single<SYSCONGFIG>((b => b.SYSCONFIGNAME == key));
        }

        public void add(GENERALPARAM entity)
        {
            this.da.Insert<GENERALPARAM>(new GENERALPARAM[1] { entity });
        }

        public void update(GENERALPARAM entity)
        {
            this.da.Update<GENERALPARAM>(new GENERALPARAM[1]
            {
        entity
            });
        }

        public REPORT getReportId(int id)
        {
            return this.da.Single<REPORT>((b => b.REPORTID == id));
        }

        public List<REPORT> getReport(int type)
        {
            return this.da.Search<REPORT>((b => b.REPORTTYPE == type));
        }

        public List<IMPORTED_FILE> getImportedFiles()
        {
            return this.da.Fetch<IMPORTED_FILE>();
        }

        public IMPORTED_FILE getImportedFileName(string filename)
        {
            return this.da.First<IMPORTED_FILE>((b => b.IMPORTED_FILENAME == filename));
        }

        public IMPORTED_FILE getImportedFileId(int fileid)
        {
            return this.da.First<IMPORTED_FILE>((b => b.IMPORTED_FILEID == (Decimal)fileid));
        }

        public void DeleteImportedFile(IMPORTED_FILE ImportedFile)
        {
            this.da.Delete<IMPORTED_FILE>(new IMPORTED_FILE[1]
            {
        ImportedFile
            });
        }

        public void SaveImportedFile(IMPORTED_FILE file, int userid)
        {
            this.da.Insert<IMPORTED_FILE>(new IMPORTED_FILE[1]
            {
        file
            });
        }

        public void UpdateImportedFile(IMPORTED_FILE file)
        {
            this.da.Update<IMPORTED_FILE>(new IMPORTED_FILE[1]
            {
        file
            });
        }

        public DataTable Reciepts(string REFERENCE, string PRN, Decimal? TYPE)
        {
            return this.da.ExecuteStoredProcedure("URA_RECEIPTS", new List<SqlParameter>()
              {
                new SqlParameter("@REFERENCE", (object) REFERENCE),
                new SqlParameter("@PRN", (object) PRN),
                TYPE.HasValue ? new SqlParameter("@TYPE", (object) TYPE) : new SqlParameter("@TYPE", (object) typeof (Decimal))
              });
        }

        public DataTable StudentsubjectList(
          Decimal? sTUDENTID,
          Decimal? cLASS,
          Decimal? cOMBINATION)
        {
            return this.da.ExecuteStoredProcedure("SP_GETSTUDENT_SUBJECTS", new List<SqlParameter>()
      {
        sTUDENTID.HasValue ? new SqlParameter("STUDENTID", (object) sTUDENTID) : new SqlParameter("STUDENTID", (object) typeof (Decimal)),
        cLASS.HasValue ? new SqlParameter("CLASS", (object) cLASS) : new SqlParameter("CLASS", (object) typeof (Decimal)),
        cOMBINATION.HasValue ? new SqlParameter("COMBINATION", (object) cOMBINATION) : new SqlParameter("COMBINATION", (object) typeof (Decimal))
      });
        }

        public string ChangePassword(int userid, string encPassword, string decPassword)
        {
            return this.da.ChangePassword(userid, encPassword, decPassword);
        }

        public DateTime getValueDate(int tranType)
        {
            return this.da.getValueDate(tranType);
        }

        public string getReference(int tranType)
        {
            return this.da.getReference(tranType);
        }

        public string checkTellerLimit(int userid, Decimal amount, string currencyid)
        {
            return this.da.checkTellerLimit(userid, amount, currencyid);
        }

        public string validatePRN(Decimal amount, string prn)
        {
            return this.da.validatePRN(amount, prn);
        }

        public List<UPLOADDATA> postTransaction(
          string reference,
          string prn,
          int userid,
          int Type)
        {
            return this.da.postTransaction(reference, prn, userid, Type);
        }

        public List<UPLOADDATA> postClearingTransaction(
          string reference,
          string prn,
          int userid,
          int Type)
        {
            return this.da.postClearingTransaction(reference, prn, userid, Type);
        }

        public List<UPLOADSUMMARY> postTransactions(Decimal TransactionId, int userId)
        {
            return this.da.PostTransactions(TransactionId, userId);
        }

        public List<EODSUMMARY> RunEOD()
        {
            return this.da.RunEOD();
        }

        public void addAudit(AUDITTRAIL Audit)
        {
            this.da.Insert<AUDITTRAIL>(new AUDITTRAIL[1]
            {
        Audit
            });
        }

        public List<USER> getTellers(List<SearchParam> parameters)
        {
            return this.da.Search<USER>(PredicateBuilder.BuildPredicate<USER>(parameters), (x => x.BRANCH) );
        }

        public List<USER> getUsers()
        {
            return this.da.Fetch<USER>( (b => b.BRANCH), (x => x.PROFILE) );
        }

        public List<USER> GetUsersByBranch(int branchid)
        {
            return this.da.Search<USER>( (x => x.BRANCHID == branchid));
        }

        public USER getUserId(int id)
        {
            return this.da.Single<USER>((b => b.USERID == id));
        }

        public List<USER> getUserName(string Name)
        {
            return this.da.Search<USER>((b => b.USERNAME.Trim().ToUpper().Contains(Name.Trim().ToUpper()) || b.SURNAME.Trim().ToUpper().Contains(Name.Trim().ToUpper()) || b.OTHERNAMES.Trim().ToUpper().Contains(Name.Trim().ToUpper())));
        }

        public USER getUserByName(string Name)
        {
            return this.da.First<USER>((b => b.USERNAME.Trim().ToUpper() == Name.Trim().ToUpper()),  (x => x.PROFILE), (y => y.BRANCH) );
        }

        public List<USER> getUserBranch(int Number)
        {
            return this.da.Search<USER>((b => b.BRANCHID == Number));
        }

        public List<USER> getUserSearch(List<SearchParam> parameters)
        {
            return this.da.Search<USER>(PredicateBuilder.BuildPredicate<USER>(parameters),  (x => x.PROFILE), (y => y.BRANCH), (z => z.STATUS) );
        }

        public void deleteUser(USER User)
        {
            this.da.Delete<USER>(new USER[1] { User });
        }

        public void addUser(USER User)
        {
            User.LASTPASSCHANGE = DateTime.Now;
            User.LASTLOGIN = DateTime.Now;
            this.da.Insert<USER>(new USER[1] { User });
        }

        public void updateUser(USER User)
        {
            this.da.Update<USER>(new USER[1] { User });
        }

        public string ChangeUserPassword(int userId, string ePwd, string rPwd)
        {
            return this.da.ChangePassword(userId, ePwd, rPwd);
        }

        public bool LogIn(string sUsername, string sPassword, out string sSummary, out bool isActive)
        {
            isActive = false;
            sSummary = "Invalid Login. Try Again";
            try
            {
                USER userByName = this.getUserByName(sUsername);
                if (userByName != null)
                {
                    if (userByName.PASSWORD == U_Collection.BusinessLogicLayer.Security.DataLogic.Encrypt(sPassword) & (userByName.STATUSID == 1 | userByName.STATUSID == 3))
                        return true;
                    if (userByName.PASSWORD != U_Collection.BusinessLogicLayer.Security.DataLogic.Encrypt(sPassword))
                    {
                        //sSummary = "Wrong user password!";
                        ++userByName.FAILEDATTEMPTS;
                        if (userByName.FAILEDATTEMPTS > 3) userByName.STATUSID = 5;
                    }
                    if (userByName.STATUSID == 5)
                        sSummary = "Contact Security Administrator";
                    else if (userByName.STATUSID == 6)
                        sSummary = "Contact Security Administrator";
                    else if (userByName.PASSWORD == U_Collection.BusinessLogicLayer.Security.DataLogic.Encrypt(sPassword) & userByName.STATUSID == 8)
                    {
                        sSummary = "Provide Credentials Self-Clear";
                        isActive = true;
                    }
                    this.da.Update<USER>(new USER[1] { userByName });
                }
            }
            catch (Exception ex)
            {
                sSummary = "Error validating user!";
            }
            return false;
        }

        public bool SelfClear(string sUsername, string sPassword)
        {
            USER userByName = this.getUserByName(sUsername);
            if (userByName == null || !(userByName.PASSWORD == U_Collection.BusinessLogicLayer.Security.DataLogic.Encrypt(sPassword) & userByName.STATUSID == 8))
                return false;
            userByName.STATUSID = 3;
            this.da.Update<USER>(new USER[1] { userByName });
            return true;
        }

        public void ExecuteQuery(string query)
        {
            this.da.Exec(query);
        }

        public DataTable DTLoader(string query)
        {
            return this.da.ExecuteQuery(query);
        }

        public List<MAKERCHECKER> MakerCheckerList(int userId)
        {
            return this.da.Search<MAKERCHECKER>((x => x.MAKERID != userId && x.STATUSID != 4 && x.STATUSID != 3), (x => x.USER1));
        }

        public List<MAKERCHECKER> MekerCheckerSearch(List<SearchParam> l)
        {
            return this.da.Search<MAKERCHECKER>(PredicateBuilder.BuildPredicate<MAKERCHECKER>(l), (x => x.USER1)).ToList();
        }

        public MAKERCHECKER getMekerCheckerId(Decimal entityid)
        {
            return this.da.Single<MAKERCHECKER>((b => b.MAKERCHECKERID == entityid));
        }

        public void delete(MAKERCHECKER entity)
        {
            this.da.Delete<MAKERCHECKER>(new MAKERCHECKER[1]
            {
        entity
            });
        }

        public void add(MAKERCHECKER entity)
        {
            entity.CHECKERDATE = new DateTime?(DateTime.Now);
            this.da.Insert<MAKERCHECKER>(new MAKERCHECKER[1]
            {
        entity
            });
        }

        public void update(MAKERCHECKER entity)
        {
            this.da.Update<MAKERCHECKER>(new MAKERCHECKER[1]
            {
        entity
            });
        }
    }
}