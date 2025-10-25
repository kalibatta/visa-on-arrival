using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Util;

namespace U_Collection
{
    public partial class SysSettings : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            mBase.LogAudit(Page, "Accessed Page: " + Request.RawUrl, mSession.UserId, eStatus.CREATED);
        }
    }
}