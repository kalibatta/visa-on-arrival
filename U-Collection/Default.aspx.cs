using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using U_Collection.BusinessLogicLayer.BankInterface;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Util;

namespace U_Collection
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.IsPostBack)
                    return;
                mBase.LogAudit(this.Page, "Accessed Page: " + this.Request.RawUrl, mSession.UserId, eStatus.CREATED);
                if (!this.Request.QueryString.HasKeys())
                    return;
                string str = this.Request.QueryString["id"];
                if (!(str == "access"))
                {
                    if (!(str == "pass"))
                        return;
                    mBase.ShowMsgBox(this.Page, "Your password was successfully changed", MsgBoxType.Info);
                }
                else
                    mBase.ShowMsgBox(this.Page, "You are not permitted to view the requested resource", MsgBoxType.Error);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        public string GetSessionData(int id)
        {
            switch (id)
            {
                case 100:
                    return mSession.FullNames;
                case 152:
                    return mSession.LcyDate.ToString("dd-MMM-yyyy");
                case 230:
                    return mSession.UserBranch;
                default:
                    return "";
            }
        }
    }
}
