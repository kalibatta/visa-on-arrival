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
    public partial class Holiday : System.Web.UI.Page
    {

        private DataMap dm = new DataMap();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                loadHolidays(true);
                resetControls();
            }
        }

        protected void gvHolidays_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                var rowId = Convert.ToInt32(e.CommandArgument);
                int id = Convert.ToInt32(gvHolidays.DataKeys[rowId].Values[0]);

                switch (e.CommandName)
                {
                    case "Select":
                        Session["Selected"] = dm.getHolidayId(id);
                        var v = Session["Selected"] as HOLIDAY;

                        tbName.Text = v.HOLIDAYNAME.Trim();
                        tbDate.Text = v.HOLIDAYDATE.ToShortDateString();
                        chkRecuring.Checked = v.RECURRENT;
                        chkLocal.Checked = v.LCYHOLIDAY;
                        chkInternational.Checked = v.FCYHOLIDAY;
                        chkDeleted.Checked = (v.STATUSID == (int)eStatus.DELETED)? true: false; 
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

        protected void gvHolidays_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvHolidays.PageIndex = e.NewPageIndex;
                this.loadHolidays();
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
                dm.deleteHoliday(this.getHoliday());
                loadHolidays(true);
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
                    tbDate.Text = "";
                    chkRecuring.Checked = false;
                    chkLocal.Checked = false;
                    chkInternational.Checked = false;
                    chkDeleted.Checked = false; 
                    btnAdd.Text = "Save";
                }
                else
                {
                    if ( tbName.Text.Trim() != null && tbDate.Text.Trim() != "" )
                    {
                        DateTime hol = DateTime.Now;
                        DateTime.TryParse(tbDate.Text, out hol);

                        if (btnAdd.Text == "Save")
                        {
                            dm.addHoliday(new HOLIDAY
                            {
                              HOLIDAYNAME = tbName.Text.ToString().ToUpper(),
                              HOLIDAYDATE = hol,
                              RECURRENT =  chkRecuring.Checked,
                              LCYHOLIDAY = chkLocal.Checked,
                              FCYHOLIDAY =  chkInternational.Checked,
                              STATUSID =  chkDeleted.Checked ?(int)eStatus.DELETED : (int)eStatus.CREATED
                            });
                        }
                        else if (btnAdd.Text == "Update")
                        {
                            HOLIDAY u = this.getHoliday();
                            if (u != null)
                            {
                                u.HOLIDAYNAME = tbName.Text.ToString().ToUpper();
                                u.HOLIDAYDATE = hol;
                                u.RECURRENT = chkRecuring.Checked;
                                u.LCYHOLIDAY = chkLocal.Checked;
                                u.FCYHOLIDAY = chkInternational.Checked;
                                u.STATUSID = chkDeleted.Checked ? (int)eStatus.DELETED : (int)eStatus.CREATED;

                                dm.updateHoliday(u);

                            }
                        }

                        loadHolidays(true);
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
            tbDate.Text = "";
            chkRecuring.Checked = false;
            chkLocal.Checked = false;
            chkInternational.Checked = false;
            chkDeleted.Checked = false;
            btnAdd.Text =  "Add";
        }

        private HOLIDAY getHoliday()
        {
            return Session["Selected"] as HOLIDAY;
        }
        private void loadHolidays(bool fromDB = false)
        {
            if (fromDB || Session["Holidays"] == null)
                Session["Holidays"] = dm.getHolidaySearch(Criteria());

            gvHolidays.DataSource = Session["Holidays"];
            gvHolidays.DataBind();
        }

        private List<SearchParam> Criteria()
        {
            var l = new List<SearchParam>();

            if (chkDate.Checked)
            {
                int year = DateTime.Now.Year;
                DateTime start = new DateTime(year, 1, 1);
                DateTime End = new DateTime(year, 12, 31);
                 
                DateTime.TryParse(tbFromDate.Text, out start);
                DateTime.TryParse(tbToDate.Text, out End);

                l.Add(new SearchParam { Column = "HOLIDAYDATE", Operand = ">=", Value = start });
                l.Add(new SearchParam { Column = "HOLIDAYDATE", Operand = "<=", Value = End });
            }
                

            if (chkName.Checked && !string.IsNullOrEmpty(tbNameSearch.Text))
                l.Add(new SearchParam { Column = "HOLIDAYNAME", Operand = "in", Value = tbNameSearch.Text.Trim() });
             
            return l;
        }

        protected void tbnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                loadHolidays(true);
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