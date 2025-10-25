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
    public partial class companies : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.IsPostBack)
                return;
            mBase.LogAudit(this.Page, "Accessed Page: " + this.Request.RawUrl, mSession.UserId, eStatus.CREATED);
            this.loadUtilities(true);
            this.resetControls();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.resetControls();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("DELETE FROM [dbo].[UTILITY] WHERE UTILITYID = {0}", (object)this.getUtility().UTILITYID));
                string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                this.dm.add(new MAKERCHECKER()
                {
                    OBJECTCATEGORY = 2,
                    OBJECTNAME = "COMPANY",
                    HASHCODE = str,
                    MAKERID = mSession.UserId,
                    ACTIONDESCRIPTION = "DELETED COMPANY: " + this.tbCompanyName.Text.Trim(),
                    QUERYSTRING = Message,
                    STATUSID = 5
                });
                mBase.LogAudit(this.Page, "deleted company: " + this.tbCompanyName.Text.Trim(), mSession.UserId, eStatus.DELETED);
                mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
                this.loadUtilities(true);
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
                    this.tbAddress.Text = "";
                    this.tbBusinessname.Text = "";
                    this.tbEmail.Text = "";
                    this.tbPhone.Text = "";
                    this.tbCompanyName.Text = "";
                    this.btnAdd.Text = "Save";
                }
                else
                {
                    if (this.tbCompanyName.Text.Trim() == null && !(this.tbCompanyName.Text.Trim() != "") || this.tbBusinessname.Text.Trim() == null && !(this.tbBusinessname.Text.Trim() != ""))
                        return;
                    UTILITY utility = this.getUtility() ?? new UTILITY();
                    if (this.logoFileUpload.HasFile)
                    {
                        byte[] byteArray = this.logoFileUpload.PostedFile.ToByteArray(240, 240);
                        utility.LOGO = byteArray;
                    }
                    if (this.btnAdd.Text == "Save")
                    {
                        string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("INSERT INTO [dbo].[UTILITY]([COMPANY],[BUSINESSNAME],[EMAIL],[MOBILE],[ADDRESS])VALUES('{0}','{1}',{2},'{3}','{4}','{5}')", (object)this.tbCompanyName.Text.Trim(), (object)this.tbBusinessname.Text.Trim(), (object)this.tbEmail.Text.Trim(), (object)this.tbPhone.Text.Trim(), (object)this.tbAddress.Text.Trim()));
                        string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                        this.dm.add(new MAKERCHECKER()
                        {
                            OBJECTCATEGORY = 2,
                            OBJECTNAME = "COMPANY",
                            HASHCODE = str,
                            MAKERID = mSession.UserId,
                            ACTIONDESCRIPTION = "ADDED COMPANY: " + this.tbCompanyName.Text.Trim(),
                            QUERYSTRING = Message,
                            STATUSID = 1
                        });
                        mBase.LogAudit(this.Page, "added company: " + this.tbCompanyName.Text.Trim(), mSession.UserId, eStatus.CREATED);
                    }
                    else if (this.btnAdd.Text == "Update")
                    {
                        string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("UPDATE [dbo].[UTILITY] SET [COMPANY] = '{0}' ,[BUSINESSNAME] = '{1}' ,[EMAIL] = '{2}' ,[MOBILE] = '{3}' ,[ADDRESS] = '{4}' WHERE [UTILITYID]= {5}", (object)this.tbCompanyName.Text.Trim(), (object)this.tbBusinessname.Text.Trim(), (object)this.tbEmail.Text.Trim(), (object)this.tbPhone.Text.Trim(), (object)this.tbAddress.Text.Trim(), (object)this.getUtility().UTILITYID));
                        string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                        this.dm.add(new MAKERCHECKER()
                        {
                            OBJECTCATEGORY = 2,
                            OBJECTNAME = "COMPANY",
                            HASHCODE = str,
                            MAKERID = mSession.UserId,
                            ACTIONDESCRIPTION = "UPDATED COMPANY: " + this.tbCompanyName.Text.Trim(),
                            QUERYSTRING = Message,
                            STATUSID = 2
                        });
                        mBase.LogAudit(this.Page, "updated company: " + this.tbCompanyName.Text.Trim(), mSession.UserId, eStatus.EDITED);
                    }
                    this.loadUtilities(true);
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

        private void resetControls()
        {
            this.tbAddress.Text = "";
            this.tbBusinessname.Text = "";
            this.tbEmail.Text = "";
            this.tbPhone.Text = "";
            this.tbCompanyName.Text = "";
            this.Session["Selected"] = (object)null;
            this.btnAdd.Text = "Add";
        }

        private UTILITY getUtility()
        {
            return this.Session["Selected"] as UTILITY;
        }

        protected void gvUtility_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int int32 = Convert.ToInt32(this.gvUtility.DataKeys[Convert.ToInt32(e.CommandArgument)].Values[0]);
                if (!(e.CommandName == "Select"))
                    return;
                this.Session["Selected"] = (object)this.dm.getUtilityId(int32);
                UTILITY utility = this.Session["Selected"] as UTILITY;
                this.tbAddress.Text = utility.ADDRESS;
                this.tbEmail.Text = utility.EMAIL;
                this.tbPhone.Text = utility.MOBILE;
                this.tbBusinessname.Text = utility.BUSINESSNAME;
                this.tbCompanyName.Text = utility.COMPANY;
                this.btnAdd.Text = "Update";
                mBase.LogAudit(this.Page, "Viewed Company details " + utility.COMPANY, mSession.UserId, eStatus.CREATED);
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

        protected void gvUtility_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                this.gvUtility.PageIndex = e.NewPageIndex;
                this.loadUtilities(false);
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

        private void loadUtilities(bool fromDB = false)
        {
            if (fromDB || this.Session["Utilities"] == null)
                this.Session["Utilities"] = (object)this.dm.getUtilities();
            this.gvUtility.DataSource = this.Session["Utilities"];
            this.gvUtility.DataBind();
        }
    }
}