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
    public partial class Uploads : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!this.IsPostBack)
            {
                var l = (from p in dm.getCurrencys() select new ItemList { Text = p.CURRENCYCODE, Value = p.CURRENCYID.ToString() }).ToList();
                dm.LoadLisItems(ddlCurrency, l, true);
                l = (from p in dm.getBranchsBank() select new ItemList { Text = p.BRANCHNAME, Value = p.BRANCHID.ToString() }).ToList();
                dm.LoadLisItems(ddlBranch, l, true);
                loadBranchs(true);

            }
        }

        private void loadBranchs(bool fromDB = false)
        {
            if (fromDB || Session["Branchs"] == null)
                Session["Branchs"] = dm.getBranchsBank();

            gvBranches.DataSource = Session["Branchs"];
            gvBranches.DataBind();
        }

        protected void gvBranches_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                var rowId = Convert.ToInt32(e.CommandArgument);
                int id = Convert.ToInt32(gvBranches.DataKeys[rowId].Values[0]);

                switch (e.CommandName)
                {
                    case "Select":
                        var v= dm.getBranchId(id); 
                        hfBranchId.Value = v.BRANCHID.ToString();
                        ddlBranch.SelectedValue = v.BRANCHID.ToString();
                        this.loadUploadParameters(true);
                        resetControls();
                        break;
                }
            }
            catch (Exception ex)
            {

            }
        }

        protected void gvBranches_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvBranches.PageIndex = e.NewPageIndex;
                this.loadBranchs();
            }
            catch (Exception ex) { }
        }


        private void loadUploadParameters(bool fromDB = false)
        {
            if (fromDB || Session["UploadParams"] == null)
                Session["UploadParams"] = dm.getUploadparamSearch(Criteria());

            gvUploadParams.DataSource = Session["UploadParams"];
            gvUploadParams.DataBind();
        }

        private void resetControls()
        {
            tbUploadCode.Text = string.Empty;
            tbclearingAccount.Text = string.Empty;
            tbkccaCommAccount.Text = string.Empty;
            tburaCommAccount.Text = string.Empty;
            tbnssfCommAccount.Text = string.Empty;
            tbumemeCommAccount.Text = string.Empty;
            tbmwscCommAccount.Text = string.Empty;
            tbpaywayCommAccount.Text = string.Empty;
            tblocalGovCommAccount.Text = string.Empty;
            btnAdd.Text = "Add";
            ddlCurrency.SelectedIndex = 0;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnAdd.Text == "Add")
                {
                    resetControls();
                    btnAdd.Text = "Save";
                }
                else
                {
                    if (!string.IsNullOrEmpty(tbclearingAccount.Text) && !string.IsNullOrEmpty(tbUploadCode.Text) && ddlCurrency.SelectedIndex > 0)
                    { 
                        if (btnAdd.Text == "Save")
                        {
                            dm.addUploadparam(new UPLOADPARAM
                            {
                                BRANCHID = Convert.ToInt32(ddlBranch.SelectedValue),
                                SOLID = tbUploadCode.Text,
                                CLEARING_ACCOUNT = tbclearingAccount.Text,
                                COMM_ACCOUNT_KCCA = tbkccaCommAccount.Text,
                                COMM_ACCOUNT_URA = tburaCommAccount.Text,
                                COMM_ACCOUNT_NSSF = tbnssfCommAccount.Text,
                                COMM_ACCOUNT_UMEME = tbumemeCommAccount.Text,
                                COMM_ACCOUNT_NWSC = tbmwscCommAccount.Text,
                                COMM_ACCOUNT_PW = tbpaywayCommAccount.Text,
                                COMM_ACCOUNT_LG = tblocalGovCommAccount.Text,
                                CURRENCYID = Convert.ToInt32(ddlCurrency.SelectedValue),

                            });
                        }
                        else if (btnAdd.Text == "Update")
                        {
                            UPLOADPARAM u = this.getSelected();
                            if (u != null)
                            {
                                u.BRANCHID = Convert.ToInt32(ddlBranch.SelectedValue);
                                u.SOLID = tbUploadCode.Text;
                                u.CLEARING_ACCOUNT = tbclearingAccount.Text;
                                u.COMM_ACCOUNT_KCCA = tbkccaCommAccount.Text;
                                u.COMM_ACCOUNT_URA = tburaCommAccount.Text;
                                u.COMM_ACCOUNT_NSSF = tbnssfCommAccount.Text;
                                u.COMM_ACCOUNT_UMEME = tbumemeCommAccount.Text;
                                u.COMM_ACCOUNT_NWSC = tbmwscCommAccount.Text;
                                u.COMM_ACCOUNT_PW = tbpaywayCommAccount.Text;
                                u.COMM_ACCOUNT_LG = tblocalGovCommAccount.Text;
                                u.CURRENCYID = Convert.ToInt32(ddlCurrency.SelectedValue);
                                dm.updateUploadparam(u);

                            }
                        }

                        loadUploadParameters(true);
                        resetControls();
                    }
                }
            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
                mBase.ShowMsgBox(Page, "An error occured: " + ex.Message, "U-Collection", MsgBoxType.Error);
            }
        }


        private List<SearchParam> Criteria()
        {
            int bankid = 0;
            int.TryParse(ddlBranch.SelectedValue, out bankid);
            return new List<SearchParam>() { new SearchParam { Column = "BRANCHID", Operand = "=", Value = bankid } };
        }


      


        private UPLOADPARAM getSelected()
        {
            return Session["Selected"] as UPLOADPARAM;
        }



        protected void btnReset_Click(object sender, EventArgs e)
        {
            resetControls();
        }

        protected void gvUploadParams_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvUploadParams.PageIndex = e.NewPageIndex;
                this.loadUploadParameters();
            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
                mBase.ShowMsgBox(Page, "An error occured: " + ex.Message, "U-Collection", MsgBoxType.Error);
            }
        }

        protected void gvUploadParams_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                var rowId = Convert.ToInt32(e.CommandArgument);
                int id = Convert.ToInt32(gvUploadParams.DataKeys[rowId].Values[0]);

                switch (e.CommandName)
                {
                    case "Select":
                        Session["Selected"] = dm.getUploadparamId(id);
                        var u = Session["Selected"] as UPLOADPARAM;
                        ddlBranch.SelectedValue = u.BRANCHID.ToString();
                        tbUploadCode.Text = u.SOLID.Trim();
                        tbclearingAccount.Text = u.CLEARING_ACCOUNT;
                        tbkccaCommAccount.Text = u.COMM_ACCOUNT_KCCA;
                        tburaCommAccount.Text = u.COMM_ACCOUNT_URA;
                        tbnssfCommAccount.Text = u.COMM_ACCOUNT_NSSF;
                        tbumemeCommAccount.Text = u.COMM_ACCOUNT_UMEME;
                        tbmwscCommAccount.Text = u.COMM_ACCOUNT_NWSC;
                        tbpaywayCommAccount.Text = u.COMM_ACCOUNT_PW;
                        tblocalGovCommAccount.Text = u.COMM_ACCOUNT_LG;
                        ddlCurrency.SelectedValue = u.CURRENCYID.ToString();
                        btnAdd.Text = "Update";
                        break;
                }
            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
                mBase.ShowMsgBox(Page, "An error occured: " + ex.Message, "U-Collection", MsgBoxType.Error);
            }
        }
    }
}