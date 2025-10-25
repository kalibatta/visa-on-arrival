using System;
using System.Diagnostics;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Util;
using U_Collection.DataAccessLayer.Models;

namespace U_Collection
{
    public partial class login : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();
        private SessionDetail sd;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.IsPostBack || !this.Request.QueryString.HasKeys())
                    return;
                if (this.Request.QueryString[0] == "end")
                    mBase.ShowMsgBox(this.Page, "Your session has been terminated because you logged on to another workstation", MsgBoxType.Error);
                else if (this.Request.QueryString[0] == "eod")
                    mBase.ShowMsgBox(this.Page, "Your session has been terminated because System Date has changed!", MsgBoxType.Error);
                else
                    mBase.ShowMsgBox(this.Page, "You are not logged into the system. Either Your session has expired or you have not supplied your login credentials", MsgBoxType.Alert);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.btnLogin.Text == "Login")
                {
                    string sSummary;
                    bool isActive;
                    if (this.dm.LogIn(this.txtUsername.Text.Trim().ToUpper(), this.txtPassword.Text.Trim(), out sSummary, out isActive))
                    {
                        USER userByName = this.dm.getUserByName(this.txtUsername.Text.Trim().ToUpper());
                        this.sd = this.Session["usersession"] as SessionDetail;
                        if (this.sd == null)
                        {
                            BRANCH branchId = this.dm.getBranchId(userByName.BRANCH.BRANCHID);
                            this.sd = new SessionDetail();
                            this.Response.Cookies["UserId"].Value = userByName.USERID.ToString();
                            this.sd.ProfileId = userByName.PROFILE.PROFILEID;
                            this.sd.ProfileName = userByName.PROFILE.PROFILENAME;
                            this.sd.UserId = userByName.USERID;
                            this.sd.SOLID = branchId.SOLID;
                            this.sd.Username = userByName.USERNAME;
                            this.sd.UserBranch = branchId.BRANCHNAME;
                            this.sd.UserBranchId = branchId.BRANCHID;
                            this.sd.UserBranchCode = branchId.BRANCHCODE;
                            this.sd.ClearingCode = branchId.BOUCODE;
                            this.sd.FullNames = string.Format("{0} {1}", (object)userByName.SURNAME, (object)userByName.OTHERNAMES);
                            this.sd.UserBank = branchId.BANK.BANKNAME;
                            this.sd.UserBankId = branchId.BANKID;
                            this.sd.UserBankCode = branchId.BANK.BANKCODE;
                            this.sd.LcyDate = this.dm.getValueDate(0);
                            this.Session["usersession"] = (object)this.sd;
                        }
                        string Remarks = "";
                        if (this.CheckPasswordExpired(userByName.LASTPASSCHANGE, out Remarks))
                            userByName.CHANGEPASS = true;
                        this.Session["usermessage"] = (object)Remarks;
                        userByName.LOGGEDINSESSION = this.Session.SessionID;
                        userByName.FAILEDATTEMPTS = 0;
                        userByName.STATUSID = 8;
                        userByName.LASTLOGIN = DateTime.Now;
                        mBase.LogAudit(this.Page, "Logged In", mSession.UserId, eStatus.CREATED);
                        this.dm.updateUser(userByName);
                        this.Response.Redirect("~/", false);
                    }
                    else
                    {
                        if (isActive)
                            this.btnLogin.Text = "Self-Clear";
                        this.lblError.Text = sSummary;
                        this.txtPassword.Focus();
                    }
                }
                else if (this.dm.SelfClear(this.txtUsername.Text.Trim().ToUpper(), this.txtPassword.Text.Trim()))
                {
                    this.btnLogin.Text = "Login";
                    if (mSession.UserId == 0)
                    {
                        USER userByName = this.dm.getUserByName(this.txtUsername.Text.Trim().ToUpper());
                        this.sd = this.Session["usersession"] as SessionDetail ?? new SessionDetail();
                        this.sd.UserId = userByName.USERID;
                    }
                    this.btnLogin_Click((object)this.btnLogin, e);
                }
                else
                    this.lblError.Text = "Provide Correct Credentials To Clear";
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                this.lblError.Text = ex.Message;
            }
        }

        private bool CheckPasswordExpired(DateTime LastPasswordChange, out string Remarks)
        {
            int num = int.Parse(this.dm.getSetting("PASS_EXPIRY_DAYS").PARAMVALUE ?? "30");
            Remarks = string.Empty;
            long totalDays = (long)(LastPasswordChange.AddDays((double)num) - DateTime.Now).TotalDays;
            if (totalDays < 5L)
            {
                if (totalDays > 0L && totalDays < 5L)
                {
                    Remarks = string.Format("Your password will expire in {0} Day(s)", (object)totalDays);
                }
                else
                {
                    Remarks = "Password Expired!";
                    return true;
                }
            }
            return false;
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
        }
    }
}
