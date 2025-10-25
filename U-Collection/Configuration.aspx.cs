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
    public partial class Configuration : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.IsPostBack)
                return;
            mBase.LogAudit(this.Page, "Accessed Page: " + this.Request.RawUrl, mSession.UserId, eStatus.CREATED);
            this.loadParameters(true);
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
                string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("DELETE FROM [dbo].[SYSCONGFIG]  WHERE [SYSCONGFIGID] = {1}", (object)this.getParameter().SYSCONGFIGID));
                string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                this.dm.add(new MAKERCHECKER()
                {
                    OBJECTCATEGORY = 2,
                    OBJECTNAME = "SYSTEM CONFIG",
                    HASHCODE = str,
                    MAKERID = mSession.UserId,
                    ACTIONDESCRIPTION = "UPDATED SYSTEM CONFIG: " + this.tbKey.Text.Trim(),
                    QUERYSTRING = Message,
                    STATUSID = 5
                });
                mBase.LogAudit(this.Page, "deleted system config: " + this.tbKey.Text.Trim(), mSession.UserId, eStatus.DELETED);
                mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
                this.loadParameters(true);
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
                    this.tbKey.Text = "";
                    this.tbValue.Text = "";
                    this.tbDescription.Text = "";
                    this.tbsearchValue.Text = "";
                    this.Session["Selected"] = (object)null;
                    this.btnAdd.Text = "Save";
                    this.btnDelete.Enabled = false;
                }
                else
                {
                    if (this.tbKey.Text.Trim() == null && !(this.tbKey.Text.Trim() != "") || this.tbValue.Text.Trim() == null && !(this.tbValue.Text.Trim() != "") || this.tbDescription.Text.Trim() == null && !(this.tbDescription.Text.Trim() != ""))
                        return;
                    if (this.btnAdd.Text == "Save")
                    {
                        this.dm.addConfig(new SYSCONGFIG()
                        {
                            SYSCONFIGNAME = this.tbKey.Text.Trim(),
                            SYSCONFIGVALUE = this.tbValue.Text.Trim(),
                            SYSCONFIGDESC = this.tbDescription.Text.Trim()
                        });
                        string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("INSERT INTO [dbo].[SYSCONGFIG]([SYSCONFIGNAME],[SYSCONFIGVALUE],[SYSCONFIGDESC],[STATUSID]) VALUES('{0}','{1}','{2}',3)", (object)this.tbKey.Text.Trim(), (object)this.tbValue.Text.Trim(), (object)this.tbDescription.Text.Trim()));
                        string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                        this.dm.add(new MAKERCHECKER()
                        {
                            OBJECTCATEGORY = 2,
                            OBJECTNAME = "SYSTEM CONFIG",
                            HASHCODE = str,
                            MAKERID = mSession.UserId,
                            ACTIONDESCRIPTION = "ADDED SYSTEM CONFIG: " + this.tbKey.Text.Trim(),
                            QUERYSTRING = Message,
                            STATUSID = 1
                        });
                        mBase.LogAudit(this.Page, "added system config: " + this.tbKey.Text.Trim(), mSession.UserId, eStatus.CREATED);
                    }
                    else if (this.btnAdd.Text == "Update")
                    {
                        SYSCONGFIG parameter = this.getParameter();
                        if (parameter != null)
                        {
                            string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString(string.Format("UPDATE [dbo].[SYSCONGFIG]SET [SYSCONFIGVALUE] = '{0}',[SYSCONFIGDESC] = '{1}' WHERE [SYSCONGFIGID] = {2}", (object)this.tbValue.Text.Trim(), (object)this.tbDescription.Text.Trim(), (object)parameter.SYSCONGFIGID));
                            string str = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                            this.dm.add(new MAKERCHECKER()
                            {
                                OBJECTCATEGORY = 2,
                                OBJECTNAME = "SYSTEM CONFIG",
                                HASHCODE = str,
                                MAKERID = mSession.UserId,
                                ACTIONDESCRIPTION = "UPDATED SYSTEM CONFIG: " + this.tbKey.Text.Trim(),
                                QUERYSTRING = Message,
                                STATUSID = 2
                            });
                            mBase.LogAudit(this.Page, "updated system config: " + this.tbKey.Text.Trim(), mSession.UserId, eStatus.EDITED);
                            this.loadParameters(true);
                            this.resetControls();
                        }
                        mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
                    }
                    this.loadParameters(true);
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
            this.tbKey.Text = "";
            this.tbValue.Text = "";
            this.tbDescription.Text = "";
            this.tbsearchValue.Text = "";
            this.Session["Selected"] = (object)null;
            this.btnAdd.Text = "Add";
        }

        private SYSCONGFIG getParameter()
        {
            return this.Session["Selected"] as SYSCONGFIG;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                this.loadParameters(true);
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

        protected void gvParameter_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int int32 = Convert.ToInt32(this.gvParameter.DataKeys[Convert.ToInt32(e.CommandArgument)].Values[0]);
                if (!(e.CommandName == "Select"))
                    return;
                this.Session["Selected"] = (object)this.dm.getConfigId(int32);
                SYSCONGFIG syscongfig = this.Session["Selected"] as SYSCONGFIG;
                this.tbKey.Text = syscongfig.SYSCONFIGNAME;
                this.tbValue.Text = syscongfig.SYSCONFIGVALUE;
                this.tbDescription.Text = syscongfig.SYSCONFIGDESC;
                this.btnAdd.Text = "Update";
                mBase.LogAudit(this.Page, "Viewed config details " + syscongfig.SYSCONFIGNAME, mSession.UserId, eStatus.CREATED);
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

        protected void gvParameter_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                this.gvParameter.PageIndex = e.NewPageIndex;
                this.loadParameters(false);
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

        private void loadParameters(bool fromDB = false)
        {
            if (fromDB || this.Session["Parameters"] == null)
            {
                if (this.tbsearchValue.Text.Trim() != "")
                    this.Session["Parameters"] = (object)this.dm.getConfigSearch(this.tbsearchValue.Text.Trim());
                else
                    this.Session["Parameters"] = (object)this.dm.getConfigs();
            }
            this.gvParameter.DataSource = this.Session["Parameters"];
            this.gvParameter.DataBind();
        }
    }
}