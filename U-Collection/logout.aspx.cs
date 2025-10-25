using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Util;

namespace U_Collection
{
    public partial class logout : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                var sd = (Session["usersession"] as SessionDetail);
                if (sd != null)
                { 
                    var u = dm.getUserId(sd.UserId);
                    u.STATUSID = (int)eStatus.APPROVED;
                    dm.updateUser(u);
                    sd.UserId = 0;
                    Session["usersession"] = null;
                }
            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
                mBase.ShowMsgBox(Page, "An error occured: " + ex.Message, "U-Collection", MsgBoxType.Error);
            }
            finally
            {
                Response.Redirect(ResolveUrl("~/login.aspx"));
            }
        }
    }
}