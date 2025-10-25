using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Security;
using U_Collection.BusinessLogicLayer.Util;
using U_Collection.DataAccessLayer.Models;

namespace Web
{
    public partial class user : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.IsPostBack)
                return;
            mBase.LogAudit(this.Page, "Accessed Page: " + this.Request.RawUrl, mSession.UserId, eStatus.CREATED);
            List<ItemList> list1 = this.dm.getProfilesX().Select<PROFILE, ItemList>((Func<PROFILE, ItemList>)(p => new ItemList()
            {
                Text = p.PROFILENAME,
                Value = p.PROFILEID.ToString()
            })).ToList<ItemList>();
            this.dm.LoadLisItems(this.ddlProfile, list1, true);
            this.dm.LoadLisItems(this.ddlProfilesearch, list1, false);
            List<ItemList> list2 = this.dm.getBranchsBank().Select<BRANCH, ItemList>((Func<BRANCH, ItemList>)(p => new ItemList()
            {
                Text = p.BRANCHNAME,
                Value = p.BRANCHID.ToString()
            })).ToList<ItemList>();
            this.dm.LoadLisItems(this.ddlBranchsearch, list2, true);
            this.dm.LoadLisItems(this.ddlBranch, list2, false);
            this.dm.LoadLisItems(this.ddlStatus, this.dm.getStatus().Select<STATUS, ItemList>((Func<STATUS, ItemList>)(p => new ItemList()
            {
                Text = p.STATUSDESC,
                Value = p.STATUSID.ToString()
            })).ToList<ItemList>(), true);
            this.loadUsers(true);
            this.resetControls();
        }

        protected void gvUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int int32 = Convert.ToInt32(this.gvUser.DataKeys[Convert.ToInt32(e.CommandArgument)].Values[0]);
                if (!(e.CommandName == "Select"))
                    return;
                this.Session["Selected"] = (object)this.dm.getUserId(int32);
                USER user = this.Session["Selected"] as USER;
                this.tbEmail.Text = user.EMAIL.Trim();
                this.tbOthernames.Text = user.OTHERNAMES;
                this.tbPhone.Text = user.PHONENO.Trim();
                this.tbSurname.Text = user.SURNAME.Trim();
                this.tbUsername.Text = user.USERNAME.Trim();
                this.ddlStatus.SelectedValue = user.STATUSID.ToString();
                this.ddlBranch.SelectedValue = user.BRANCHID.ToString();
                try
                {
                    this.ddlProfile.SelectedValue = user.PROFILEID.ToString();
                }
                catch (Exception ex) {
                    this.ddlProfile.SelectedIndex = 0;
                }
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

        protected void gvUser_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                this.gvUser.PageIndex = e.NewPageIndex;
                this.loadUsers(false);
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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                this.loadUsers(true);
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
                string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("DELETE FROM [dbo].[USER] WHERE  [USERID] = {0}", (object)this.getUser().USERID));
                string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                this.dm.add(new MAKERCHECKER()
                {
                    OBJECTCATEGORY = 2,
                    OBJECTNAME = "USER",
                    HASHCODE = str,
                    MAKERID = mSession.UserId,
                    ACTIONDESCRIPTION = "DELETED USER: " + this.tbUsername.Text.ToUpper().Trim(),
                    QUERYSTRING = Message,
                    STATUSID = 5
                });
                mBase.LogAudit(this.Page, "deleted user: " + this.tbUsername.Text.ToUpper().Trim(), mSession.UserId, eStatus.DELETED);
                this.loadUsers(true);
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
                    this.tbEmail.Text = "";
                    this.tbOthernames.Text = "";
                    this.tbPhone.Text = "";
                    this.tbSurname.Text = "";
                    this.tbUsername.Text = "";
                    this.ddlBranch.SelectedIndex = 0;
                    this.ddlProfile.SelectedIndex = 0;
                    this.Session["Selected"] = (object)null;
                    this.ddlStatus.SelectedValue = 1.ToString();
                    this.btnAdd.Text = "Save";
                }
                else
                {
                    if (this.tbEmail.Text.Trim() == null || !(this.tbEmail.Text.Trim() != "") || (this.tbOthernames.Text.Trim() == null || !(this.tbOthernames.Text.Trim() != "")) || (this.tbPhone.Text.Trim() == null || !(this.tbPhone.Text.Trim() != "") || (this.tbSurname.Text.Trim() == null || !(this.tbSurname.Text.Trim() != ""))) || (this.tbUsername.Text.Trim() == null || !(this.tbUsername.Text.Trim() != "") || (this.ddlBranch.SelectedIndex <= 0 || this.ddlProfile.SelectedIndex <= 0)))
                        return;
                    if (this.btnAdd.Text == "Save")
                    {
                        
                        string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(
                            string.Format("INSERT INTO [dbo].[USER]([USERNAME],[SURNAME],[OTHERNAMES],[PASSWORD],[LOGGEDINSESSION],[EMAIL],[PHONENO],[BRANCHID],[STATUSID],[PROFILEID],[LASTPASSCHANGE],[ACTIVESESSION],[CHANGEPASS],[LASTLOGIN],[FAILEDATTEMPTS])VALUES('{0}', '{1}', '{2}', '{3}', '', '{4}', '{5}',{6},3,{7},GETDATE(),0,1,GETDATE(),0)",
                            this.tbUsername.Text.ToUpper().Trim(), this.tbSurname.Text.ToUpper().Trim(),
                            this.tbOthernames.Text.ToUpper().Trim(), U_Collection.BusinessLogicLayer.Security.DataLogic.Encrypt("pass"),
                            this.tbEmail.Text.Trim(),this.tbPhone.Text.Trim(), Convert.ToInt32(ddlBranch.SelectedValue),
                            Convert.ToInt32(ddlProfile.SelectedValue)));
                        string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                        this.dm.add(new MAKERCHECKER()
                        {
                            OBJECTCATEGORY = 2,
                            OBJECTNAME = "USER",
                            HASHCODE = str,
                            MAKERID = mSession.UserId,
                            ACTIONDESCRIPTION = "ADDED USER: " + this.tbUsername.Text.ToUpper().Trim(),
                            QUERYSTRING = Message,
                            STATUSID = 1
                        });
                        mBase.LogAudit(this.Page, "added user: " + this.tbUsername.Text.ToUpper().Trim(), mSession.UserId, eStatus.CREATED);
                        mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
                    }
                    else if (this.btnAdd.Text == "Update")
                    {
                        USER user = this.getUser();
                        if (user != null)
                        {
                            string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("UPDATE [dbo].[USER] SET [USERNAME] = '{0}',[SURNAME] = '{1}',[OTHERNAMES] = '{2}',[EMAIL] = '{3}',[PHONENO] = '{4}',[BRANCHID] = {5} ,[STATUSID] = {6} ,[PROFILEID] = {7}  WHERE [USERID] = {8}", tbUsername.Text.ToUpper().Trim(), tbSurname.Text.ToUpper().Trim(),  tbOthernames.Text.ToUpper().Trim(),  tbEmail.Text.Trim(),  tbPhone.Text.Trim(), Convert.ToInt32(ddlBranch.SelectedValue), Convert.ToInt32(ddlStatus.SelectedValue), Convert.ToInt32(ddlProfile.SelectedValue),user.USERID));
                            string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                            this.dm.add(new MAKERCHECKER()
                            {
                                OBJECTCATEGORY = 2,
                                OBJECTNAME = "USER",
                                HASHCODE = str,
                                MAKERID = mSession.UserId,
                                ACTIONDESCRIPTION = "UPDATED USER: " + user.USERNAME,
                                QUERYSTRING = Message,
                                STATUSID = 2
                            });
                            mBase.LogAudit(this.Page, "updated user: " + user.USERNAME, mSession.UserId, eStatus.EDITED);
                            mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
                        }
                    }
                    this.loadUsers(true);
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

        private void resetControls()
        {
            this.tbEmail.Text = "";
            this.tbOthernames.Text = "";
            this.tbPhone.Text = "";
            this.tbSurname.Text = "";
            this.tbUsername.Text = "";
            this.ddlBranch.SelectedIndex = 0;
            this.ddlProfile.SelectedIndex = 0;
            this.Session["Selected"] = (object)null;
            this.ddlStatus.SelectedValue = 1.ToString();
            this.btnAdd.Text = "Add";
        }

        private USER getUser()
        {
            return this.Session["Selected"] as USER;
        }

        private List<SearchParam> Criteria()
        {
            List<SearchParam> searchParamList = new List<SearchParam>();
            if (this.chkProfile.Checked && this.ddlProfilesearch.SelectedIndex > 0)
                searchParamList.Add(new SearchParam()
                {
                    Column = "PROFILEID",
                    Operand = "=",
                    Value = (object)Convert.ToInt32(this.ddlProfilesearch.SelectedValue)
                });
            if (this.chkBranch.Checked && this.ddlBranchsearch.SelectedIndex > 0)
                searchParamList.Add(new SearchParam()
                {
                    Column = "BRANCHID",
                    Operand = "=",
                    Value = (object)Convert.ToInt32(this.ddlBranchsearch.SelectedValue)
                });
            if (this.chkName.Checked && !string.IsNullOrEmpty(this.tbsearchName.Text.Trim()))
                searchParamList.Add(new SearchParam()
                {
                    Column = "USERNAME",
                    Operand = "in",
                    Value = (object)this.tbsearchName.Text.Trim()
                });
            return searchParamList;
        }

        private void loadUsers(bool fromDB = false)
        {
            if (fromDB || this.Session["Users"] == null)
                this.Session["Users"] = (object)this.dm.getUserSearch(this.Criteria());
            this.gvUser.DataSource = this.Session["Users"];
            this.gvUser.DataBind();
        }

        protected void btnsSearch_Click(object sender, EventArgs e)
        {
            this.loadUsers(true);
        }

        protected void btnResetPassword_Click(object sender, EventArgs e)
        {
            try
            {
                USER user = this.getUser();
                if (user == null)
                    return;
                user.FAILEDATTEMPTS = 0;
                user.STATUSID = 1;
                user.LOGGEDINSESSION = "";
                user.ACTIVESESSION = false;
                this.dm.updateUser(user);
                string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format(" UPDATE [dbo].[USER] SET [LOGGEDINSESSION] = '' ,[STATUSID] =  3 ,[ACTIVESESSION] =  0  ,[FAILEDATTEMPTS] = 0 WHERE [USERID] = {0}", (object)user.USERID));
                string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                this.dm.add(new MAKERCHECKER()
                {
                    OBJECTCATEGORY = 2,
                    OBJECTNAME = "USER",
                    HASHCODE = str,
                    MAKERID = mSession.UserId,
                    ACTIONDESCRIPTION = "CLEARED LOGIN ATTEMPTS FOR USER: " + user.USERNAME,
                    QUERYSTRING = Message,
                    STATUSID = 2
                });
                mBase.LogAudit(this.Page, "cleared login attempts for user: " + user.USERNAME, mSession.UserId, eStatus.EDITED);
                mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
                this.loadUsers(true);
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

        protected void btnClearLogins_Click(object sender, EventArgs e)
        {
            try
            {
                USER user = this.getUser();
                if (user == null)
                    return;
                string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format(" UPDATE [dbo].[USER] SET [LOGGEDINSESSION] = ''  ,[STATUSID] =  3 ,[PASSWORD] = '{0}' ,[ACTIVESESSION] =  0  ,[FAILEDATTEMPTS] = 0 WHERE [USERID] = {1}", (object)U_Collection.BusinessLogicLayer.Security.DataLogic.Encrypt("pass"), (object)user.USERID));
                string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                this.dm.add(new MAKERCHECKER()
                {
                    OBJECTCATEGORY = 2,
                    OBJECTNAME = "USER",
                    HASHCODE = str,
                    MAKERID = mSession.UserId,
                    ACTIONDESCRIPTION = "RESET PASSWORD FOR USER: " + user.USERNAME,
                    QUERYSTRING = Message,
                    STATUSID = 2
                });
                mBase.LogAudit(this.Page, "reset password for user: " + user.USERNAME, mSession.UserId, eStatus.EDITED);
                mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
                this.loadUsers(true);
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
    }
}