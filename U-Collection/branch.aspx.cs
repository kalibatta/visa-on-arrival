using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web.UI.WebControls;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Util;
using U_Collection.DataAccessLayer.Models;

namespace Web
{
    public partial class branch : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.IsPostBack)
                return;
            mBase.LogAudit(this.Page, "Accessed Page: " + this.Request.RawUrl, mSession.UserId, eStatus.CREATED);
            this.loadBranchs(true);
            this.loadBanks(true);
            this.dm.LoadLisItems(this.ddlStatus, this.dm.getStatus().Select<STATUS, ItemList>((Func<STATUS, ItemList>)(p => new ItemList()
            {
                Text = p.STATUSDESC,
                Value = p.STATUSID.ToString()
            })).ToList<ItemList>(), true);
            List<ItemList> list = this.dm.getBanks().Select<BANK, ItemList>((Func<BANK, ItemList>)(p => new ItemList()
            {
                Text = p.BANKNAME,
                Value = p.BANKID.ToString()
            })).ToList<ItemList>();
            this.dm.LoadLisItems(this.ddlBank, list, true);
            this.dm.LoadLisItems(this.ddlSearchBank, list, false);
        }

        protected void gvBranchs_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                this.gvBranchs.PageIndex = e.NewPageIndex;
                this.loadBranchs(false);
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

        protected void gvBranchs_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int int32 = Convert.ToInt32(this.gvBranchs.DataKeys[Convert.ToInt32(e.CommandArgument)].Values[0]);
                if (!(e.CommandName == "Select"))
                    return;
                this.Session["Branch"] = (object)this.dm.getBranchId(int32);
                BRANCH branch = this.Session["Branch"] as BRANCH;
                this.tbBranchCode.Text = branch.BRANCHCODE;
                this.tbBranchName.Text = branch.BRANCHNAME;
                this.tbBOUCode.Text = branch.BOUCODE;
                this.tbBranchSOL.Text = branch.SOLID;
                DropDownList ddlBank = this.ddlBank;
                int num = branch.BANKID;
                string str1 = num.ToString();
                ddlBank.SelectedValue = str1;
                DropDownList ddlStatus = this.ddlStatus;
                num = branch.STATUSID;
                string str2 = num.ToString();
                ddlStatus.SelectedValue = str2;
                this.cbHeadOfice.Checked = branch.HEADOFFICE;
                this.btnAdd.Text = "Update";
                mBase.LogAudit(this.Page, "Viewed branch details " + branch.BRANCHNAME, mSession.UserId, eStatus.CREATED);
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
            int.TryParse(this.ddlSearchBank.SelectedValue, out result);
            List<SearchParam> searchParamList = new List<SearchParam>()
      {
        new SearchParam()
        {
          Column = "BANKID",
          Operand = "=",
          Value = (object) result
        }
      };
            if (this.chkBranch.Checked && !string.IsNullOrEmpty(this.tbSearchBranch.Text.Trim()))
                searchParamList.Add(new SearchParam()
                {
                    Column = "BRANCHNAME",
                    Operand = "=",
                    Value = (object)this.tbSearchBranch.Text.Trim()
                });
            return searchParamList;
        }

        private void loadBranchs(bool fromDB = false)
        {
            if (fromDB || this.Session["Branchs"] == null)
                this.Session["Branchs"] = (object)this.dm.getBranchSearch(this.Criteria());
            this.gvBranchs.DataSource = this.Session["Branchs"];
            this.gvBranchs.DataBind();
        }

        private List<BANK> getBanks(bool fromDB = false)
        {
            if (fromDB || this.Session["Banks"] == null)
                this.Session["Banks"] = (object)this.dm.getBanks();
            return this.Session["Banks"] as List<BANK>;
        }

        private void loadBanks(bool fromDB = false)
        {
            this.ddlBank.DataSource = (object)this.getBanks(fromDB);
            this.ddlBank.DataBind();
        }

        private BRANCH getBranch()
        {
            return this.Session["Branch"] as BRANCH;
        }

        private void resetControls()
        {
            this.tbBranchCode.Text = string.Empty;
            this.tbBranchName.Text = string.Empty;
            this.tbBOUCode.Text = string.Empty;
            this.tbBranchSOL.Text = string.Empty;
            this.ddlBank.SelectedIndex = 0;
            this.ddlStatus.SelectedIndex = 0;
            this.cbHeadOfice.Checked = false;
            this.btnAdd.Text = "Add";
            this.btnAdd.Enabled = true;
            this.btnDelete.Enabled = false;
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
                    if (this.tbBranchCode.Text.Trim() == null && !(this.tbBranchCode.Text.Trim() != string.Empty) || this.tbBranchName.Text.Trim() == null && !(this.tbBranchName.Text.Trim() != string.Empty) || this.ddlBank.SelectedIndex <= 0)
                        return;
                    if (this.btnAdd.Text == "Save")
                    {
                        string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("INSERT INTO [dbo].[BRANCH] ([BANKID] ,[BRANCHCODE] ,[SOLID]  ,[BOUCODE] ,[BRANCHNAME] ,[HEADOFFICE] ,[STATUSID])  VALUES ({0} ,'{1}' ,'{2}' ,'{3}','{4}' ,{5} ,{6})", (object)Convert.ToInt32(this.ddlBank.SelectedValue), (object)this.tbBranchCode.Text, (object)this.tbBranchSOL.Text, (object)this.tbBOUCode.Text, (object)this.tbBranchName.Text, (object)(this.cbHeadOfice.Checked ? 1 : 0), (object)Convert.ToInt32(this.ddlStatus.SelectedValue)));
                        string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                        this.dm.add(new MAKERCHECKER()
                        {
                            OBJECTCATEGORY = 2,
                            OBJECTNAME = "BRANCH",
                            HASHCODE = str,
                            MAKERID = mSession.UserId,
                            ACTIONDESCRIPTION = "ADDED BRANCH: " + this.tbBranchName.Text.Trim() + " FOR BANK " + this.ddlBank.SelectedItem.Text,
                            QUERYSTRING = Message,
                            STATUSID = 1
                        });
                        mBase.LogAudit(this.Page, "added Branch: " + this.tbBranchName.Text.Trim() + " for Bank " + this.ddlBank.SelectedItem.Text, mSession.UserId, eStatus.DELETED);
                    }
                    else if (this.btnAdd.Text == "Update")
                    {
                        BRANCH branch = this.getBranch();
                        if (branch != null)
                        {
                            string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("UPDATE [dbo].[BRANCH] SET [BANKID] = {0} ,[BRANCHCODE] = '{1}' ,[SOLID] = '{2}' ,[BOUCODE] = '{3}' ,[BRANCHNAME] = '{4}' ,[HEADOFFICE] = {5} ,[STATUSID] = {6} WHERE [BRANCHID] = {7}", (object)Convert.ToInt32(this.ddlBank.SelectedValue), (object)this.tbBranchCode.Text, (object)this.tbBranchSOL.Text, (object)this.tbBOUCode.Text, (object)this.tbBranchName.Text, (object)(this.cbHeadOfice.Checked ? 1 : 0), (object)Convert.ToInt32(this.ddlStatus.SelectedValue), (object)branch.BRANCHID));
                            string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                            this.dm.add(new MAKERCHECKER()
                            {
                                OBJECTCATEGORY = 2,
                                OBJECTNAME = "BRANCH",
                                HASHCODE = str,
                                MAKERID = mSession.UserId,
                                ACTIONDESCRIPTION = "UPDATE BRANCH: " + this.tbBranchName.Text.Trim() + " FOR BANK " + this.ddlBank.SelectedItem.Text,
                                QUERYSTRING = Message,
                                STATUSID = 2
                            });
                            mBase.LogAudit(this.Page, "updated Branch: " + this.tbBranchName.Text.Trim() + " for Bank " + this.ddlBank.SelectedItem.Text, mSession.UserId, eStatus.DELETED);
                        }
                    }
                    this.loadBranchs(true);
                    this.resetControls();
                    mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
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

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("DELETE FROM [dbo].[BRANCH] WHERE  [BRANCHID] = {0}", (object)this.getBranch().BRANCHID));
                string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                this.dm.add(new MAKERCHECKER()
                {
                    OBJECTCATEGORY = 2,
                    OBJECTNAME = "BRANCH",
                    HASHCODE = str,
                    MAKERID = mSession.UserId,
                    ACTIONDESCRIPTION = "DELETED BRANCH: " + this.tbBranchName.Text.Trim() + " FOR BANK " + this.ddlBank.SelectedItem.Text,
                    QUERYSTRING = Message,
                    STATUSID = 5
                });
                mBase.LogAudit(this.Page, "deleted Branch: " + this.tbBranchName.Text.Trim() + " for Bank " + this.ddlBank.SelectedItem.Text, mSession.UserId, eStatus.DELETED);
                mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
                this.loadBranchs(true);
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

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.resetControls();
        }

        protected void btnsReset_Click(object sender, EventArgs e)
        {
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                this.loadBranchs(true);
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
