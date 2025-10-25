using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using U_Collection.BusinessLogicLayer.BankInterface;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.ThirdParties;
using U_Collection.BusinessLogicLayer.Util;
using U_Collection.DataAccessLayer.Models;

namespace U_Collection
{
    public partial class uraAuthorize : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();
        private URAInterface ura = new URAInterface();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var l = (from p in dm.getBanks() select new ItemList { Text = p.BANKNAME, Value = p.BANKCODE.ToString() }).ToList();
                dm.LoadLisItems(ddlnotifyDestBank, l, true);
                resetFilter();
                resetStatusPanel();
                loadTransactions(true);
            }
        }

        void resetFilter()
        {
            tbfilterfromDate.Text = dm.getValueDate(0).ToString("dd MMM yyyy");
            tbfiltertoDate.Text = dm.getValueDate(0).ToString("dd MMM yyyy");
            tbfilterPRN.Text = "";
            tbfilterReference.Text = "";
            tbfilterfromAmount.Text = "0";
            tbfiltertoAmount.Text = "10000000";
            resetStatusPanel();
            loadTransactions(true);
        }
        private List<SearchParam> Criteria()
        {
            DateTime fromDate = DateTime.Now, toDate = DateTime.Now;
            DateTime.TryParse(tbfilterfromDate.Text.Trim(), out fromDate);
            DateTime.TryParse(tbfiltertoDate.Text.Trim(), out toDate);

            decimal fromAmount = 0, toAmount = 10000000;
            decimal.TryParse(tbfilterfromAmount.Text.Trim(), out fromAmount);
            decimal.TryParse(tbfiltertoAmount.Text.Trim(), out toAmount);

            var l = new List<SearchParam>()
            {
                new SearchParam { Column = "BRANCHID", Operand = "=", Value = mSession.UserBranchId },
                new SearchParam { Column = "MAKER", Operand = "!=", Value = mSession.UserId },
                new SearchParam { Column = "PAY_DATE", Operand = ">=", Value = fromDate },
                new SearchParam { Column = "PAY_DATE", Operand = "<=", Value = toDate }

            };

            if (chkAmount.Checked)
            {
                l.Add(new SearchParam { Column = "AMOUNT_PAID", Operand = ">=", Value = fromAmount });
                l.Add(new SearchParam { Column = "AMOUNT_PAID", Operand = "<=", Value = toAmount });
            }

            if (chkPRN.Checked && !string.IsNullOrEmpty(tbfilterPRN.Text.Trim()))
                l.Add(new SearchParam { Column = "PRN", Operand = "=", Value = tbfilterPRN.Text.Trim() });
            if (chkReference.Checked && !string.IsNullOrEmpty(tbfilterReference.Text.Trim()))
                l.Add(new SearchParam { Column = "BANK_REFERENCE", Operand = "=", Value = tbfilterPRN.Text.Trim() });

            return l;
        }

        private void loadTransactions(bool fromDB = false)
        {
            try
            {  
                if (fromDB || Session["Transactions"] == null)
                    Session["Transactions"] = dm.getURAAuthorizePaymentSearch(Criteria());

                gvTransactions.DataSource = Session["Transactions"];
                gvTransactions.DataBind();
            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
                mBase.ShowMsgBox(Page, "An error occured: " + ex.Message, "U-Collection", MsgBoxType.Error);
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            loadTransactions(true);
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            resetFilter();
        }

        void resetStatusPanel()
        {
            tbnotifyPRN.Text = "";
            tbnotifyName.Text = "";
            tbnotifyTIN.Text = "";
            tbnotifyAmountDue.Text = "";
            tbnotifyAmountPaid.Text = "";
            tbnotifyRegDate.Text = "";
            tbnotifyExpireDate.Text = "";
            tbnotifyStatus.Text = "";
            tbnotifyCheque.Text = "";
            tbnotifyValueDate.Text = "";
            ddlnotifyDestBank.SelectedIndex = 0;
            ddlnotifyDestBranch.DataSource = new List<ItemList>();
            ddlnotifyDestBranch.DataBind();
            tbnotifyPayDate.Text = "";
            tbnotifyBankRef.Text = "";
        }

        protected void gvTransactions_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvTransactions.PageIndex = e.NewPageIndex;
                loadTransactions();
            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
                mBase.ShowMsgBox(Page, "An error occured: " + ex.Message, "U-Collection", MsgBoxType.Error);
            }
        }


        protected void gvTransactions_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            try
            {
                var rowId = Convert.ToInt32(e.CommandArgument);
                var paymentId = Convert.ToInt32(gvTransactions.DataKeys[rowId].Values[0]);

                Session["PAYMENT"] = dm.getURAPaymentId(paymentId);
                switch (e.CommandName)
                {
                    case "Select":
                        resetStatusPanel();
                        Session["PAYMENT"] = dm.getURAPaymentId(paymentId);
                        mvTransactionDetails.SetActiveView(vDetails);
                        var q = (Session["PAYMENT"] as URAPAYMENTS);
                        tbnotifyPRN.Text = q.PRN;
                        tbnotifyName.Text = q.CUSTOMER_NAME;
                        tbnotifyTIN.Text = q.CUSTOMER_REF;
                        tbnotifyAmountDue.Text = ((decimal)q.AMOUNT_DUE).ToString("#,##0.00");
                        tbnotifyAmountPaid.Text = ((decimal)q.AMOUNT_PAID).ToString("#,##0.00");
                        tbnotifyRegDate.Text = ((DateTime)q.PRDATE).ToString("dd MMM yyyy");
                        tbnotifyExpireDate.Text = ((DateTime)q.EXPIRE_DATE).ToString("dd MMM yyyy");
                        tbnotifyStatus.Text = q.STATUS;
                        tbnotifyCheque.Text = q.CHEQUENO;
                        tbnotifyValueDate.Text = ((DateTime)q.VALUE_DATE).ToString("dd MMM yyyy");
                        ddlnotifyDestBank.SelectedValue = q.CHQ_BANK;

                        var j = (from x in dm.getBranchsByBankCode(q.CHQ_BANK) select new ItemList { Text = x.BRANCHNAME, Value = x.BOUCODE.Trim() }).ToList();
                        dm.LoadLisItems(ddlnotifyDestBranch, j, true);
                        ddlnotifyDestBranch.SelectedValue = q.CHQ_BRANCH;

                        tbnotifyPayDate.Text = ((DateTime)q.PAY_DATE).ToString("dd MMM yyyy");
                        tbnotifyBankRef.Text = q.BANK_REFERENCE;
                        tbnotifyStatus.BackColor = q.STATUS == "A" ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                        btnAuthorize.Enabled = q.STATUS == "A" ? true : false;
                        hfpaymentId.Value = q.PAYMENTID.ToString();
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


        protected void btnAuthorize_Click(object sender, EventArgs e)
        {
            try
            {
                int id = 0;
                int.TryParse(hfpaymentId.Value, out id);
                var payment = new URAPAYMENTS();

                if (id > 0)
                    payment = dm.getURAPaymentPRN(tbnotifyPRN.Text.Trim());
                if (payment != null)
                {
                    var upload = dm.postURA(payment.BANK_REFERENCE, payment.PRN, mSession.UserId);
                    if (upload != null)
                    {
                        mvTransactionDetails.SetActiveView(vPost);
                        Session["UPLOAD"] = upload.OrderBy(x => x.SERIAL_N0).ToList();
                        gvUploadData.DataSource = Session["UPLOAD"];
                        gvUploadData.DataBind();

                        var TransactionList = (Session["UPLOAD"] as List<UPLOADDATA>);
                        if (TransactionList.Where(x => x.SUCCESSFUL == true).Count() >= 3)
                        {
                            btnpost.Text = "Print";
                            tbResponse.Text = "TRANSACTION POSTED SUCCESSFULY ";
                            tbResponse.ForeColor = System.Drawing.Color.Green;
                        }
                        else
                        {
                            btnpost.Text = "Post";
                            tbResponse.Text = "TRANSACTION NOT/PARTIALLY POSTED";
                            tbResponse.ForeColor = System.Drawing.Color.Red;
                        }
                        mBase.ShowMsgBox(Page, tbResponse.Text, "U-Collection", MsgBoxType.Info);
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

        protected void btnpost_Click(object sender, EventArgs e)
        {
            FinacleTransactions finacle = new FinacleTransactions();
            try
            {
                var msg = "";

                if (btnpost.Text == "Post")
                {
                    var TransactionList = (Session["UPLOAD"] as List<UPLOADDATA>);

                    foreach (GridViewRow r in gvUploadData.Rows)
                    {
                        if ((r.FindControl("chkAuthorize") as CheckBox).Checked && (r.FindControl("chkAuthorize") as CheckBox).Enabled)
                        {
                            TransactionList.Where(x => x.UPLOADID == Convert.ToInt32(gvUploadData.DataKeys[r.RowIndex].Values[0])).FirstOrDefault();

                            if (TransactionList.Where(x => x.UPLOADID == Convert.ToInt32(gvUploadData.DataKeys[r.RowIndex].Values[0])).FirstOrDefault().RESPCODE != "000")
                            {
                                TransactionList.Where(x => x.UPLOADID == Convert.ToInt32(gvUploadData.DataKeys[r.RowIndex].Values[0])).FirstOrDefault().TOHOST = DateTime.Now;
                                var resp = finacle.postTransaction(TransactionList.Where(x => x.UPLOADID == Convert.ToInt32(gvUploadData.DataKeys[r.RowIndex].Values[0])).FirstOrDefault());
                                if (resp != null)
                                {
                                    TransactionList.Where(x => x.UPLOADID == Convert.ToInt32(gvUploadData.DataKeys[r.RowIndex].Values[0])).FirstOrDefault().RESPCODE = resp.ACTION_CODE;
                                    TransactionList.Where(x => x.UPLOADID == Convert.ToInt32(gvUploadData.DataKeys[r.RowIndex].Values[0])).FirstOrDefault().RESPMSG = finacle.FinacleError(resp.ACTION_CODE);
                                    if (resp.ACTION_CODE == "000")
                                    {
                                        TransactionList.Where(x => x.UPLOADID == Convert.ToInt32(gvUploadData.DataKeys[r.RowIndex].Values[0])).FirstOrDefault().SUCCESSFUL = true;
                                        TransactionList.Where(x => x.UPLOADID == Convert.ToInt32(gvUploadData.DataKeys[r.RowIndex].Values[0])).FirstOrDefault().REJECTED = false;
                                    }
                                    else
                                    {
                                        TransactionList.Where(x => x.UPLOADID == Convert.ToInt32(gvUploadData.DataKeys[r.RowIndex].Values[0])).FirstOrDefault().SUCCESSFUL = false;
                                        TransactionList.Where(x => x.UPLOADID == Convert.ToInt32(gvUploadData.DataKeys[r.RowIndex].Values[0])).FirstOrDefault().REJECTED = true;
                                    }


                                }
                                else
                                {
                                    tbResponse.Text = "FAILED TO POST TRANSACTION. PLEASE CONTACT SYSTEM ADMIN FOR ASSISTANCE";
                                    tbResponse.ForeColor = System.Drawing.Color.Red;
                                }
                                TransactionList.Where(x => x.UPLOADID == Convert.ToInt32(gvUploadData.DataKeys[r.RowIndex].Values[0])).FirstOrDefault().FROMHOST = DateTime.Now;
                                dm.updateUpload(TransactionList.Where(x => x.UPLOADID == Convert.ToInt32(gvUploadData.DataKeys[r.RowIndex].Values[0])).FirstOrDefault());

                            }


                        }

                    }
                    Session["UPLOAD"] = TransactionList;
                    gvUploadData.DataSource = Session["UPLOAD"];
                    gvUploadData.DataBind();
                    if (TransactionList.Where(x => x.SUCCESSFUL == true).Count() >= 3)
                    {
                        btnpost.Text = "Print";
                        tbResponse.Text = "TRANSACTION POSTED SUCCESSFULY ";
                        tbResponse.ForeColor = System.Drawing.Color.Green;
                        var payment = dm.getURAPaymentPRN(TransactionList.FirstOrDefault().PRN);
                        if (payment != null)
                        {
                            payment.BANK_STATUS = "C";
                            payment.UTILITY_STATUS = "T";
                            payment.IS_CREDITED = true;
                            dm.updateURAPayment(payment);
                        }

                    }
                    else
                    {
                        btnpost.Text = "Post";
                        tbResponse.Text = "TRANSACTION NOT/PARTIALLY POSTED";
                        tbResponse.ForeColor = System.Drawing.Color.Red;
                    }
                    mBase.ShowMsgBox(Page, tbResponse.Text, "U-Collection", MsgBoxType.Info);
                }
                else if (btnpost.Text == "Print")
                {
                    var payment = dm.getURAPaymentPRN((Session["UPLOAD"] as List<UPLOADDATA>).FirstOrDefault().PRN);
                    if (payment != null)
                    {

                        if (!payment.CREDIT_NOTIFIED)
                        {
                            try
                            {

                                var uraResp = ura.NotifyURAPayment(
                                                                    payment.PRN, payment.CUSTOMER_REF, payment.AMOUNT_PAID.ToString("0"),
                                                                    payment.PAY_DATE, payment.VALUE_DATE, payment.PAY_OPTION == "CLEARING" ? "R" : "C",
                                                                    payment.ROUTENUMBER, payment.BANK_REFERENCE, payment.CHEQUENO
                                                                    );

                                if (uraResp != null)
                                {
                                    var respTrimed = uraResp.ToString().Replace("<ResponseCode>", "").Replace("</ResponseCode>", "");
                                    if (respTrimed.ToUpper().Trim().Contains("SUCCESS") || respTrimed.ToUpper().Trim().Contains("THIS PRN HAS ALREADY BEEN PROCESSED"))
                                    {
                                        payment.BANK_STATUS = "C";
                                        payment.UTILITY_STATUS = "T";
                                        payment.IS_CREDITED = true;
                                        payment.CREDIT_NOTIFIED = true;
                                        payment.STATUS = "C";


                                    }
                                    payment.STATUSDESC = respTrimed;
                                    tbResponse.Text = respTrimed;
                                    tbResponse.ForeColor = System.Drawing.Color.Green;
                                    mBase.ShowMsgBox(Page, tbResponse.Text, "U-Collection", MsgBoxType.Info);
                                }


                            }
                            catch (Exception ex)
                            {
                                tbResponse.Text = string.Format("An error {{0}} occured while Notifying transaction. Please contact System Admin", ex.Message ?? "");
                                tbResponse.ForeColor = System.Drawing.Color.Red;
                                string fx, caller;
                                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                                mBase.LogError(ex.Message, fx, caller);
                                mBase.ShowMsgBox(Page, tbResponse.Text, "U-Collection", MsgBoxType.Error);
                            }

                            dm.updateURAPayment(payment);
                        }
                        else
                        {
                            tbResponse.Text = payment.STATUSDESC;
                            tbResponse.ForeColor = System.Drawing.Color.Green;
                            mBase.ShowMsgBox(Page, tbResponse.Text, "U-Collection", MsgBoxType.Info);
                        }

                        ReportEngine rp = new ReportEngine();
                        var rPath = rp.ExportReport(payment.PRN, "URA_RECEIPTS.rpt", dm.Reciepts(payment.BANK_REFERENCE, payment.PRN, 1));
                        if (!string.IsNullOrEmpty(rPath))
                        {
                            mBase.Redirect(rPath, "_blank", "");
                        }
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
    }
}