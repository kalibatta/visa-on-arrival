using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Util;
using U_Collection.DataAccessLayer.Models;

namespace Web
{
    public partial class contract : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.IsPostBack)
                return;
            mBase.LogAudit(this.Page, "Accessed Page: " + this.Request.RawUrl, mSession.UserId, eStatus.CREATED);
            this.dm.LoadLisItems(this.ddlCurrency, this.dm.getCurrencys().Select<CURRENCY, ItemList>((Func<CURRENCY, ItemList>)(p => new ItemList()
            {
                Text = p.CURRENCYCODE,
                Value = p.CURRENCYID.ToString()
            })).ToList<ItemList>(), true);
            this.dm.LoadLisItems(this.ddlBranch, this.dm.getBranchsBank().Select<BRANCH, ItemList>((Func<BRANCH, ItemList>)(p => new ItemList()
            {
                Text = p.SOLID,
                Value = p.SOLID.ToString()
            })).ToList<ItemList>(), true);
            this.loadUtilities(true);
        }

        private void loadUtilities(bool fromDB = false)
        {
            if (fromDB || this.Session["Utility"] == null)
                this.Session["Utility"] = (object)this.dm.getUtilities();
            this.gvUtlity.DataSource = this.Session["Utility"];
            this.gvUtlity.DataBind();
        }

        protected void gvUtlity_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int int32 = Convert.ToInt32(this.gvUtlity.DataKeys[Convert.ToInt32(e.CommandArgument)].Values[0]);
                if (!(e.CommandName == "Select"))
                    return;
                this.hfUtility.Value = this.dm.getUtilityId(int32).UTILITYID.ToString();
                this.loadUploadParameters(true);
                this.resetControls();
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        protected void gvUtlity_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                this.gvUtlity.PageIndex = e.NewPageIndex;
                this.loadUtilities(false);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        private void loadUploadParameters(bool fromDB = false)
        {
            if (fromDB || this.Session["Contracts"] == null)
                this.Session["Contracts"] = (object)this.dm.getContractsSearch(this.Criteria());
            this.gvUploadParams.DataSource = this.Session["Contracts"];
            this.gvUploadParams.DataBind();
        }

        private void resetControls()
        {
            this.tbchequeAccount.Text = "";
            this.tbCashAcc.Text = "";
            this.tbCommission.Text = "";
            this.tbeftAccount.Text = "";
            this.tbexciseAccount.Text = "";
            this.tbExciseDuty.Text = "";
            this.tbrtgsAccount.Text = "";
            this.tboutchqAccount.Text = "";
            this.ddlBranch.SelectedIndex = 0;
            this.tbinchqAccount.Text = "";
            this.ddlCurrency.SelectedIndex = 0;
            this.btnAdd.Text = "Add";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.btnAdd.Text == "Add")
                {
                    this.resetControls();
                    this.btnAdd.Text = "Save";
                }
                else
                {
                    if (string.IsNullOrEmpty(this.tbCashAcc.Text) || string.IsNullOrEmpty(this.tbchequeAccount.Text) || this.ddlCurrency.SelectedIndex <= 0)
                        return;
                    Decimal result1 = new Decimal();
                    Decimal result2 = new Decimal();
                    Decimal.TryParse(this.tbCommission.Text, out result1);
                    Decimal.TryParse(this.tbExciseDuty.Text, out result2);
                    if (this.btnAdd.Text == "Save")
                    {
                        string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("INSERT INTO [dbo].[CONTRACT]([UTILITYID],[CURRENCYID],[CASH_ACCOUNT],[CHEQUE_ACCOUNT],[CHEQUE_INHOUSE_OFFSET],[CHEQUE_CLEARING_OFFSET],[RTGS_ACCOUNT_OFFSET],[EFT_ACCOUNT_OFFSET],[EXCISE_DUTY_ACCOUNT],[EXCISE_DUTY],[COMMISSION],[SOLID]) VALUES({0},{1},'{2}','{3}','{4}','{5}','{6}','{7}','{8}',{9},{10},'{11}')", (object)Convert.ToInt32(this.hfUtility.Value), (object)Convert.ToInt32(this.ddlCurrency.SelectedValue), (object)this.tbCashAcc.Text, (object)this.tbchequeAccount.Text, (object)this.tbinchqAccount.Text, (object)this.tboutchqAccount.Text, (object)this.tbrtgsAccount.Text, (object)this.tbeftAccount.Text, (object)this.tbexciseAccount.Text, (object)result2, (object)result1, (object)this.ddlBranch.SelectedValue.ToString()));
                        string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                        this.dm.add(new MAKERCHECKER()
                        {
                            OBJECTCATEGORY = 2,
                            OBJECTNAME = "COMPANY CONTRACT",
                            HASHCODE = str,
                            MAKERID = mSession.UserId,
                            ACTIONDESCRIPTION = "ADDED COMPANY CONTRACT: " + this.hfUtility0.Value.Trim(),
                            QUERYSTRING = Message,
                            STATUSID = 1
                        });
                        mBase.LogAudit(this.Page, "added company contract: " + this.hfUtility0.Value.Trim(), mSession.UserId, eStatus.CREATED);
                    }
                    else if (this.btnAdd.Text == "Update")
                    {
                        CONTRACT selected = this.getSelected();
                        if (selected != null)
                        {
                            string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("UPDATE [dbo].[CONTRACT]SET [UTILITYID] = {0} ,[CURRENCYID] = {1},[CASH_ACCOUNT] = '{2}',[CHEQUE_ACCOUNT] = '{3}',[CHEQUE_INHOUSE_OFFSET] = '{4}',[CHEQUE_CLEARING_OFFSET] = '{5}',[RTGS_ACCOUNT_OFFSET] = '{6}',[EFT_ACCOUNT_OFFSET] = '{7}',[EXCISE_DUTY_ACCOUNT] = '{8}',[EXCISE_DUTY] = {9},[COMMISSION] = {10},[SOLID] = '{11}' WHERE [CONTRACTID] = {12}", (object)Convert.ToInt32(this.hfUtility.Value), (object)Convert.ToInt32(this.ddlCurrency.SelectedValue), (object)this.tbCashAcc.Text, (object)this.tbchequeAccount.Text, (object)this.tbinchqAccount.Text, (object)this.tboutchqAccount.Text, (object)this.tbrtgsAccount.Text, (object)this.tbeftAccount.Text, (object)this.tbexciseAccount.Text, (object)result2, (object)result1, (object)this.ddlBranch.SelectedValue.ToString(), (object)selected.CONTRACTID));
                            string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                            this.dm.add(new MAKERCHECKER()
                            {
                                OBJECTCATEGORY = 2,
                                OBJECTNAME = "COMPANY CONTRACT",
                                HASHCODE = str,
                                MAKERID = mSession.UserId,
                                ACTIONDESCRIPTION = "UPDATED COMPANY CONTRACT: " + this.hfUtility0.Value.Trim(),
                                QUERYSTRING = Message,
                                STATUSID = 2
                            });
                            mBase.LogAudit(this.Page, "updated company contract: " + this.hfUtility0.Value.Trim(), mSession.UserId, eStatus.EDITED);
                        }
                        mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
                    }
                    this.loadUploadParameters(true);
                    this.resetControls();
                }
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        private List<SearchParam> Criteria()
        {
            int result = 0;
            int.TryParse(this.hfUtility.Value, out result);
            return new List<SearchParam>()
      {
        new SearchParam()
        {
          Column = "UTILITYID",
          Operand = "=",
          Value = (object) result
        }
      };
        }

        private CONTRACT getSelected()
        {
            return this.Session["Selected"] as CONTRACT;
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.resetControls();
        }

        protected void gvUploadParams_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                this.gvUploadParams.PageIndex = e.NewPageIndex;
                this.loadUploadParameters(false);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        protected void gvUploadParams_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int int32 = Convert.ToInt32(this.gvUploadParams.DataKeys[Convert.ToInt32(e.CommandArgument)].Values[0]);
                if (!(e.CommandName == "Select"))
                    return;
                this.Session["Selected"] = (object)this.dm.getContractId(int32);
                CONTRACT contract = this.Session["Selected"] as CONTRACT;
                this.hfUtility.Value = contract.UTILITYID.ToString();
                this.tbchequeAccount.Text = contract.CHEQUE_ACCOUNT;
                this.tbCashAcc.Text = contract.CASH_ACCOUNT;
                this.tbCommission.Text = contract.COMMISSION.ToString("#,##0.00");
                this.tbeftAccount.Text = contract.EFT_ACCOUNT_OFFSET;
                this.tbexciseAccount.Text = contract.EXCISE_DUTY_ACCOUNT;
                this.tbExciseDuty.Text = contract.EXCISE_DUTY.ToString("#,##0.00");
                this.tbrtgsAccount.Text = contract.RTGS_ACCOUNT_OFFSET;
                this.ddlCurrency.SelectedValue = contract.CURRENCYID.ToString();
                this.tboutchqAccount.Text = contract.CHEQUE_CLEARING_OFFSET;
                this.ddlBranch.SelectedValue = contract.SOLID;
                this.tbinchqAccount.Text = contract.CHEQUE_INHOUSE_OFFSET;
                this.btnAdd.Text = "Update";
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }
    }
}