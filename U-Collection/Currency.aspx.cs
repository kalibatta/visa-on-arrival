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
    public partial class Currency : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                loadCurrencies(true);
                resetControls();
            }
        }

        protected void gvCurrency_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                var rowId = Convert.ToInt32(e.CommandArgument);
                int id = Convert.ToInt32(gvCurrency.DataKeys[rowId].Values[0]);

                switch (e.CommandName)
                {
                    case "Select":
                        Session["Selected"] = dm.getCurrencyId(id);
                        var v = Session["Selected"] as CURRENCY;

                        tbName.Text = v.CURRENCYNAME.Trim();
                        tbCode.Text = v.CURRENCYCODE.Trim();
                        tbIsoCode.Text = v.ISOCODE.Trim();
                        tbUploadCode.Text = v.UPLOADCODE.Trim();
                        tbValueCap.Text = v.VALUECAP.ToString("#,##0.00").Trim();
                        tbExchangeRate.Text = v.EXCHANGERATE.ToString("#,##0.00").Trim();
                        chkRoundOff.Checked = v.ROUNDCENTS;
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

        protected void gvCurrency_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvCurrency.PageIndex = e.NewPageIndex;
                this.loadCurrencies();
                resetControls();
            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
                mBase.ShowMsgBox(Page, "An error occured: " + ex.Message, "U-Collection", MsgBoxType.Error);
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            resetControls();
        }


        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                dm.deleteCurrency(this.getSelected());
                loadCurrencies(true);
                resetControls();
            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
                mBase.ShowMsgBox(Page, "An error occured: " + ex.Message, "U-Collection", MsgBoxType.Error);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnAdd.Text == "Add")
                {
                    tbName.Text = "";
                    tbCode.Text = "";
                    tbIsoCode.Text = "";
                    tbUploadCode.Text = "";
                    tbValueCap.Text = "";
                    tbExchangeRate.Text = "";
                    chkRoundOff.Checked = false;
                    btnAdd.Text = "Save";
                }
                else
                {
                    if (!string.IsNullOrEmpty(tbName.Text) && !string.IsNullOrEmpty(tbCode.Text) && !string.IsNullOrEmpty(tbIsoCode.Text)
                        && !string.IsNullOrEmpty(tbValueCap.Text) && !string.IsNullOrEmpty(tbExchangeRate.Text))
                    {
                        decimal valuecap = 0, exchangerate = 1;
                        decimal.TryParse(tbValueCap.Text.Trim(), out valuecap);
                        decimal.TryParse(tbExchangeRate.Text.Trim(), out exchangerate);

                        if (btnAdd.Text == "Save")
                        {
                            dm.addCurrency(new CURRENCY
                            {
                                CURRENCYNAME = tbName.Text.Trim().ToUpper(),
                                CURRENCYCODE =  tbCode.Text.Trim().ToUpper(),
                                ISOCODE =  tbIsoCode.Text.Trim().ToUpper(),
                                UPLOADCODE = tbUploadCode.Text.Trim().ToUpper(),
                                VALUECAP = valuecap,
                                EXCHANGERATE = exchangerate,
                                ROUNDCENTS = chkRoundOff.Checked
                        });
                        }
                        else if (btnAdd.Text == "Update")
                        {
                            CURRENCY u = this.getSelected();
                            if (u != null)
                            {
                                u.CURRENCYNAME = tbName.Text.Trim().ToUpper();
                                u.CURRENCYCODE = tbCode.Text.Trim().ToUpper();
                                u.ISOCODE = tbIsoCode.Text.Trim().ToUpper();
                                u.UPLOADCODE = tbUploadCode.Text.Trim().ToUpper();
                                u.VALUECAP = valuecap;
                                u.EXCHANGERATE = exchangerate;
                                u.ROUNDCENTS = chkRoundOff.Checked;
                                u.STATUSID = (int)eStatus.CREATED;

                                dm.updateCurrency(u);

                            }
                        }

                        loadCurrencies(true);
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



        private void resetControls()
        {
            tbName.Text = "";
            tbCode.Text = "";
            tbIsoCode.Text = "";
            tbValueCap.Text = "";
            tbUploadCode.Text = "";
            tbExchangeRate.Text = "";
            chkRoundOff.Checked = false;
            btnAdd.Text = "Add";
        }

        private CURRENCY getSelected()
        {
            return Session["Selected"] as CURRENCY;
        }
        private void loadCurrencies(bool fromDB = false)
        {
            if (fromDB || Session["Currencies"] == null)
                Session["Currencies"] = dm.getCurrencySearch(Criteria());

            gvCurrency.DataSource = Session["Currencies"];
            gvCurrency.DataBind();
        }

        private List<SearchParam> Criteria()
        {
            var l = new List<SearchParam>(); 
            if (string.IsNullOrEmpty(tbNameSearch.Text))
                l.Add(new SearchParam { Column = "CURRENCYNAME", Operand = "in", Value = tbNameSearch.Text.Trim() });

            return l;
        }

        protected void tbnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                loadCurrencies(true);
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