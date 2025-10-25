using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Util;
using U_Collection.DataAccessLayer.Models;

namespace U_Collection
{
    public partial class audits : System.Web.UI.Page
    {
        private DataMap _da;
        private SessionDetail _sd;
        private string dt;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                this._da = new DataMap();
                this.dt = this._da.getValueDate(0).ToString("dd-MMM-yyyy");
                if (this.IsPostBack)
                    return;
                mBase.LogAudit(this.Page, "Accessed Page: " + this.Request.RawUrl, mSession.UserId, eStatus.CREATED);
                this._da.LoadLisItems(this.cboOurBranch, this._da.getBranchsBank().Select<BRANCH, ItemList>((Func<BRANCH, ItemList>)(p => new ItemList()
                {
                    Text = p.BRANCHNAME,
                    Value = p.BRANCHID.ToString()
                })).ToList<ItemList>(), true);
                this.cboOurBranch.Enabled = true;
                this.txtMinDate.Text = this.dt;
                this.txtMaxDate.Text = this.dt;
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                this.LoadData(true);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        private void LoadData(bool fromDb = false)
        {
            string text1 = this.txtMinDate.Text;
            string text2 = this.txtMaxDate.Text; 
            int branchId = Convert.ToInt32(cboOurBranch.SelectedValue ==""?"0": cboOurBranch.SelectedValue);
            string Searchtext = this.txtSearchText.Text;
            DataTable dataTable = new DataTable();
            string str = this._da.getParameterKey("REPORTS_LOCATION").ITEMVALUE.Trim();
            if (string.IsNullOrEmpty(str))
            {
                mBase.ShowMsgBox((Page)this, "Reports location parameter is not maintained!", MsgBoxType.Error);
            }
            else
            {
                string path = string.Format("{0}{1}Reports\\", (object)str, str.EndsWith("\\") ? (object)"" : (object)"\\");
                if (!Directory.Exists(path))
                {
                    mBase.ShowMsgBox((Page)this, "Reports location maintained does not exists!", MsgBoxType.Error);
                }
                else
                {
                    int num = !(this.cbouser.Text != "---SELECT---") || !(this.cbouser.Text != "") ? 0 : int.Parse(this.cbouser.SelectedValue);
                    ReportEngine reportEngine = new ReportEngine()
                    {
                        minDate = DateTime.Parse(text1),
                        maxDate = DateTime.Parse(text2),
                        report = this._da.getReportId(5),
                        ReportsDir = path,
                        user = num,
                        branchId = branchId,
                        SearchText = Searchtext,
                        MyBank = this._da.getParameterKey("BANK_NAME").ITEMVALUE.Trim(),
                        UserName = mSession.FullNames
                    };
                    this.Session["ReportData"] = (object)reportEngine.ReportData("");
                    this.Session["ReportObject"] = (object)reportEngine;
                    this.gv.DataSource = (object)(this.Session["ReportData"] as DataTable);
                    this.gv.DataBind();
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                WebUtil.ResetControls(this.pnlFilters.Controls);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        protected void gv_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                this.gv.PageIndex = e.NewPageIndex;
                this.LoadData(false);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        protected void btnPdf_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                string url = (this.Session["ReportObject"] as ReportEngine).WriteCrystalReport(0, this.Session["ReportData"] as DataTable);
                if (string.IsNullOrEmpty(url))
                    return;
                mBase.Redirect(url, "_blank", "");
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        protected void btnCsv_Click(object sender, ImageClickEventArgs e)
        {
        }

        protected void btnExcel_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                string url = (this.Session["ReportObject"] as ReportEngine).WriteCrystalReport(1,this.Session["ReportData"] as DataTable);
                if (string.IsNullOrEmpty(url))
                    return;
                mBase.Redirect(url, "_blank", "");
            }
            catch (Exception ex)
            {
                mBase.ShowMsgBox(this.Page, "An Error occured: " + ex.Message, MsgBoxType.Info);
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        protected void cboOurBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cboOurBranch.SelectedIndex <= 0)
                return;
            this._da.LoadLisItems(this.cbouser, this._da.GetUsersByBranch((int)Convert.ToInt16(this.cboOurBranch.SelectedValue)).Select<USER, ItemList>((Func<USER, ItemList>)(p => new ItemList()
            {
                Text = p.USERNAME,
                Value = p.USERID.ToString()
            })).ToList<ItemList>(), true);
        }

        protected void txtMinDate_TextChanged(object sender, EventArgs e)
        {
        }

        protected void cbouser_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}