using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Util;
using U_Collection.BusinessLogicLayer.Security;
using U_Collection.DataAccessLayer.Models;

namespace U_Collection
{
    public partial class changepass : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();
        protected void Page_Load(object sender, EventArgs e)
        {
            mBase.LogAudit(this.Page, "Accessed Page: " + this.Request.RawUrl, mSession.UserId, eStatus.CREATED);
        }

        protected void btnChange_Click(object sender, EventArgs e)
        {
            try
            {
                USER userId = this.dm.getUserId(mSession.UserId);
                if (userId.PASSWORD == U_Collection.BusinessLogicLayer.Security.DataLogic.Encrypt(this.txtOld.Text.Trim()))
                {
                    string str = this.dm.ChangeUserPassword(userId.USERID, U_Collection.BusinessLogicLayer.Security.DataLogic.Encrypt(this.txtNew.Text.Trim()), this.txtNew.Text.Trim());
                    if (str.Contains("OK"))
                    {
                        this.Session["usermessage"] = (object)"";
                        this.Response.Redirect(this.ResolveUrl("~/default.aspx?id=pass"));
                    }
                    else
                        this.lblMsg.Text = str;
                }
                else
                    this.lblMsg.Text = "Invalid Current Password";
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

        protected void btnClear_Click(object sender, EventArgs e)
        {
        }
    }
}
