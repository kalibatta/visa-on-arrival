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
    public partial class Limits : System.Web.UI.Page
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

                loadUsers(true);
                resetControls();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnAdd.Text == "Add")
                {
                    tbLowerlimit.Text = "";
                    tbUpperLimit.Text = ""; 
                    ddlCurrency.SelectedIndex = 0; 
                    btnAdd.Text = "Save";
                }
                else
                {
                    if (!string.IsNullOrEmpty(tbLowerlimit.Text) && !string.IsNullOrEmpty(tbUpperLimit.Text) && ddlCurrency.SelectedIndex > 0)
                    {
                        decimal LowerLimit = 0, UpperLimit = 500000;
                        decimal.TryParse(tbLowerlimit.Text.Trim(), out LowerLimit);
                        decimal.TryParse(tbUpperLimit.Text.Trim(), out UpperLimit);

                        if (btnAdd.Text == "Save")
                        {
                            dm.addTellerLimit(new TELLERLIMITS
                            {
                                LOWER = LowerLimit,
                                UPPER = UpperLimit,
                                CURRENCYID = Convert.ToInt32(ddlCurrency.SelectedValue),
                                USERID = Convert.ToInt32(hfUserId.Value),
                                ACCOUNT = tbAccount.Text.Trim()
                            });
                        }
                        else if (btnAdd.Text == "Update")
                        {
                            TELLERLIMITS u = this.getSelected();
                            if (u != null)
                            {
                                u.LOWER = LowerLimit;
                                u.UPPER = UpperLimit;
                                u.ACCOUNT = tbAccount.Text.Trim();
                                dm.updateTellerLimit(u);

                            }
                        }

                        loadTellerLimits(true);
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

        private TELLERLIMITS getSelected()
        {
            return Session["Selected"] as TELLERLIMITS;
        }
        private void loadUsers(bool fromDB = false)
        {
            if (fromDB || Session["Users"] == null)
                Session["Users"] = dm.getTellers(Criteria());

            gvUser.DataSource = Session["Users"];
            gvUser.DataBind();
        }


        private List<SearchParam> Criteria()
        {
            string profileCode = dm.getConfig("TELLER_PROFILE_CODE").SYSCONFIGVALUE;
            int profileId = dm.getProfileCode(profileCode.Trim()).PROFILEID;


            var l = new List<SearchParam>() {
            new SearchParam { Column = "PROFILEID", Operand = "=", Value = profileId },
            new SearchParam { Column = "STATUSID", Operand = "!=", Value = (int)eStatus.DELETED }
            };

            if (ddlBranch.SelectedIndex > 0)
                l.Add(new SearchParam { Column = "BRANCHID", Operand = "=", Value = Convert.ToInt32(ddlBranch.SelectedValue) });

            return l;
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            resetControls();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            loadUsers(true);
        }

        private void resetControls()
        {

            tbLowerlimit.Text = "";
            tbUpperLimit.Text = "";
            tbAccount.Text = "";
            ddlCurrency.SelectedIndex = 0;
            btnAdd.Text = "Add";
        }
         

        protected void gvUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                var rowId = Convert.ToInt32(e.CommandArgument);
                int id = Convert.ToInt32(gvUser.DataKeys[rowId].Values[0]);

                switch (e.CommandName)
                {
                    case "Select":
                        var v= dm.getUserId(id); 
                        hfUserId.Value = v.USERID.ToString();
                        pnlLimits.GroupingText =   "TELLER LIMITS   (" + v.SURNAME + " " + v.OTHERNAMES + ")";
                        loadTellerLimits(true);
                        resetControls();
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

        private void loadTellerLimits(bool fromDB = false)
        {
            if (fromDB || Session["TellerLimits"] == null)
                Session["TellerLimits"] = dm.getTellerLimits(Convert.ToInt32(hfUserId.Value));

            gvLimits.DataSource = Session["TellerLimits"];
            gvLimits.DataBind();
        }

        protected void gvUser_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvUser.PageIndex = e.NewPageIndex;
                this.loadUsers(); 
            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
                mBase.ShowMsgBox(Page, "An error occured: " + ex.Message, "U-Collection", MsgBoxType.Error);
            }
        }

        protected void gvLimits_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                var rowId = Convert.ToInt32(e.CommandArgument);
                int id = Convert.ToInt32(gvLimits.DataKeys[rowId].Values[0]);

                switch (e.CommandName)
                {
                    case "Select":
                        Session["Selected"] = dm.getTellerLimitId(id);
                        var v = Session["Selected"] as TELLERLIMITS;

                        tbLowerlimit.Text = v.LOWER.ToString("#,##0.00").Trim();
                        tbUpperLimit.Text = v.UPPER.ToString("#,##0.00").Trim();
                        ddlCurrency.SelectedValue = v.CURRENCYID.ToString();
                        tbAccount.Text = v.ACCOUNT.Trim();
                        hfUserId.Value = v.USERID.ToString();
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

        protected void gvLimits_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvLimits.PageIndex = e.NewPageIndex;
                this.loadTellerLimits(); 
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