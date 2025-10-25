using U_Collection.DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Util;

namespace Web
{
    public partial class eod : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            { 
                if (!IsPostBack)
                {
                    mBase.LogAudit(Page, "Accessed Page: " + Request.RawUrl, mSession.UserId, eStatus.CREATED);
                    LoadDates();
                }
            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
            }
        }


        private void LoadDates()
        {
            var prev = GetDateValue("CURRENT_DATE");
            var curr = Convert.ToDateTime(EndofDay.GetNextDate(prev));
            var next = Convert.ToDateTime(EndofDay.GetNextDate(curr));

            lblOCurDate.Text = GetDateValue("CURRENT_DATE").ToString("dd-MMM-yyy");
            lblONextDate.Text = GetDateValue("NEXT_DATE").ToString("dd-MMM-yyy");
            lblOPrevDate.Text = GetDateValue("PREVIOUS_DATE").ToString("dd-MMM-yyy");
            lblNCurDate.Text = curr.ToString("dd-MMM-yyy");
            lblNNextDate.Text = next.ToString("dd-MMM-yyy");
            lblNPrevDate.Text = prev.ToString("dd-MMM-yyy"); 
        }
        private DateTime GetDateValue(string configKey)
        {
            var dt = DateTime.Now;
            DateTime.TryParse(dm.getConfig(configKey).SYSCONFIGVALUE, out dt);
            return dt;
        }

        protected void btnEod_Click(object sender, EventArgs e)
        {
            try
            {
                string msg;
                var overide = dm.getConfig("EOD_OVERRIDE").SYSCONFIGVALUE;
                var isoveride = overide == "1";
                if (!isoveride)
                {
                    var run = dm.getConfig("EOD_RUNNING").SYSCONFIGVALUE;
                    var isrun = run == "1";
                    if (isrun)
                    {
                        msg = "Another instance of EOD is already running";
                        mBase.ShowMsgBox(Page, msg, "U-Collection", MsgBoxType.Error);
                        return;
                    }

                    var last = dm.getConfig("LAST_EOD_RUN").SYSCONFIGVALUE;
                    var interval = Convert.ToInt32(dm.getConfig("INTER_EOD_INTERVAL").SYSCONFIGVALUE);
                    DateTime dt;
                    DateTime.TryParse(last, out dt);
                    if (DateTime.Now.AddHours(-interval) < dt)
                    {
                        msg = string.Format("Last EOD run was [{0}]. You EOD run request is less than the stipulated interval of [{1}] hours. ", last, interval);
                        mBase.ShowMsgBox(Page, msg, "U-Collection", MsgBoxType.Error); 
                        return;
                    }
                }
                var l = dm.RunEOD();
                msg = l.Aggregate("", (current, s) => current + (string.Format("{0} - {1}:{2}; ", s.TABLENAME, s.ERRORCODE, s.ERRORMESSAGE)));
                mBase.ShowMsgBox(Page, msg.Replace("'", ""), "U-Collection", MsgBoxType.Alert);
                Page_Load(this, e);
                mBase.LogAudit(Page, string.Format("Run EOD "), mSession.UserId, eStatus.CREATED);
            }
            catch (Exception ex)
            {
                mBase.ShowMsgBox(Page, "A problem has occured while running EOD!", "U-Collection", MsgBoxType.Error);
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
            }
        }
         
    }
}