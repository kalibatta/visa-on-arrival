using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Util;

namespace Web
{
    public partial class report : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.IsPostBack)
                return;
            this.loadReport(int.Parse(this.Request.QueryString[0]), true);
            this.resetControls();
        }

        protected void btnPdf_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                string url = (this.Session["ReportObject"] as ReportEngine).WriteCrystalReport(0,this.Session["ReportData"] as DataTable);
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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                this.LoadData(true);
            }
            catch (Exception ex)
            {
                mBase.ShowMsgBox(this.Page, "An Error occured: " + ex.Message, MsgBoxType.Info);
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.resetControls();
        }

        private void resetControls()
        {
            this.tbReference.Text = "";
            this.tbReceiptNo.Text = "";
            this.tbTenantcode.Text = "";
            this.tbPhone.Text = "";
            this.tbName.Text = "";
            this.tbFromAmount.Text = "0";
            this.tbToAmount.Text = "999999999";
            this.tbToDate.Text = this.dm.getValueDate(0).ToString("dd-MMM-yyyy");
            this.tbFromDate.Text = this.dm.getValueDate(0).ToString("dd-MMM-yyyy");
        }

        protected void lbReports_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void LoadData(bool fromDb = false)
        {
            DataTable dataTable1 = new DataTable();
            if (!fromDb)
                return;
            int id = int.Parse(this.lbReports.SelectedValue);
            DateTime result1 = DateTime.Now;
            DateTime result2 = DateTime.Now;
            Decimal result3 = new Decimal();
            Decimal result4 = new Decimal(1000000000);
            DateTime.TryParse(this.tbFromDate.Text.Trim(), out result1);
            DateTime.TryParse(this.tbToDate.Text.Trim(), out result2);
            Decimal.TryParse(this.tbFromAmount.Text.Trim(), out result3);
            Decimal.TryParse(this.tbToAmount.Text.Trim(), out result4);
            string str = this.dm.getParameterKey("REPORTS_LOCATION").ITEMVALUE.Trim();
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
                    ReportEngine reportEngine = new ReportEngine()
                    {
                        custName = this.tbName.Text.Trim() ?? "",
                        minAmount = result3,
                        minDate = result1,
                        reference = this.tbReference.Text.Trim() ?? "",
                        recieptno = this.tbReceiptNo.Text.Trim() ?? "",
                        maxAmount = result4,
                        maxDate = result2,
                        custPhone = this.tbPhone.Text.Trim() ?? "",
                        tenantcode = this.tbTenantcode.Text.Trim() ?? "",
                        user = mSession.UserId,
                        report = this.dm.getReportId(id),
                        ReportsDir = path,
                        MyBank = this.dm.getParameterKey("BANK_NAME").ITEMVALUE.Trim(),
                        UserName = mSession.FullNames
                    };
                    this.Session["ReportData"] = (object)reportEngine.ReportData("");
                    this.Session["ReportObject"] = (object)reportEngine;
                    DataTable dataTable2 = this.Session["ReportData"] as DataTable;
                    DataTable dataTable3 = new DataTable();
                    if (dataTable2.Rows.Count != 0)
                    {
                        dataTable3.Columns.Add("REPORTNAME");
                        dataTable3.Columns.Add("RECORDS");
                        dataTable3.Rows.Add((object)reportEngine.report.REPORTNAME, (object)dataTable2.Rows.Count.ToString("#,##0"));
                    }
                    this.gvPrint.DataSource = (object)dataTable3;
                    this.gvPrint.DataBind();
                }
            }
        }

        protected void gvPrint_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void loadReport(int type, bool fromDB = false)
        {
            if (fromDB || this.Session["ReportList"] == null)
                this.Session["ReportList"] = (object)this.dm.getReport(type);
            this.lbReports.DataSource = this.Session["ReportList"];
            this.lbReports.DataBind();
        }
    }
}
