using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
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
    public partial class uraPayments : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();
        private URAInterface ura = new URAInterface();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["TellerContract"] = dm.getTellerLimits(mSession.UserId);
                Session["URAContract"] = dm.getContractsByCompany("URA");
                Session["UploadParameter"] = dm.getUploadparamByBranch(mSession.UserBranchId);

                var l = (from p in dm.getCurrencys() select new ItemList { Text = p.ISOCODE, Value = p.UPLOADCODE.ToString() }).ToList();
                dm.LoadLisItems(ddlDebitCurrency, l, true);
                dm.LoadLisItems(ddlCreditCurrency, l);


                l = (from p in dm.getBranchsBank() select new ItemList { Text = p.SOLID, Value = p.SOLID.ToString() }).ToList();
                dm.LoadLisItems(ddlDebitBranch, l, true);
                dm.LoadLisItems(ddlCreditBranch, l);
                dm.LoadLisItems(ddlComBranch, l);

                l = (from p in dm.getBanks() select new ItemList { Text = p.BANKNAME, Value = p.BANKCODE.ToString() }).ToList();
                dm.LoadLisItems(ddlDestBank, l, true);
                dm.LoadLisItems(ddlnotifyDestBank, l);
                dm.LoadLisItems(ddlrctDestBank, l);

                l = (from p in Common.Instrument().Where(x => x.Description == "1") select new ItemList { Text = p.Text, Value = p.Value.ToString() }).ToList();
                dm.LoadLisItems(rbnPayType, l);
                resetURA();
                resetFilter();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            resetFilter();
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
                new SearchParam { Column = "MAKER", Operand = "=", Value = mSession.UserId },
                new SearchParam { Column = "PAY_DATE", Operand = ">=", Value = fromDate  },
                new SearchParam { Column = "PAY_DATE", Operand = "<=", Value =  toDate},
                new SearchParam { Column = "AMOUNT_PAID", Operand = ">=", Value = fromAmount },
                new SearchParam { Column = "AMOUNT_PAID", Operand = "<=", Value = toAmount }
            };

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

                if (fromDB || Session["Branchs"] == null)
                {
                    Session["Transactions"] = dm.getURAPaymentSearch(Criteria());
                }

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

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                resetURA();
                if (!string.IsNullOrEmpty(tbSearchPRN.Text.Trim()))
                {

                    var payment = dm.getURAPaymentPRN(tbSearchPRN.Text.Trim());
                    if (payment != null)
                    {

                        if (payment.STATUS == "C")
                        {
                            var upload = dm.postURA(payment.BANK_REFERENCE, payment.PRN, mSession.UserId);
                            if (upload != null)
                            {
                                mvPaymentDetails.SetActiveView(vPost);
                                Session["UPLOAD"] = upload.OrderBy(x => x.SERIAL_N0).ToList();
                                gvUploadData.DataSource = Session["UPLOAD"];
                                gvUploadData.DataBind();
                                if ((Session["UPLOAD"] as List<UPLOADDATA>).Where(x => x.SUCCESSFUL == true).Count() >= 3)
                                {
                                    btnpost.Text = "Print";
                                    tbResponse.Text = "TRANSACTION ALREADY POSTED";
                                    tbResponse.ForeColor = System.Drawing.Color.Green;

                                    mBase.ShowMsgBox(Page, "TRANSACTION ALREADY POSTED", "U-Collection", MsgBoxType.Alert);
                                }
                                else
                                {
                                    btnpost.Text = "Post";
                                    tbResponse.Text = "TRANSACTION NOT/PARTIALLY POSTED";
                                    tbResponse.ForeColor = System.Drawing.Color.Red;
                                    mBase.ShowMsgBox(Page, "TRANSACTION NOT/PARTIALLY POSTED", "U-Collection", MsgBoxType.Error);
                                }
                            }
                        }
                        else
                        {
                            AppObject(payment);
                            mvPaymentDetails.SetActiveView(vDetails);
                            mBase.ShowMsgBox(Page, "TRANSACTION NOT POSTED", "U-Collection", MsgBoxType.Error);
                        }

                    }
                    else
                    {
                        var prn = ura.PullRegistrationDetails(tbSearchPRN.Text.Trim());
                        if (prn != null)
                        {
                            tbPRN.Text = prn.Prn;
                            tbName.Text = prn.TaxpayerName;
                            tbTIN.Text = prn.Tin;
                            tbAmountDue.Text = prn.Amount;
                            tbRegdate.Text = prn.PaymentRegDt;
                            tbExpiredate.Text = prn.ExpiryDt;
                            tbStatus.Text = prn.StatusCode;
                            tbStatusDesc.Text = prn.StatusDesc;
                            tbStatus.BackColor = prn.StatusCode == "A" ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                            tbStatusDesc.BackColor = prn.StatusCode == "A" ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                            rbnPayType.Enabled = prn.StatusCode == "A" ? true : false;
                            btnSubmit.Enabled = prn.StatusCode == "A" ? true : false;
                            mBase.ShowMsgBox(Page, prn.StatusDesc, "U-Collection", prn.StatusCode == "A" ? MsgBoxType.Info : MsgBoxType.Error);
                        }

                        mvPaymentDetails.SetActiveView(vDetails);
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


        void resetFilter()
        {
            tbfilterfromDate.Text = dm.getValueDate(0).ToString("dd MMM yyyy");
            tbfiltertoDate.Text = dm.getValueDate(0).ToString("dd MMM yyyy");
            tbfilterPRN.Text = "";
            tbfilterReference.Text = "";
            tbfilterfromAmount.Text = "0";
            tbfiltertoAmount.Text = "10000000";
        }

        void resetURA()
        {

            tbPRN.Text = "";
            tbName.Text = "";
            tbTIN.Text = "";
            tbAmountDue.Text = "";
            tbRegdate.Text = "";
            tbExpiredate.Text = "";
            tbStatus.Text = "";
            tbStatusDesc.Text = "";

            tbPRN.Enabled = false;
            tbName.Enabled = false;
            tbTIN.Enabled = false;
            tbAmountDue.Enabled = false;
            tbRegdate.Enabled = false;
            tbExpiredate.Enabled = false;
            tbStatus.Enabled = false;
            tbStatusDesc.Enabled = false;
            rbnPayType.Enabled = false;
            ddlDestBranch.DataSource = new List<ItemList>();
            ddlDestBranch.DataBind();
            hfpaymentId.Value = "";
            resetControls();
            var r = (from p in Common.Instrument().Where(x => x.Description == "1") select new ItemList { Text = p.Text, Value = p.Value.ToString() }).ToList();
            dm.LoadLisItems(rbnPayType, r);
        }
        void resetControls()
        {
            tbCheque.Text = "";
            tbValueDate.Text = "";
            ddlDestBank.SelectedIndex = 0;
            ddlDestBranch.DataSource = new List<ItemList>();
            ddlDestBranch.DataBind();
            tbDebitAccount.Text = "";
            ddlDebitBranch.SelectedIndex = 0;
            tbDebitRate.Text = "";
            tbDebitAmount.Text = "";
            tbCreditAccount.Text = "";
            ddlCreditBranch.SelectedIndex = 0;
            tbCreditRate.Text = "";
            tbCreditAmount.Text = "";
            tbComAccount.Text = "";
            ddlComBranch.SelectedIndex = 0;
            tbComAmount.Text = "";
            chkComWaived.Checked = false;
            tbExciseDuty.Text = "";
            tbCheque.Enabled = false;
            tbValueDate.Enabled = false;
            ddlDestBank.Enabled = false;
            ddlDestBranch.Enabled = false;
            ddlCreditCurrency.Enabled = false;
            ddlDebitCurrency.Enabled = false;
            tbDebitAccount.Enabled = false;
            ddlDebitBranch.Enabled = false;
            tbDebitRate.Enabled = false;
            tbDebitAmount.Enabled = false;
            tbCreditAccount.Enabled = false;
            ddlCreditBranch.Enabled = false;
            tbCreditRate.Enabled = false;
            tbCreditAmount.Enabled = false;
            tbComAccount.Enabled = false;
            ddlComBranch.Enabled = false;
            tbComAmount.Enabled = false;
            chkComWaived.Enabled = false;
            tbExciseDuty.Enabled = false;


        }


        void AppObject(URAPAYMENTS o)
        {
            try
            {

                tbAmountDue.Text = ((decimal)o.AMOUNT_DUE).ToString("#,##0.00");
                tbAmountAPaid.Text = ((decimal)o.AMOUNT_PAID).ToString("#,##0.00");
                tbCheque.Text = o.CHEQUENO;

                tbCreditAccount.Text = o.CREDIT_ACC;
                tbCreditAmount.Text = (Convert.ToDecimal(o.CREDIT_AMOUNT)).ToString("#,##0.00");
                ddlCreditBranch.SelectedValue = o.CREDIT_BR;
                ddlCreditCurrency.SelectedValue = o.CREDIT_CUR;
                tbCreditRate.Text = o.CREDIT_RT.ToString();
                tbName.Text = o.CUSTOMER_NAME;
                tbDebitAccount.Text = o.DEBIT_ACC;
                tbDebitAmount.Text = (Convert.ToDecimal(o.DEBIT_AMOUNT)).ToString("#,##0.00");
                ddlDebitBranch.SelectedValue = o.DEBIT_BR;
                ddlDebitCurrency.SelectedValue = o.DEBIT_CUR;
                tbDebitRate.Text = o.DEBIT_RT.ToString();
                tbExpiredate.Text = ((DateTime)o.EXPIRE_DATE).ToString("dd MMM yyyy");
                tbTIN.Text = o.CUSTOMER_REF;

                var prn = ura.PullRegistrationDetails(tbSearchPRN.Text.Trim());
                if (prn != null)
                {
                    tbPRN.Text = prn.Prn;
                    tbName.Text = prn.TaxpayerName;
                    tbTIN.Text = prn.Tin;
                    tbAmountDue.Text = prn.Amount;
                    tbRegdate.Text = prn.PaymentRegDt;
                    tbExpiredate.Text = prn.ExpiryDt;
                    tbStatus.Text = prn.StatusCode;
                    tbStatusDesc.Text = prn.StatusDesc;
                    tbStatus.BackColor = prn.StatusCode == "A" ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                    tbStatusDesc.BackColor = prn.StatusCode == "A" ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                    btnSubmit.Enabled = prn.StatusCode == "A" ? true : false;
                }
                var r = (from p in Common.Instrument().Where(x => x.Description == "1") select new ItemList { Text = p.Text, Value = p.Value.ToString() }).ToList();
                dm.LoadLisItems(rbnPayType, r);
                if (rbnPayType.Items.FindByValue(o.PAY_OPTION) != null)
                {
                    rbnPayType.SelectedValue = o.PAY_OPTION;
                }
                else
                {
                    r = (from p in Common.Instrument().Where(x => x.Description == "2") select new ItemList { Text = p.Text, Value = p.Value.ToString() }).ToList();
                    dm.LoadLisItems(rbnPayType, r);
                    rbnPayType.SelectedValue = o.PAY_OPTION;
                }

                tbComAccount.Text = o.COMM_ACCOUNT;
                tbComAmount.Text = ((decimal)o.COMM_AMOUNT).ToString("#,##0.00");
                tbExciseDuty.Text = ((decimal)o.TAX_AMOUNT).ToString("#,##0.00");
                tbExciseDutyAccount.Text = o.TAX_ACCOUNT;
                ddlComBranch.SelectedValue = o.COMM_BR;
                hfpaymentId.Value = o.PAYMENTID.ToString();
                tbValueDate.Text = ((DateTime)o.VALUE_DATE).ToString("dd MMM yyyy");

                ddlDestBank.SelectedValue = o.CHQ_BANK;
                var i = (from p in dm.getBranchsByBankCode(o.CHQ_BANK) select new ItemList { Text = p.BRANCHNAME, Value = p.BOUCODE.Trim() }).ToList();
                dm.LoadLisItems(ddlDestBranch, i, true);

                ddlDestBranch.SelectedValue = o.CHQ_BRANCH;
                chkComWaived.Checked = o.CHARGED;

            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
                mBase.ShowMsgBox(Page, "An error occured: " + ex.Message, "U-Collection", MsgBoxType.Error);
            }
        }

        protected URAPAYMENTS DBObject()
        {
            return new URAPAYMENTS
            {
                //PRN DETAILS
                PRN = tbPRN.Text.Trim(),
                PHONE = "",
                CUSTOMER_NAME = tbName.Text.Trim(),
                CUSTOMER_REF = tbTIN.Text.Trim(),
                AMOUNT_DUE = Convert.ToDecimal(tbAmountDue.Text.Trim()),
                AMOUNT_PAID = Convert.ToDecimal(tbAmountAPaid.Text.Trim()),
                PRDATE = Convert.ToDateTime(tbRegdate.Text.Trim()),
                EXPIRE_DATE = Convert.ToDateTime(tbExpiredate.Text.Trim()),
                //VALUE DATE
                PAY_DATE = Convert.ToDateTime(dm.getConfig("CURRENT_DATE").SYSCONFIGVALUE ?? DateTime.Today.ToString()),
                VALUE_DATE = Convert.ToDateTime(tbValueDate.Text.Trim()),

                //CREDIT LEG
                CREDIT_ACC = tbCreditAccount.Text.Trim(),
                CREDIT_AMOUNT = Convert.ToDecimal(tbCreditAmount.Text.Trim()),
                CREDIT_BR = ddlCreditBranch.SelectedValue,
                CREDIT_CUR = ddlCreditCurrency.SelectedValue,
                CREDIT_RT = Convert.ToDecimal(tbCreditRate.Text.Trim()),


                //DEBIT LEG
                DEBIT_ACC = tbDebitAccount.Text.Trim(),
                DEBIT_AMOUNT = Convert.ToDecimal(tbDebitAmount.Text.Trim()),
                DEBIT_BR = ddlDebitBranch.SelectedValue,
                DEBIT_CUR = ddlDebitCurrency.SelectedValue,
                DEBIT_RT = Convert.ToDecimal(tbDebitRate.Text.Trim()),

                CUSTOMER_TYPE = "BRANCH",
                PAY_OPTION = rbnPayType.SelectedValue,

                PROC_CODE = "50",
                OFFLINE = false,
                VERIFIED = true,
                IS_CREDITED = false,
                IS_DEBITED = false,
                DEBIT_NOTIFIED = false,
                CREDIT_NOTIFIED = false,
                AUTHORISED = false,
                BANK_STATUS = "R",
                UTILITY_STATUS = "A",

                CHEQUENO = tbCheque.Text.Trim(),
                CHQ_BANK = ddlDestBank.SelectedValue,
                CHQ_BRANCH = ddlDestBranch.SelectedValue,
                FLAGED = false,
                DISHONOURED = false,
                CHARGED = chkComWaived.Checked,

                STATUS = tbStatus.Text.Trim(),
                STATUSDESC = tbStatusDesc.Text.Trim(),

                MAKER = mSession.UserId,

                COMM_ACCOUNT = tbComAccount.Text.Trim(),
                COMM_AMOUNT = Convert.ToDecimal(tbComAmount.Text.Trim()),
                COMM_BR = ddlComBranch.SelectedValue,

                TAX_AMOUNT = Convert.ToDecimal(tbExciseDuty.Text.Trim()),
                TAX_ACCOUNT = tbExciseDutyAccount.Text.Trim(),
                PAYMENTCODE = "",
                BRANCHID = mSession.UserBranchId,
                BANK_REFERENCE = dm.getReference((int)eThirdParty.URA) ?? "MANN" + DateTime.Now.ToString("yyyyMMddhhmmss"),
                ROUTENUMBER = mSession.UserBankCode + "" + mSession.ClearingCode
            };
        }



        protected void rbnPayType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                resetControls();
                if (ddlCreditCurrency.Items.Count > 1)
                {
                    ddlCreditCurrency.SelectedIndex = 1;
                    ddlDebitCurrency.SelectedIndex = 1;
                    var debit = (Session["TellerContract"] as List<TELLERLIMITS>).Where(x => x.CURRENCY.ISOCODE == ddlCreditCurrency.SelectedValue.ToString()).FirstOrDefault();
                    var contract = (Session["URAContract"] as List<CONTRACT>).Where(x => x.CURRENCY.ISOCODE == ddlCreditCurrency.SelectedValue.ToString()).FirstOrDefault();
                    var uploadParam = (Session["UploadParameter"] as List<UPLOADPARAM>).Where(x => x.CURRENCY.ISOCODE == ddlCreditCurrency.SelectedValue.ToString()).FirstOrDefault();
                    var cur = dm.getCurrencyByCode(ddlCreditCurrency.SelectedValue.ToString());
                    decimal Principle = 0;
                    decimal.TryParse(tbAmountDue.Text, out Principle);

                    switch (rbnPayType.SelectedValue)
                    {
                        case "CASH":
                            tbDebitAccount.Text = debit.ACCOUNT;
                            ddlDebitBranch.SelectedValue = mSession.SOLID;
                            tbDebitRate.Text = cur.EXCHANGERATE.ToString("#,##0.00");
                            tbDebitAmount.Text = (cur.EXCHANGERATE * Principle).ToString("#,##0.00");
                            chkComWaived.Checked = false;
                            tbCreditAccount.Text = contract.CASH_ACCOUNT;
                            ddlCreditBranch.SelectedValue = contract.SOLID.Trim();
                            tbCreditRate.Text = cur.EXCHANGERATE.ToString("#,##0.00");
                            tbCreditAmount.Text = (cur.EXCHANGERATE * Principle).ToString("#,##0.00");
                            tbValueDate.Text = dm.getValueDate(0).ToString("dd MMM yyyy");
                            ddlDestBank.SelectedValue = mSession.UserBankCode;
                            var c = (from p in dm.getBranchsByBankCode(mSession.UserBankCode) select new ItemList { Text = p.BRANCHNAME, Value = p.BOUCODE.Trim() }).ToList();
                            dm.LoadLisItems(ddlDestBranch, c, true);
                            ddlDestBranch.SelectedValue = mSession.ClearingCode;
                            break;
                        case "EFT":
                            tbDebitAccount.Text = contract.EFT_ACCOUNT_OFFSET;
                            ddlDebitBranch.SelectedValue = contract.SOLID;
                            tbDebitRate.Text = cur.EXCHANGERATE.ToString("#,##0.00");
                            tbDebitAmount.Text = (cur.EXCHANGERATE * Principle).ToString("#,##0.00");
                            chkComWaived.Checked = true;
                            tbCreditAccount.Text = contract.CASH_ACCOUNT;
                            ddlCreditBranch.SelectedValue = contract.SOLID.Trim();
                            tbCreditRate.Text = cur.EXCHANGERATE.ToString("#,##0.00");
                            tbCreditAmount.Text = (cur.EXCHANGERATE * Principle).ToString("#,##0.00");
                            tbValueDate.Text = dm.getValueDate(0).ToString("dd MMM yyyy");
                            ddlDestBank.SelectedValue = mSession.UserBankCode;
                            var ef = (from p in dm.getBranchsByBankCode(mSession.UserBankCode) select new ItemList { Text = p.BRANCHNAME, Value = p.BOUCODE.Trim() }).ToList();
                            dm.LoadLisItems(ddlDestBranch, ef, true);
                            ddlDestBranch.SelectedValue = mSession.ClearingCode;
                            break;
                        case "RTGS":
                            tbDebitAccount.Text = contract.RTGS_ACCOUNT_OFFSET;
                            ddlDebitBranch.SelectedValue = contract.SOLID;
                            tbDebitRate.Text = cur.EXCHANGERATE.ToString("#,##0.00");
                            tbDebitAmount.Text = (cur.EXCHANGERATE * Principle).ToString("#,##0.00");
                            chkComWaived.Checked = true;
                            tbCreditAccount.Text = contract.CASH_ACCOUNT;
                            ddlCreditBranch.SelectedValue = contract.SOLID.Trim();
                            tbCreditRate.Text = cur.EXCHANGERATE.ToString("#,##0.00");
                            tbCreditAmount.Text = (cur.EXCHANGERATE * Principle).ToString("#,##0.00");
                            tbValueDate.Text = dm.getValueDate(0).ToString("dd MMM yyyy");
                            ddlDestBank.SelectedValue = mSession.UserBankCode;
                            var rt = (from p in dm.getBranchsByBankCode(mSession.UserBankCode) select new ItemList { Text = p.BRANCHNAME, Value = p.BOUCODE.Trim() }).ToList();
                            dm.LoadLisItems(ddlDestBranch, rt, true);
                            ddlDestBranch.SelectedValue = mSession.ClearingCode;
                            break;
                        case "CHEQUE":
                            var l3 = (from p in Common.Instrument().Where(x => x.Description == "2") select new ItemList { Text = p.Text, Value = p.Value.ToString() }).ToList();
                            dm.LoadLisItems(rbnPayType, l3);
                            chkComWaived.Checked = false;

                            break;
                        case "OTHERS":
                            var r = (from p in Common.Instrument().Where(x => x.Description == "1") select new ItemList { Text = p.Text, Value = p.Value.ToString() }).ToList();
                            dm.LoadLisItems(rbnPayType, r);
                            chkComWaived.Checked = false;
                            break;
                        case "TRANSFER":
                            tbDebitAccount.Enabled = true;
                            ddlDebitBranch.Enabled = true;
                            chkComWaived.Checked = false;
                            tbDebitRate.Text = cur.EXCHANGERATE.ToString("#,##0.00");
                            tbDebitAmount.Text = (cur.EXCHANGERATE * Principle).ToString("#,##0.00");
                            tbCreditAccount.Text = contract.CASH_ACCOUNT;
                            ddlCreditBranch.SelectedValue = contract.SOLID.Trim();
                            tbCreditRate.Text = cur.EXCHANGERATE.ToString("#,##0.00");
                            tbCreditAmount.Text = (cur.EXCHANGERATE * Principle).ToString("#,##0.00");
                            tbValueDate.Text = dm.getValueDate(0).ToString("dd MMM yyyy");
                            ddlDestBank.SelectedValue = mSession.UserBankCode;
                            var t = (from p in dm.getBranchsByBankCode(mSession.UserBankCode) select new ItemList { Text = p.BRANCHNAME, Value = p.BOUCODE.Trim() }).ToList();
                            dm.LoadLisItems(ddlDestBranch, t, true);
                            ddlDestBranch.SelectedValue = mSession.ClearingCode;
                            break;
                        case "INHOUSE":
                            tbDebitAccount.Text = contract.CHEQUE_INHOUSE_OFFSET;
                            ddlDebitBranch.SelectedValue = contract.SOLID;
                            tbDebitRate.Text = cur.EXCHANGERATE.ToString("#,##0.00");
                            tbDebitAmount.Text = (cur.EXCHANGERATE * Principle).ToString("#,##0.00");
                            chkComWaived.Checked = true;
                            tbCreditAccount.Text = contract.CASH_ACCOUNT;
                            ddlCreditBranch.SelectedValue = contract.SOLID.Trim();
                            tbCreditRate.Text = cur.EXCHANGERATE.ToString("#,##0.00");
                            tbCreditAmount.Text = (cur.EXCHANGERATE * Principle).ToString("#,##0.00");
                            tbValueDate.Text = dm.getValueDate(0).ToString("dd MMM yyyy");
                            ddlDestBank.SelectedValue = mSession.UserBankCode;
                            var i = (from p in dm.getBranchsByBankCode(mSession.UserBankCode) select new ItemList { Text = p.BRANCHNAME, Value = p.BOUCODE.Trim() }).ToList();
                            dm.LoadLisItems(ddlDestBranch, i, true);
                            ddlDestBranch.SelectedValue = mSession.ClearingCode;
                            tbCheque.Enabled = true;
                            break;
                        case "CLEARING":
                            tbDebitAccount.Text = contract.CHEQUE_CLEARING_OFFSET;
                            ddlDebitBranch.SelectedValue = contract.SOLID;
                            tbDebitRate.Text = cur.EXCHANGERATE.ToString("#,##0.00");
                            tbDebitAmount.Text = (cur.EXCHANGERATE * Principle).ToString("#,##0.00");
                            //chkComWaived.Checked = true;
                            tbCreditAccount.Text = contract.CHEQUE_ACCOUNT;
                            ddlCreditBranch.SelectedValue = contract.SOLID.Trim();
                            tbCreditRate.Text = cur.EXCHANGERATE.ToString("#,##0.00");
                            tbCreditAmount.Text = (cur.EXCHANGERATE * Principle).ToString("#,##0.00");
                            tbValueDate.Text = dm.getValueDate(1).ToString("dd MMM yyyy");
                            tbCheque.Enabled = true;
                            ddlDestBank.Enabled = true;
                            ddlDestBranch.Enabled = true;
                            ddlDestBranch.DataSource = new List<ItemList>();
                            ddlDestBranch.DataBind();
                            break;
                    }
                    tbComAccount.Text = uploadParam.COMM_ACCOUNT_URA;

                    ddlComBranch.SelectedValue = uploadParam.SOLID;
                    tbComAmount.Text = contract.COMMISSION.ToString("#,##0.00");
                    tbExciseDuty.Text = (contract.COMMISSION * (contract.EXCISE_DUTY / 100)).ToString("#,##0.00");
                    tbExciseDutyAccount.Text = contract.EXCISE_DUTY_ACCOUNT;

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

        protected void chkComWaived_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            resetURA();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                int id = 0;
                int.TryParse(hfpaymentId.Value, out id);
                URAPAYMENTS payment  = dm.getURAPaymentPRN(tbPRN.Text.Trim());
                if (payment == null ) 
                { 
                    payment = DBObject();
                    dm.addURAPayment(payment);
                }

                if (payment != null)
                {
                    switch (payment.PAY_OPTION)
                    {
                        case "CASH":
                            var error = dm.checkTellerLimit(mSession.UserId, payment.AMOUNT_PAID, ddlCreditCurrency.SelectedValue);
                            if (error == "OK")
                            { 
                                var upload = dm.postURA(payment.BANK_REFERENCE, payment.PRN, mSession.UserId);
                                if (upload != null)
                                {
                                    mvPaymentDetails.SetActiveView(vPost);
                                    Session["UPLOAD"] = upload.OrderBy(x => x.SERIAL_N0).ToList();
                                    gvUploadData.DataSource = Session["UPLOAD"];
                                    gvUploadData.DataBind();
                                }
                            }
                            else
                            {
                                mBase.ShowMsgBox(Page, error, "U-Collection", MsgBoxType.Info); 
                                resetURA();
                                mvPaymentDetails.ActiveViewIndex = -1;
                            } 
                            break;
                        case "EFT": 
                        case "RTGS": 
                        case "TRANSFER": 
                        case "INHOUSE": 
                        case "CLEARING":
                            mBase.ShowMsgBox(Page, "TRANSACTION HAS BEEN QUEUED FOR AUTHORIZATION", "U-Collection", MsgBoxType.Info);
                            resetURA();
                            mvPaymentDetails.ActiveViewIndex = -1;
                            break;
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

        protected void ddlDestBank_SelectedIndexChanged(object sender, EventArgs e)
        {
            var l = (from p in dm.getBranchsByBankCode(ddlDestBank.SelectedValue) select new ItemList { Text = p.BRANCHNAME, Value = p.BOUCODE.ToString() }).ToList();
            dm.LoadLisItems(ddlDestBranch, l, true);
        }

        protected void ddlnotifyDestBank_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnNotify_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnpost.Text == "Notify")
                {
                    var payment = (Session["PAYMENT"] as URAPAYMENTS);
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
                                }


                            }
                            catch (Exception ex)
                            {
                                tbResponse.Text = string.Format("An error {{0}} occured while Notifying transaction. Please contact System Admin", ex.Message ?? "");
                                tbResponse.ForeColor = System.Drawing.Color.Red;
                                string fx, caller;
                                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                                mBase.LogError(ex.Message, fx, caller);
                                mBase.ShowMsgBox(Page, "An error occured: " + ex.Message, "U-Collection", MsgBoxType.Error);

                            }

                            dm.updateURAPayment(payment);
                        }
                        else
                        {
                            tbResponse.Text = payment.STATUSDESC;
                            tbResponse.ForeColor = System.Drawing.Color.Green;

                        }
                        mBase.ShowMsgBox(Page, tbResponse.Text, "U-Collection", MsgBoxType.Info);
                    }

                }
                ReportEngine rp = new ReportEngine();
                var p = (Session["PAYMENT"] as URAPAYMENTS);
                var rPath = rp.ExportReport(p.PRN, "URA_RECEIPTS.rpt", dm.Reciepts(p.BANK_REFERENCE, p.PRN, 1));
                if (!string.IsNullOrEmpty(rPath))
                {
                    mBase.Redirect(rPath, "_blank", "");
                    resetURA();
                    mvPaymentDetails.ActiveViewIndex = -1;
                    mvURApayments.SetActiveView(vNewPayment);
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

        protected void ddlrctDestBank_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                var payment = (Session["PAYMENT"] as URAPAYMENTS);
                if (payment != null)
                {
                    ReportEngine rp = new ReportEngine();
                    var rPath = rp.ExportReport(payment.PRN, "URA_RECEIPTS.rpt", dm.Reciepts(payment.BANK_REFERENCE, payment.PRN, 1));
                    if (!string.IsNullOrEmpty(rPath))
                    {
                        mBase.Redirect(rPath, "_blank", "");
                        resetURA();
                        mvPaymentDetails.ActiveViewIndex = -1;
                        mvURApayments.SetActiveView(vNewPayment);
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


                        if (((GridView)e.CommandSource).Rows[rowId].Cells[3].Text == "C")
                        {
                            resetStatusPanel();
                            var p = (Session["PAYMENT"] as URAPAYMENTS);
                            tbrctPRN.Text = p.PRN;
                            tbrctName.Text = p.CUSTOMER_NAME;
                            tbrctTIN.Text = p.CUSTOMER_REF;
                            tbrctAmountDue.Text = ((decimal)p.AMOUNT_DUE).ToString("#,##0.00");
                            tbrctAmountPaid.Text = ((decimal)p.AMOUNT_PAID).ToString("#,##0.00");
                            tbrctRegDate.Text = ((DateTime)p.PRDATE).ToString("dd MMM yyyy");
                            tbrctExpireDate.Text = ((DateTime)p.EXPIRE_DATE).ToString("dd MMM yyyy");
                            tbrctStatus.Text = p.STATUS;
                            tbrctCheque.Text = p.CHEQUENO;
                            tbrctValueDate.Text = ((DateTime)p.VALUE_DATE).ToString("dd MMM yyyy");
                            ddlrctDestBank.SelectedValue = p.CHQ_BANK;

                            var i = (from x in dm.getBranchsByBankCode(p.CHQ_BANK) select new ItemList { Text = x.BRANCHNAME, Value = x.BOUCODE.Trim() }).ToList();
                            dm.LoadLisItems(ddlrctDestBranch, i, true);
                            ddlrctDestBranch.SelectedValue = p.CHQ_BRANCH;

                            tbrctPayDate.Text = ((DateTime)p.PAY_DATE).ToString("dd MMM yyyy");
                            tbrctBankRef.Text = p.BANK_REFERENCE;
                            tbrctStatus.BackColor = p.STATUS == "A" ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                            mvURApayments.SetActiveView(vprintReciept);
                        }
                        else
                        {
                            resetStatusPanel();
                            Session["PAYMENT"] = dm.getURAPaymentId(paymentId);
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
                            tbStatusURA.Text = q.STATUSDESC;
                            tbStatusURA.BackColor = q.STATUS == "A" ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                            tbnotifyStatus.BackColor = q.STATUS == "A" ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                            btnNotify.Text = q.STATUS == "A" ? "Notify" : "Print";
                            mvURApayments.SetActiveView(vRenotify);
                        }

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

        protected void ddlDebitCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlCreditCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public void ValidateCheque(object source, ServerValidateEventArgs args)
        {
            if (rbnPayType.SelectedValue == "INHOUSE" || rbnPayType.SelectedValue == "CLEARING")
            {
                if (args.Value.Trim().Length == 6 && Regex.IsMatch(args.Value.Trim(), "^[0-9]*$"))
                    args.IsValid = true;
                else
                    args.IsValid = false;
            }
            else
                args.IsValid = true;

            if (!args.IsValid)
            {
                mBase.ShowMsgBox(Page, "Invalid Cheque number", "U-Collection", MsgBoxType.Error);
            }

        }

        protected void gvUploadData_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {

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
                            resetURA();
                            mvPaymentDetails.ActiveViewIndex = -1;
                            mvURApayments.SetActiveView(vNewPayment);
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

        protected void btnPrintReciept_Click(object sender, EventArgs e)
        {

        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            try
            {

                resetURA();
                mvPaymentDetails.ActiveViewIndex = -1;
                mvURApayments.SetActiveView(vNewPayment);
            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
                mBase.ShowMsgBox(Page, "An error occured: " + ex.Message, "U-Collection", MsgBoxType.Error);
            }
        }

        protected void gvTransactions_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    if (e.Row.Cells[3].Text == "C")
                    {
                        ((System.Web.UI.WebControls.LinkButton)e.Row.Cells[0].Controls[0]).Text = "Print";
                        e.Row.ForeColor = System.Drawing.Color.Black;
                        e.Row.BackColor = System.Drawing.Color.LightGreen;
                    }
                    else
                    {
                        ((System.Web.UI.WebControls.LinkButton)e.Row.Cells[0].Controls[0]).Text = "Notify";
                        e.Row.ForeColor = System.Drawing.Color.Black;
                        e.Row.BackColor = System.Drawing.Color.LightCyan;
                    }
                }



            }
            catch (Exception ex) { }
        }


    }
}