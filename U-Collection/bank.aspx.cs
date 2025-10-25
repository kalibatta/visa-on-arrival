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
    public partial class bank : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.IsPostBack)
                return;
            mBase.LogAudit(this.Page, "Accessed Page: " + this.Request.RawUrl, mSession.UserId, eStatus.CREATED);
            this.loadCustomerSummary(true);
            this.dm.LoadLisItems(this.ddlStatus, this.dm.getStatus().Select<STATUS, ItemList>((Func<STATUS, ItemList>)(p => new ItemList()
            {
                Text = p.STATUSDESC,
                Value = p.STATUSID.ToString()
            })).ToList<ItemList>(), true);
            this.resetControls();
        }

        protected void gvBanks_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int int32 = Convert.ToInt32(this.gvBanks.DataKeys[Convert.ToInt32(e.CommandArgument)].Values[0]);
                if (!(e.CommandName == "Select"))
                    return;
                this.Session["Selectedbank"] = (object)this.dm.getBankId(int32);
                BANK bank = this.Session["Selectedbank"] as BANK;
                this.tbBankCode.Text = bank.BANKCODE;
                this.tbBankName.Text = bank.BANKNAME;
                this.tbBankAbbrev.Text = bank.BANKABBREV;
                this.ddlStatus.SelectedValue = bank.STATUSID.ToString();
                this.rbnOurBank.Checked = bank.ACTIVE;
                this.btnReset.Enabled = true;
                this.btnDelete.Enabled = true;
                this.btnAdd.Text = "Update";
                mBase.LogAudit(this.Page, "viewed Bank Details " + bank.BANKNAME, mSession.UserId, eStatus.CREATED);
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

        protected void gvBanks_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                this.gvBanks.PageIndex = e.NewPageIndex;
                this.loadCustomerSummary(false);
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

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.resetControls();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.tbBankCode.Text == null && !(this.tbBankCode.Text != ""))
                    return;
                string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("DELETE FROM [dbo].[BRANCH] WHERE [BANKID] = {0}; DELETE FROM[dbo].[BANK] WHERE[BANKID] = {0};", (object)this.getBank(this.tbBankCode.Text).BANKID));
                string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                this.dm.add(new MAKERCHECKER()
                {
                    OBJECTCATEGORY = 2,
                    OBJECTNAME = "BANK",
                    HASHCODE = str,
                    MAKERID = mSession.UserId,
                    ACTIONDESCRIPTION = "DELETED BANK: " + this.tbBankName.Text.Trim(),
                    QUERYSTRING = Message,
                    STATUSID = 1
                });
                mBase.LogAudit(this.Page, "Deleted Bank: " + this.tbBankName.Text.Trim(), mSession.UserId, eStatus.DELETED);
                mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
                this.loadCustomerSummary(true);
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

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.btnAdd.Text == "Add")
                {
                    this.tbBankCode.Text = "";
                    this.tbBankName.Text = "";
                    this.tbBankAbbrev.Text = "";
                    this.ddlStatus.SelectedIndex = 0;
                    this.rbnOurBank.Checked = false;
                    this.Session["Selectedbank"] = (object)null;
                    this.btnAdd.Text = "Save";
                    this.btnDelete.Enabled = false;
                    this.btnReset.Enabled = false;
                }
                else if (this.btnAdd.Text == "Save")
                {
                    if (this.tbBankCode.Text.Trim() == null && !(this.tbBankCode.Text.Trim() != "") || this.tbBankName.Text.Trim() == null && !(this.tbBankName.Text.Trim() != "") || this.tbBankAbbrev.Text.Trim() == null && !(this.tbBankAbbrev.Text.Trim() != ""))
                        return;
                    string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("INSERT INTO [dbo].[BANK]([BANKCODE],[BANKNAME],[BANKABBREV],[ACTIVE],[STATUSID]) VALUES('{0}','{1}','{2}',{3},{4})", (object)this.tbBankCode.Text.Trim(), (object)this.tbBankName.Text.Trim(), (object)this.tbBankAbbrev.Text.Trim(), (object)(this.rbnOurBank.Checked ? 1 : 0), (object)Convert.ToInt16(this.ddlStatus.SelectedValue)));
                    string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                    this.dm.add(new MAKERCHECKER()
                    {
                        OBJECTCATEGORY = 2,
                        OBJECTNAME = "BANK",
                        HASHCODE = str,
                        MAKERID = mSession.UserId,
                        ACTIONDESCRIPTION = "ADDED BANK: " + this.tbBankName.Text.Trim(),
                        QUERYSTRING = Message,
                        STATUSID = 1
                    });
                    mBase.LogAudit(this.Page, "Added Bank: " + this.tbBankName.Text.Trim(), mSession.UserId, eStatus.EDITED);
                    mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
                    this.loadCustomerSummary(true);
                    this.resetControls();
                    this.btnAdd.Text = "Add";
                }
                else
                {
                    if (!(this.btnAdd.Text == "Update") || this.tbBankCode.Text.Trim() == null && !(this.tbBankCode.Text.Trim() != "") || (this.tbBankName.Text.Trim() == null && !(this.tbBankName.Text.Trim() != "") || this.tbBankAbbrev.Text.Trim() == null && !(this.tbBankAbbrev.Text.Trim() != "")))
                        return;
                    BANK bank = this.getBank(this.tbBankCode.Text);
                    if (bank == null)
                        return;
                    string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("UPDATE [dbo].[BANK] SET [BANKCODE] = '{0}',[BANKNAME] = '{1}',[BANKABBREV] = '{2}',[ACTIVE] = {3},[STATUSID] ={4} WHERE [BANKID] = {5}", (object)this.tbBankCode.Text.Trim(), (object)this.tbBankName.Text.Trim(), (object)this.tbBankAbbrev.Text.Trim(), (object)(this.rbnOurBank.Checked ? 1 : 0), (object)Convert.ToInt16(this.ddlStatus.SelectedValue), (object)bank.BANKID));
                    string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                    this.dm.add(new MAKERCHECKER()
                    {
                        OBJECTCATEGORY = 2,
                        OBJECTNAME = "BANK",
                        HASHCODE = str,
                        MAKERID = mSession.UserId,
                        ACTIONDESCRIPTION = "UPDATED BANK: " + this.tbBankName.Text.Trim(),
                        QUERYSTRING = Message,
                        STATUSID = 2
                    });
                    mBase.LogAudit(this.Page, "Updated Bank: " + this.tbBankName.Text.Trim(), mSession.UserId, eStatus.EDITED);
                    mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
                    this.loadCustomerSummary(true);
                    this.resetControls();
                    this.btnAdd.Text = "Add";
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

        private void resetControls()
        {
            this.tbBankCode.Text = "";
            this.tbBankName.Text = "";
            this.tbBankAbbrev.Text = "";
            this.ddlStatus.SelectedIndex = 0;
            this.rbnOurBank.Checked = false;
            this.Session["Selectedbank"] = (object)null;
            this.btnAdd.Enabled = true;
            this.btnReset.Enabled = true;
            this.btnDelete.Enabled = false;
        }

        private BANK getBank(string bankCode)
        {
            if (this.Session["Selectedbank"] == null)
                return this.dm.getBankCode(bankCode);
            return this.Session["Selectedbank"] as BANK;
        }

        private List<SearchParam> Criteria()
        {
            List<SearchParam> searchParamList = new List<SearchParam>();
            if (this.chkBank.Checked && !string.IsNullOrEmpty(this.tbsearchBank.Text.Trim()))
                searchParamList.Add(new SearchParam()
                {
                    Column = "BANKNAME",
                    Operand = "in",
                    Value = (object)this.tbsearchBank.Text.Trim()
                });
            if (this.chkCode.Checked && !string.IsNullOrEmpty(this.tbsearchCode.Text.Trim()))
                searchParamList.Add(new SearchParam()
                {
                    Column = "BANKCODE",
                    Operand = "=",
                    Value = (object)this.tbsearchCode.Text.Trim()
                });
            return searchParamList;
        }

        private void loadCustomerSummary(bool fromDB = false)
        {
            if (fromDB || this.Session["CustomerSummary"] == null)
                this.Session["CustomerSummary"] = (object)this.dm.getBanks(this.Criteria());
            this.gvBanks.DataSource = this.Session["CustomerSummary"];
            this.gvBanks.DataBind();
        }

        protected void btnsSearch_Click(object sender, EventArgs e)
        {
            try
            {
                this.loadCustomerSummary(true);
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