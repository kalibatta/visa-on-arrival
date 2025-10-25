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

namespace U_Collection
{
    public partial class MakerChecker : System.Web.UI.Page
    {
        private DataMap _da;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                this._da = new DataMap();
                if (this.IsPostBack)
                    return;
                mBase.LogAudit(this.Page, "Accessed Page: " + this.Request.RawUrl, mSession.UserId, eStatus.CREATED);                 
                var l = (from p in (_da.MakerCheckerList(mSession.UserId).GroupBy(x=> x.MAKERID).Select(y => y.FirstOrDefault())).Select(q => q.USER1) select new ItemList { Text = p.USERNAME, Value = p.USERID.ToString() }).ToList();
                _da.LoadLisItems(cboUser, l.Distinct().ToList(), true);

                l = (from p in _da.MakerCheckerList(mSession.UserId).GroupBy(x => x.OBJECTNAME).Select(y => y.FirstOrDefault()).Select(q => q.OBJECTNAME).Distinct() select new ItemList { Text = p, Value = p }).ToList();
                _da.LoadLisItems(cboType, l, true);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                this.LoadData(true, int.Parse(this.cboUser.SelectedValue), this.cboType.SelectedIndex > 0 ? this.cboType.SelectedValue : "");
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        private void LoadData(bool fromDb = false, int makerId = 0, string obj = "")
        {
            if (fromDb | this.Session[nameof(MakerChecker)] == null)
            {
                List<MAKERCHECKER> source = this._da.MakerCheckerList(mSession.UserId);
                if (makerId != 0)
                    source = source.Where<MAKERCHECKER>((Func<MAKERCHECKER, bool>)(p => p.MAKERID == makerId)).ToList<MAKERCHECKER>();
                if (obj != "")
                    source = source.Where<MAKERCHECKER>((Func<MAKERCHECKER, bool>)(p => p.OBJECTNAME == obj)).ToList<MAKERCHECKER>();
                this.Session[nameof(MakerChecker)] = (object)source;
            }
            this.gv.DataSource = (object)(this.Session[nameof(MakerChecker)] as List<MAKERCHECKER>);
            this.gv.DataBind();
        }

        protected void gv_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                this.gv.PageIndex = e.NewPageIndex;
                this.LoadData(false, 0, "");
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        protected void gv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                this.LoadData(false, 0, "");
                int int32 = Convert.ToInt32(e.CommandArgument);
                MAKERCHECKER mekerCheckerId = this._da.getMekerCheckerId(Decimal.Parse(((HiddenField)((GridView)e.CommandSource).Rows[int32].FindControl("hfKey")).Value));
                mekerCheckerId.CHECKERID = new int?(mSession.UserId);
                if (e.CommandName == "Select")
                {
                    mekerCheckerId.STATUSID = 3;
                    if (mekerCheckerId.HASHCODE == U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(mekerCheckerId.QUERYSTRING))
                    {
                        this._da.ExecuteQuery(U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.DecryptString(mekerCheckerId.QUERYSTRING).Replace("[checker]", mSession.UserId.ToString()));
                        mBase.LogAudit(this.Page, "Approved Maintenance On " + mekerCheckerId.OBJECTNAME, mSession.UserId, eStatus.CREATED);
                        mBase.ShowMsgBox(this.Page, "Maintenance approval successful", MsgBoxType.Info);
                    }
                }
                else if (e.CommandName == "reject")
                {
                    mekerCheckerId.STATUSID = 4;
                    mBase.LogAudit(this.Page, "Rejected Maintenance On " + mekerCheckerId.OBJECTNAME, mSession.UserId, eStatus.CREATED);
                    mBase.ShowMsgBox(this.Page, "Maintenance rejection successful", MsgBoxType.Info);
                }
                this._da.update(mekerCheckerId);
                this.btnFilter_Click((object)this.btnFilter, (EventArgs)null);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        private void DeleteTempMaintenance()
        {
        }

        protected void gv_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}