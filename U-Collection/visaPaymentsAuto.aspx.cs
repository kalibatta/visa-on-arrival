using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.ThirdParties;
using U_Collection.BusinessLogicLayer.Util;
using U_Collection.DataAccessLayer.Models;
using U_Collection.URAGateway;
using U_Collection.URAPRNGenerator;
using iText = iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.ServiceModel;

namespace U_Collection
{
    public partial class visaPaymentsAuto : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();
        private PassportReaderService.PassportReaderServiceClient passportReaderService;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.IsPostBack)
                return;
            mBase.LogAudit(this.Page, "Accessed Page: " + this.Request.RawUrl, mSession.UserId, eStatus.CREATED);
            this.Session["ImigrationContract"] = (object)this.dm.getUtilityByName("IMIGRATION");
            this.Session["Charges"] = (object)this.dm.getParameterKey("VISA_CHARGES_URA").ITEMVALUE;
            this.Session["EXCISE_DUTY"] = (object)this.dm.getParameterKey("EXCISE_DUTY").ITEMVALUE;


            this.dm.LoadLisItems(this.ddlDcicPaymentType, this.dm.getUraPaymentTypes().Select<URAPAYMENTTYPES, ItemList>((Func<URAPAYMENTTYPES, ItemList>)(p => new ItemList()
            {
                Text = p.PMT_MDA_CATEGORY_NAME,
                Value = p.URAPAYMENTTYPEID.ToString()
            })).ToList<ItemList>(), true);

            this.dm.LoadLisItems(this.ddlDcicEntryPoint, this.dm.getDcicEntryPoints(mSession.UserBranchId).Select<DCICENTRYPOINTS, ItemList>((Func<DCICENTRYPOINTS, ItemList>)(p => new ItemList()
            {
                Text = p.ENTRYPOINTNAME,
                Value = p.DCICENTRYPOINTID.ToString()
            })).ToList<ItemList>(), true);

            this.dm.LoadLisItems(ddlDcicPassportCountry, dm.getUraCountry().Select(x => new ItemList { Text = x.NAME, Value = x.CODE }).ToList(), true);
            this.mvPaymentDetails.SetActiveView(this.step1);
            this.resetURA();
            this.resetFilter();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.resetFilter();
        }

        private List<SearchParam> Criteria()
        {
            DateTime result1 = mSession.LcyDate;
            DateTime result2 = mSession.LcyDate;
            DateTime.TryParse(this.tbfilterfromDate.Text.Trim(), out result1);
            DateTime.TryParse(this.tbfiltertoDate.Text.Trim(), out result2);
            Decimal result3 = new Decimal();
            Decimal result4 = new Decimal(10000000);
            Decimal.TryParse(this.tbfilterfromAmount.Text.Trim(), out result3);
            Decimal.TryParse(this.tbfiltertoAmount.Text.Trim(), out result4);
            List<SearchParam> searchParamList = new List<SearchParam>()
      {
        new SearchParam()
        {
          Column = "MAKER",
          Operand = "=",
          Value =  mSession.UserId
        },
        new SearchParam()
        {
          Column = "PAY_DATE",
          Operand = ">=",
          Value = result1
        },
        new SearchParam()
        {
          Column = "PAY_DATE",
          Operand = "<=",
          Value = result2
        },
        new SearchParam()
        {
          Column = "AMOUNT_PAID",
          Operand = ">=",
          Value = result3
        },
        new SearchParam()
        {
          Column = "AMOUNT_PAID",
          Operand = "<=",
          Value = result4
        },
        new SearchParam()
        {
          Column = "PAID",
          Operand = "=",
          Value = true
        }
      };
            if (this.chkPRN.Checked && !string.IsNullOrEmpty(this.tbfilterPRN.Text.Trim()))
                searchParamList.Add(new SearchParam()
                {
                    Column = "PRN",
                    Operand = "=",
                    Value = this.tbfilterPRN.Text.Trim()
                });
            if (this.chkReference.Checked && !string.IsNullOrEmpty(this.tbfilterReference.Text.Trim()))
                searchParamList.Add(new SearchParam()
                {
                    Column = "REFERENCE",
                    Operand = "=",
                    Value = this.tbfilterPRN.Text.Trim()
                });
            return searchParamList;
        }

        private void loadTransactions(bool fromDB = false)
        {
            try
            {
                if (fromDB || this.Session["Transactions"] == null)
                    this.Session["Transactions"] = (object)this.dm.getVisaPaymentSearch(this.Criteria());
                this.gvTransactions.DataSource = this.Session["Transactions"];
                this.gvTransactions.DataBind();
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            this.loadTransactions(true);
            mBase.LogAudit(this.Page, "Searched: already paid transaction", mSession.UserId, eStatus.CREATED);
        }

        private void resetFilter()
        {
            this.tbfilterfromDate.Text = mSession.LcyDate.ToString("dd MMM yyyy");
            this.tbfiltertoDate.Text = mSession.LcyDate.ToString("dd MMM yyyy");
            this.tbfilterPRN.Text = "";
            this.tbfilterReference.Text = "";
            this.tbfilterfromAmount.Text = "0";
            this.tbfiltertoAmount.Text = "10000000";
        }

        private void resetURA()
        {
            this.tbPRN.Text = "";
            this.tbName.Text = "";
            this.tbTIN.Text = "";
            this.tbAmountDue.Text = "";
            this.tbRegdate.Text = "";
            this.tbExpiredate.Text = "";
            this.tbStatus.Text = "";
            this.tbStatusDesc.Text = "";
            this.btnSubmit.Enabled = false;
            this.tbPassportNo.Text = "";
            this.tbPassportName.Text = "";
            this.tbEntryPoint.Text = "";
            this.tbPaymentType.Text = "";
            this.tbAmountAPaid.Text = "";
            this.tbAmount.Text = "";
            this.tbCurrency.Text = "";
            this.tbDcicAmount.Text = "";
            this.hfUraPaymentTypeCode.Value = "";
            this.tbDcicPassportNumber.Text = "";
            this.tbDcicPassportName.Text = "";
            this.tbDcicPassportName.Text = "";
            this.ddlDcicEntryPoint.SelectedIndex = 0;
            this.ddlDcicPaymentType.SelectedIndex = 0;
            this.ddlDcicPassportCountry.SelectedIndex = 0;
            this.tbDcicAmount.Text = "";
            this.tbDcicCurrency.Text = "";
            this.hfErrorObject.Value = "";
            this.hfpaymentId.Value = "";
            this.hfCompleteSession.Value = "";
            this.hfCompleteResult.Value = "";
            this.Session["VISAPAYMENT"] = (object)null;
            this.mvURApayments.ActiveViewIndex = 0;
            this.mvPaymentDetails.ActiveViewIndex = 0;
            this.hfpaymentId.Value = "";
        }

        protected IMIGRATIONPAYMENTS DBObject()
        {
            Decimal num = Convert.ToDecimal(this.Session["Charges"]);
            string str = this.dm.getReference(1) ?? "MANN" + DateTime.Now.ToString("yyyyMMddhhmmss");
            return new IMIGRATIONPAYMENTS()
            {
                STATUS = this.tbStatus.Text.Trim(),
                STATUSDESC = this.tbStatusDesc.Text.Trim(),
                MAKER = mSession.UserId,
                REFERENCE = str,
                PRN = this.tbPRN.Text.Trim(),
                PASSPORTNO = this.tbPassportNo.Text.Trim(),
                PASSPORTNAME = this.tbPassportName.Text.Trim(),
                PASSPORTENTRYPOINT = this.tbEntryPoint.Text.Trim(),
                PASSPORTPAYMENTTYPE = this.tbPaymentType.Text.Trim(),
                URAPAYMENTTYPE = this.hfUraPaymentTypeCode.Value.Trim(),
                CUSTOMER_NAME = this.tbName.Text.Trim(),
                AMOUNT_DUE = Convert.ToDecimal(this.tbAmountDue.Text.Trim()),
                AMOUNT_PAID = Convert.ToDecimal(this.tbCharges.Text.Trim()),
                PRDATE = Convert.ToDateTime(this.tbRegdate.Text.Trim()),
                EXPIRE_DATE = Convert.ToDateTime(this.tbExpiredate.Text.Trim()),
                PAY_DATE = mSession.LcyDate,
                VALUE_DATE = mSession.LcyDate,
                VERIFIED = true,
                VERIFY_DATE = new DateTime?(mSession.LcyDate),
                AUTHORISED = false,
                BANK_STATUS = "R",
                UTILITY_STATUS = "R",
                IS_CREDITED = false,
                CREDIT_NOTIFIED = false,
                CURRENCY = this.tbCurrency.Text.Trim(),
                NARRATION1 = this.tbPRN.Text.Trim(),
                CORELATION = str,
                MC_ORDER_ID = string.Format("TRN{0}", (object)str),
                REGISTERED = false,
                REGISTER_DATE = mSession.LcyDate,
                PAID = false,
                SETTLED = false,
                BACKUPDATE = new DateTime?(mSession.LcyDate),
                ROUTENUMBER = mSession.UserBankCode + mSession.ClearingCode
            };
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            this.resetURA();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                int result1 = 0;
                int.TryParse(this.hfpaymentId.Value, out result1);
                Merchant merchant = new Merchant();
                IMIGRATIONPAYMENTS entity = this.dm.getVisaPaymentPRN(this.tbPRN.Text.Trim());
                if (entity == null)
                {
                    entity = this.DBObject();
                    this.dm.addVisaPayment(entity);

                }

                if (entity != null && !entity.REGISTERED)
                {
                    UTILITY utility = this.Session["ImigrationContract"] as UTILITY;
                    NameValueCollection nameValueCollection = U_Collection.BusinessLogicLayer.ThirdParties.Json.BuildNVCFromJson(new MasterCardConnector(merchant).CreateCheckOutSession(U_Collection.BusinessLogicLayer.ThirdParties.Json.BuildJsonFromNVC(new NameValueCollection()
             {
                {"apiOperation", "CREATE_CHECKOUT_SESSION"},
                {"correlationId", entity.CORELATION},
                {"interaction.displayControl.billingAddress", "HIDE"},
                {"interaction.displayControl.customerEmail", "MANDATORY"},
                {"interaction.displayControl.orderSummary",  "READ_ONLY"},
                {"interaction.displayControl.shipping", "HIDE"},
                {"interaction.merchant.name", utility.BUSINESSNAME},
                {"interaction.merchant.email", utility.EMAIL},
                { "interaction.merchant.phone", utility.MOBILE },
                { "interaction.merchant.address.line1", utility.ADDRESS },
                { "order.id", entity.PRN }, {"order.amount",entity.AMOUNT_PAID.ToString("###0.00")},
                {"order.currency",entity.CURRENCY},
                {"order.description","PAYMENT FOR - " + entity.NARRATION1}
             })));
                    if (nameValueCollection.Count > 0)
                    {
                        entity.MC_RESULT = nameValueCollection["result"];
                        string str1 = nameValueCollection["result"];
                        mBase.LogAudit(this.Page, string.Format("Intiated payment for Document No {0},Document name {1}, PRN {2} with status {3}", entity.PASSPORTNO, entity.PASSPORTNAME, entity.PRN, entity.MC_RESULT), mSession.UserId, eStatus.CREATED);

                        if (str1.Equals(Result.SUCCESS.ToString()))
                        {
                            entity.MC_CORELATION = nameValueCollection["correlationId"];
                            entity.MC_MERCHANT = nameValueCollection["merchant"];
                            entity.MC_SESSION_ID = nameValueCollection["session.id"];
                            entity.MC_SESSION_UPDATESTATUS = nameValueCollection["session.updateStatus"];
                            entity.MC_SESSION_VERSION = nameValueCollection["session.version"];
                            entity.MC_SUCCESS_INDICATOR = nameValueCollection["successIndicator"];
                            entity.MC_ORDER_ID = entity.MC_ORDER_ID;
                            entity.MC_ERROR_CAUSE = "";
                            entity.MC_ERROR_EXPLANATION = "";
                            entity.MC_ERROR_FIELD = "";
                            entity.MC_ERROR_SUPPORTCODE = "";
                            entity.MC_ERROR_VALIDATIONTYPE = "";
                            entity.REGISTERED = true;
                            entity.REGISTER_DATE = mSession.LcyDate;
                        }
                        else
                        {
                            string str3 = nameValueCollection["result"];
                            if (str3.Equals(Result.ERROR.ToString()))
                            {
                                entity.MC_ERROR_CAUSE = nameValueCollection["error.cause"];
                                entity.MC_ERROR_EXPLANATION = nameValueCollection["error.explanation"];
                                entity.MC_ERROR_FIELD = nameValueCollection["error.field"];
                                entity.MC_ERROR_SUPPORTCODE = nameValueCollection["error.supportCode"];
                                entity.MC_ERROR_VALIDATIONTYPE = nameValueCollection["error.validationType"];
                            }
                        }
                    }
                    this.dm.updateVisaPayment(entity);
                    this.Session["VISAPAYMENT"] = (object)entity;
                }
                if (entity.REGISTERED && !entity.PAID)
                    mBase.ShowLightBox(this.Page, merchant.MerchantId, entity.MC_SESSION_ID, entity.AMOUNT_PAID.ToString("###0"), entity.CURRENCY, entity.NARRATION1, entity.MC_ORDER_ID);
                else if (entity.PAID)
                {
                    mBase.ShowMsgBox(this.Page, "Transaction already Paid", MsgBoxType.Alert);
                }
                else
                {
                    if (entity.REGISTERED)
                        return;
                    mBase.ShowMsgBox(this.Page, "Transaction Not captured", MsgBoxType.Alert);
                }
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        protected void ddlnotifyDestBank_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected void ddlrctDestBank_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.btnPrint.Text.ToUpper() == "Print".ToUpper())
                {
                    IMIGRATIONPAYMENTS imigrationpayments = this.Session["VISAPAYMENT"] as IMIGRATIONPAYMENTS;
                    if (imigrationpayments == null)
                        return;
                    mBase.LogAudit(this.Page, string.Format("Printed reciept for Document No {0},Document name {1}, PRN {2} with status {3}", imigrationpayments.PASSPORTNO, imigrationpayments.PASSPORTNAME, imigrationpayments.PRN, imigrationpayments.MC_TRANSACTION_RESPONSE_GATEWAYCODE), mSession.UserId, eStatus.CREATED);

                    if (dm.getParameterKey("PRINTER_SOURCE").ITEMVALUE.Trim() == "0")// A4 printer
                    {
                        //ReportEngine reportEngine = new ReportEngine();
                        //this.GeneratePDF(imigrationpayments);
                        string report = this.GeneratePDF(imigrationpayments);  //this.getReport(imigrationpayments.REFERENCE);
                        if (string.IsNullOrEmpty(report))
                            return;
                        this.resetURA();
                        mBase.Redirect(report, "_blank", "");
                    }
                    else
                    {
                        InitializeReader();
                        bool print_status =
                        passportReaderService.PrintReciept(new PassportReaderService.RecieptData
                        {
                            AMOUNT_DUE = imigrationpayments.AMOUNT_DUE,
                            AMOUNT_PAID = imigrationpayments.AMOUNT_PAID,
                            CURRENCY = imigrationpayments.CURRENCY,
                            MAKER = mSession.Username,
                            MC_TRANSACTION_RESPONSE_GATEWAYCODE = imigrationpayments.MC_TRANSACTION_RESPONSE_GATEWAYCODE,
                            MC_TRANSACTION_RESPONSE_RECEIPT = imigrationpayments.MC_TRANSACTION_RESPONSE_RECEIPT,
                            PASSPORTENTRYPOINT = imigrationpayments.PASSPORTENTRYPOINT,
                            PASSPORTNAME = imigrationpayments.PASSPORTNAME,
                            PASSPORTNO = imigrationpayments.PASSPORTNO,
                            PASSPORTPAYMENTTYPE = imigrationpayments.PASSPORTPAYMENTTYPE,
                            PAY_DATE = imigrationpayments.PAY_DATE,
                            PRN = imigrationpayments.PRN,
                            REFERENCE = imigrationpayments.REFERENCE,
                            URAPAYMENTTYPE = imigrationpayments.URAPAYMENTTYPE
                        },
                        new PassportReaderService.SystemConfigs
                        {
                            client = mSession.UserBank,
                            ExciseDuty = Convert.ToDecimal(dm.getParameterKey("EXCISE_DUTY").ITEMVALUE),
                            logicalName = dm.getParameterKey("PRINTER_LOGICALNAME").ITEMVALUE,
                            logo = dm.getParameterKey("PRINTER_LOGO").ITEMVALUE,
                            title = dm.getParameterKey("PRINTER_TITLE").ITEMVALUE,
                            printer = dm.getParameterKey("PRINTER_TYPE").ITEMVALUE
                        });

                        if (print_status) { mBase.ShowMsgBox(this.Page, "Print Successful", MsgBoxType.Info); }
                        else { mBase.ShowMsgBox(this.Page, "Print Failed", MsgBoxType.Error); }
                    }
                }
                else
                    this.btnNotifyURA_Click((object)this.btnNotifyURA, (EventArgs)null);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        protected void gvTransactions_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                this.gvTransactions.PageIndex = e.NewPageIndex;
                this.loadTransactions(false);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        protected void gvTransactions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                this.Session["VISAPAYMENT"] = (object)this.dm.getVisaPaymentId(Convert.ToInt32(this.gvTransactions.DataKeys[Convert.ToInt32(e.CommandArgument)].Values[0]));
                if (!(e.CommandName == "Select"))
                    return;
                IMIGRATIONPAYMENTS imigrationpayments = this.Session["VISAPAYMENT"] as IMIGRATIONPAYMENTS;
                this.tbrctPRN.Text = imigrationpayments.PRN;
                this.tbrctName.Text = imigrationpayments.CUSTOMER_NAME;
                TextBox tbrctAmountDue = this.tbrctAmountDue;
                Decimal num = imigrationpayments.AMOUNT_DUE;
                string str1 = num.ToString("#,##0.00");
                tbrctAmountDue.Text = str1;
                TextBox tbrctAmountPaid = this.tbrctAmountPaid;
                num = imigrationpayments.AMOUNT_PAID;
                string str2 = num.ToString("#,##0.00");
                tbrctAmountPaid.Text = str2;
                TextBox tbrctRegDate = this.tbrctRegDate;
                DateTime dateTime = imigrationpayments.PRDATE;
                string str3 = dateTime.ToString("dd MMM yyyy");
                tbrctRegDate.Text = str3;
                TextBox tbrctExpireDate = this.tbrctExpireDate;
                dateTime = imigrationpayments.EXPIRE_DATE;
                string str4 = dateTime.ToString("dd MMM yyyy");
                tbrctExpireDate.Text = str4;
                this.tbrctStatus.Text = imigrationpayments.STATUS;
                TextBox tbrctValueDate = this.tbrctValueDate;
                dateTime = imigrationpayments.VALUE_DATE;
                string str5 = dateTime.ToString("dd MMM yyyy");
                tbrctValueDate.Text = str5;
                this.tbrctRecieptNo.Text = imigrationpayments.MC_TRANSACTION_RESPONSE_RECEIPT;
                this.tbrctAcquirerMessage.Text = imigrationpayments.MC_TRANSACTION_RESPONSE_ACQUIRERMASSAGE;
                this.tbrctOrderStatus.Text = imigrationpayments.MC_TRANSACTION_ORDER_STATUS;
                this.tbrctEntryPoint.Text = imigrationpayments.PASSPORTENTRYPOINT;
                this.tbrctPaymentType.Text = imigrationpayments.PASSPORTPAYMENTTYPE;
                this.tbrctPassportName.Text = imigrationpayments.PASSPORTNAME;
                this.tbrctPassportNo.Text = imigrationpayments.PASSPORTNO;
                TextBox tbrctPayDate = this.tbrctPayDate;
                dateTime = imigrationpayments.PAY_DATE;
                string str6 = dateTime.ToString("dd MMM yyyy");
                tbrctPayDate.Text = str6;
                this.tbrctBankRef.Text = imigrationpayments.REFERENCE;
                this.tbrctStatus.BackColor = imigrationpayments.STATUS == "A" ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                this.mvURApayments.SetActiveView(this.vprintReciept);
                this.btnPrint.Enabled = true;
                if (imigrationpayments.CREDIT_NOTIFIED && imigrationpayments.PAID)
                    this.btnPrint.Text = "Print";
                else if (!imigrationpayments.CREDIT_NOTIFIED && imigrationpayments.PAID)
                    this.btnPrint.Text = "Notify";
                else
                    this.btnPrint.Enabled = false;

                mBase.LogAudit(this.Page, string.Format("Viewed details for Document No {0},Document name {1}, PRN {2} with status {3}", imigrationpayments.PASSPORTNO, imigrationpayments.PASSPORTNAME, imigrationpayments.PRN, imigrationpayments.MC_TRANSACTION_RESPONSE_GATEWAYCODE), mSession.UserId, eStatus.CREATED);

            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        protected void btnPrintReciept_Click(object sender, EventArgs e)
        {
            try
            {
                this.btnRecieptPrint_Click((object)this.btnRecieptPrint, (EventArgs)null);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            try
            {
                this.resetURA();
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        protected void gvTransactions_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType != DataControlRowType.DataRow)
                    return;
                ((LinkButton)e.Row.Cells[0].Controls[0]).Text = "Print";
                e.Row.ForeColor = Color.Black;
                e.Row.BackColor = Color.LightGreen;
            }
            catch (Exception ex)
            {
            }
        }

        protected void btnGateWay_Click(object sender, EventArgs e)
        {
        }

        protected void btnNotifyURA_Click(object sender, EventArgs e)
        {
            try
            {
                IMIGRATIONPAYMENTS entity = HttpContext.Current.Session["VISAPAYMENT"] as IMIGRATIONPAYMENTS;
                if (entity == null)
                    return;
                if (!entity.CREDIT_NOTIFIED)
                {
                    try
                    {
                        string str1 = Global.uraInterface.NotifyURAPayment(entity.PRN, entity.CUSTOMER_TIN ?? "", entity.AMOUNT_DUE.ToString("0"), entity.PAY_DATE, entity.VALUE_DATE, "C", entity.ROUTENUMBER, entity.REFERENCE, "", "");
                        if (str1 != null)
                        {
                            string str2 = str1.ToString().Replace("<ResponseCode>", "").Replace("</ResponseCode>", "");
                            if (str2.ToUpper().Trim().Contains("SUCCESS") || str2.ToUpper().Trim().Contains("THIS PRN HAS ALREADY BEEN PROCESSED"))
                            {
                                entity.BANK_STATUS = "C";
                                entity.UTILITY_STATUS = "T";
                                entity.IS_CREDITED = true;
                                entity.CREDIT_NOTIFIED = true;
                                entity.STATUS = "C";
                            }
                            entity.STATUSDESC = str2;
                            this.tbResponse.Text = str2;
                            this.tbResponse.ForeColor = Color.Green;
                            mBase.LogAudit(this.Page, string.Format("Notified payment to URA for Document No {0},Document name {1}, PRN {2} with status {3}", entity.PASSPORTNO, entity.PASSPORTNAME, entity.PRN, str2), mSession.UserId, eStatus.CREATED);

                        }
                    }
                    catch (Exception ex)
                    {
                        this.tbResponse.Text = string.Format("An error {{0}} occured while Notifying transaction. Please contact System Admin", (object)(ex.Message ?? ""));
                        this.tbResponse.ForeColor = Color.Red;
                        string fx;
                        string caller;
                        mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                        mBase.LogError(ex.Message, fx, caller, "");
                        mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
                    }
                    this.dm.updateVisaPayment(entity);
                    this.Session["VISAPAYMENT"] = (object)entity;
                    if (entity.CREDIT_NOTIFIED)
                        this.btnRecieptPrint_Click((object)this.btnRecieptPrint, (EventArgs)null);
                }
                else
                {
                    this.tbResponse.Text = entity.STATUSDESC;
                    this.tbResponse.ForeColor = Color.Green;
                }
                mBase.ShowMsgBox(this.Page, this.tbResponse.Text, MsgBoxType.Info);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        protected void btnGwError_Click(object sender, EventArgs e)
        {
            try
            {
                string json = this.hfErrorObject.Value.ToString();
                IMIGRATIONPAYMENTS entity = HttpContext.Current.Session["VISAPAYMENT"] as IMIGRATIONPAYMENTS;
                NameValueCollection nameValueCollection = U_Collection.BusinessLogicLayer.ThirdParties.Json.BuildNVCFromJson(json);
                if (nameValueCollection.Count > 0)
                {

                    entity.MC_RESULT = nameValueCollection["result"];
                    entity.MC_ERROR_CAUSE = nameValueCollection["cause"];
                    entity.MC_ERROR_EXPLANATION = nameValueCollection["explanation"];
                    entity.MC_ERROR_SUPPORTCODE = nameValueCollection["supportCode"];
                    entity.PAID = false;
                    entity.PAID_DATE = new DateTime?(mSession.LcyDate);
                    entity.STATUS = "ERR";
                    this.dm.updateVisaPayment(entity);
                    mBase.LogAudit(this.Page, string.Format("Payment Error for  Document No {0},Document name {1}, PRN {2} with status {3}", entity.PASSPORTNO, entity.PASSPORTNAME, entity.PRN, entity.MC_ERROR_CAUSE), mSession.UserId, eStatus.CREATED);

                    this.Session["VISAPAYMENT"] = (object)entity;
                    this.tbResponse.Text = string.Format("An error {0} occured while processing transaction.", (object)entity.MC_ERROR_EXPLANATION);
                    this.tbResponse.ForeColor = Color.Red;
                }
                mBase.ShowMsgBox(this.Page, "TRANSACTION DECLINED With Error:- " + entity.MC_ERROR_CAUSE, MsgBoxType.Alert);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        protected void btnGwCancek_Click(object sender, EventArgs e)
        {
            try
            {
                string gatewayCode;
                string receipt;
                if (this.getOrderStatus("", out gatewayCode, out receipt))
                {
                    this.tbResponse.ForeColor = Color.Green;
                    this.btnNotifyURA_Click(btnNotifyURA, null);
                }
                else
                    this.tbResponse.ForeColor = Color.Red;
                IMIGRATIONPAYMENTS entity = HttpContext.Current.Session["VISAPAYMENT"] as IMIGRATIONPAYMENTS;
                mBase.LogAudit(this.Page, string.Format("User clicked Cancel Payment for  Document No {0},Document name {1}, PRN {2} with status {3}", entity.PASSPORTNO, entity.PASSPORTNAME, entity.PRN, gatewayCode), mSession.UserId, eStatus.CREATED);

                mBase.ShowMsgBox(this.Page, string.Format("TRANSACTION {0}", (object)gatewayCode).ToUpper(), MsgBoxType.Info);
                this.tbResponse.Text = string.Format("Transaction processed with gateway response {0} and reciept number {1}", (object)gatewayCode, (object)receipt);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        public bool getOrderStatus(string succesIindicator, out string gatewayCode, out string receipt)
        {
            gatewayCode = "";
            receipt = "";
            bool flag = false;
            IMIGRATIONPAYMENTS entity = HttpContext.Current.Session["VISAPAYMENT"] as IMIGRATIONPAYMENTS;
            if (entity != null)
            {
                entity.PAID = false;
                entity.PAID_DATE = new DateTime?(mSession.LcyDate);
                entity.RESULT_INDICATOR_PAY = succesIindicator;
                string json = new MasterCardConnector(new Merchant()).RetriveOrder(entity.PRN);
                NameValueCollection nameValueCollection = U_Collection.BusinessLogicLayer.ThirdParties.Json.BuildNVCFromJson(json);
                if (nameValueCollection["result"].Equals(Result.ERROR.ToString()))
                {
                    RetriveOrderError retriveOrderError = JsonConvert.DeserializeObject<RetriveOrderError>(json);
                    entity.MC_ERROR_CAUSE = retriveOrderError.error.cause;
                    entity.MC_ERROR_EXPLANATION = retriveOrderError.error.explanation;
                    this.dm.updateVisaPayment(entity);
                    this.Session["VISAPAYMENT"] = (object)entity;
                    gatewayCode = retriveOrderError.error.explanation;
                }
                else if (nameValueCollection["result"].Equals(Result.SUCCESS.ToString()))
                {
                    RetriveOrderSuccess retriveOrderSuccess = JsonConvert.DeserializeObject<RetriveOrderSuccess>(json);
                    entity.MC_DATA_UNPROCESSED = json.Trim();
                    entity.MC_RESULT = retriveOrderSuccess.result;
                    entity.MC_DEVICE_BROWSER = retriveOrderSuccess.device.browser;
                    entity.MC_DEVICE_IPADDRESS = retriveOrderSuccess.device.ipAddress;
                    entity.MC_SOURCEOFFUNDS_PROVIDED_CARD_TYPE = retriveOrderSuccess.sourceOfFunds.provided.card.brand;
                    entity.MC_SOURCEOFFUNDS_PROVIDED_CARD_NUMBER = retriveOrderSuccess.sourceOfFunds.provided.card.number;
                    entity.MC_SOURCEOFFUNDS_PROVIDED_CARD_NAMEONCARD = retriveOrderSuccess.sourceOfFunds.provided.card.nameOnCard;
                    entity.MC_SOURCEOFFUNDS_PROVIDED_CARD_ISSUER = retriveOrderSuccess.sourceOfFunds.provided.card.scheme;
                    U_Collection.BusinessLogicLayer.ThirdParties.Transaction transaction = ((IEnumerable<U_Collection.BusinessLogicLayer.ThirdParties.Transaction>)retriveOrderSuccess.transaction).LastOrDefault<U_Collection.BusinessLogicLayer.ThirdParties.Transaction>();
                    entity.MC_RESULT = transaction.response.gatewayCode;
                    entity.MC_TRANSACTION_ORDER_ID = transaction.order.id;
                    entity.MC_TRANSACTION_ORDER_STATUS = transaction.order.status;
                    entity.MC_TRANSACTION_RESPONSE_ACQUIRERCODE = transaction.response.acquirerCode;
                    entity.MC_TRANSACTION_RESPONSE_ACQUIRERMASSAGE = transaction.response.acquirerMessage;
                    entity.MC_TRANSACTION_RESPONSE_GATEWAYCODE = transaction.response.gatewayCode;
                    entity.MC_TRANSACTION_RESPONSE_RECEIPT = transaction.transaction.receipt;
                    entity.MC_TRANSACTION_RESPONSE_TERMINAL = transaction.transaction.terminal;
                    entity.PAID = transaction.response.gatewayCode.ToUpper() == "APPROVED" && succesIindicator.Equals(entity.MC_SUCCESS_INDICATOR);
                    gatewayCode = transaction.response.gatewayCode;
                    receipt = transaction.transaction.receipt;
                    this.dm.updateVisaPayment(entity);
                    this.Session["VISAPAYMENT"] = (object)entity;
                    if (transaction.response.gatewayCode.ToUpper().Equals("APPROVED") && succesIindicator.Equals(entity.MC_SUCCESS_INDICATOR))
                        flag = true;
                }
            }
            return flag;
        }

        protected void btnGwSuccess_Click(object sender, EventArgs e)
        {
            string succesIindicator = this.hfCompleteResult.Value;
            string str = this.hfCompleteSession.Value;
            try
            {
                IMIGRATIONPAYMENTS entity = HttpContext.Current.Session["VISAPAYMENT"] as IMIGRATIONPAYMENTS;
                if (entity != null)
                {
                    string gatewayCode;
                    string receipt;
                    if (this.getOrderStatus(succesIindicator, out gatewayCode, out receipt))
                    {
                        this.tbResponse.ForeColor = Color.Green;
                        this.btnNotifyURA_Click((object)this.btnNotifyURA, (EventArgs)null);
                    }
                    else
                        this.tbResponse.ForeColor = Color.Red;
                    mBase.ShowMsgBox(this.Page, string.Format("TRANSACTION {0}", (object)gatewayCode).ToUpper(), MsgBoxType.Info);
                    this.tbResponse.Text = string.Format("Transaction processed with gateway response {0} and reciept number {1}", (object)gatewayCode, (object)receipt);
                }
                else
                {
                    entity.MC_RESULT = "DECLINED";
                    entity.STATUS = "DEC";
                    this.dm.updateVisaPayment(entity);
                    this.Session["VISAPAYMENT"] = (object)entity;
                    this.tbResponse.Text = string.Format("Transaction processed with gateway response {0}", (object)"INTERNAL SYSTEM ERROR");
                    this.tbResponse.ForeColor = Color.Red;
                    mBase.ShowMsgBox(this.Page, "INTERNAL SYSTEM ERROR", MsgBoxType.Alert);
                }
                mBase.LogAudit(this.Page, string.Format("Transaction completed for  Document No {0},Document name {1}, PRN {2} with status {3}", entity.PASSPORTNO, entity.PASSPORTNAME, entity.PRN, entity.MC_TRANSACTION_RESPONSE_GATEWAYCODE), mSession.UserId, eStatus.CREATED);

            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        protected void btnRecieptPrint_Click(object sender, EventArgs e)
        {
            try
            {
                IMIGRATIONPAYMENTS imigrationpayments = this.Session["VISAPAYMENT"] as IMIGRATIONPAYMENTS;
                if (imigrationpayments == null)
                    return;
                mBase.LogAudit(this.Page, string.Format("Printed reciept for Document No {0},Document name {1}, PRN {2} with status {3}", imigrationpayments.PASSPORTNO, imigrationpayments.PASSPORTNAME, imigrationpayments.PRN, imigrationpayments.MC_TRANSACTION_RESPONSE_GATEWAYCODE), mSession.UserId, eStatus.CREATED);

                if (dm.getParameterKey("PRINTER_SOURCE").ITEMVALUE.Trim() == "0")// A4 printer
                {
                    //ReportEngine reportEngine = new ReportEngine();
                    //this.GeneratePDF(imigrationpayments);
                    string report = this.GeneratePDF(imigrationpayments);  //this.getReport(imigrationpayments.REFERENCE);
                    if (string.IsNullOrEmpty(report))
                        return;
                    this.resetURA();
                    mBase.Redirect(report, "_blank", "");
                }
                else
                {
                    InitializeReader();
                    bool print_status = 
                    passportReaderService.PrintReciept(new PassportReaderService.RecieptData
                    {
                        AMOUNT_DUE = imigrationpayments.AMOUNT_DUE,
                        AMOUNT_PAID = imigrationpayments.AMOUNT_PAID,
                        CURRENCY = imigrationpayments.CURRENCY,
                        MAKER = mSession.Username,
                        MC_TRANSACTION_RESPONSE_GATEWAYCODE = imigrationpayments.MC_TRANSACTION_RESPONSE_GATEWAYCODE,
                        MC_TRANSACTION_RESPONSE_RECEIPT = imigrationpayments.MC_TRANSACTION_RESPONSE_RECEIPT,
                        PASSPORTENTRYPOINT = imigrationpayments.PASSPORTENTRYPOINT,
                        PASSPORTNAME = imigrationpayments.PASSPORTNAME,
                        PASSPORTNO = imigrationpayments.PASSPORTNO,
                        PASSPORTPAYMENTTYPE = imigrationpayments.PASSPORTPAYMENTTYPE,
                        PAY_DATE = imigrationpayments.PAY_DATE,
                        PRN = imigrationpayments.PRN,
                        REFERENCE = imigrationpayments.REFERENCE,
                        URAPAYMENTTYPE = imigrationpayments.URAPAYMENTTYPE
                    },
                    new PassportReaderService.SystemConfigs
                    {
                        client = mSession.UserBank,
                        ExciseDuty = Convert.ToDecimal(dm.getParameterKey("EXCISE_DUTY").ITEMVALUE), 
                        logicalName = dm.getParameterKey("PRINTER_LOGICALNAME").ITEMVALUE,
                        logo = dm.getParameterKey("PRINTER_LOGO").ITEMVALUE,
                        title = dm.getParameterKey("PRINTER_TITLE").ITEMVALUE,
                        printer = dm.getParameterKey("PRINTER_TYPE").ITEMVALUE
                    } );

                    if (print_status) { mBase.ShowMsgBox(this.Page, "Print Successful", MsgBoxType.Info); }
                    else { mBase.ShowMsgBox(this.Page, "Print Failed", MsgBoxType.Error); }
                }

            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        protected void btnCreatePrn_Click(object sender, EventArgs e)
        {
            try
            {
                PmtRegistrationDataContractPaymentRegistration PRNRequest = new PmtRegistrationDataContractPaymentRegistration()
                {
                    PaymentType = "DT",
                    Amount = Convert.ToDecimal(this.tbDcicAmount.Text.Trim().Replace(",", "")),
                    AmountSpecified = true,
                    GrossAmount = Decimal.Zero,
                    GrossAmountSpecified = true,
                    AdditionalFees = Decimal.Zero,
                    AdditionalFeesSpecified = true,
                    NoOfForms = 0,
                    NoOfFormsSpecified = true,
                    PaymentMode = "CASH",
                    TaxHead = this.hfUraPaymentTypeCode.Value,
                    ReferenceNo = this.tbDcicPassportNumber.Text.Trim(),
                    TaxPayerBankCode = "ORN",
                    PaymentBankCode = "ORN",
                    TaxPayerName = this.tbDcicPassportName.Text.Trim(),
                    TraceCentre = this.ddlDcicEntryPoint.SelectedItem.Text.Trim(),
                    SRCSystem = "ORIENT",
                    AssessmentDate = mSession.LcyDate,
                    AssessmentDateSpecified = true,
                    ForeignCurrencyCode = this.tbDcicCurrency.Text.Trim().ToUpper()
                };
                PaymentRegistrationDetailDataContractPaymentRegistrationDetail registrationDetail;

                registrationDetail = Global._interface.GetPRN_Foreign_Currency(PRNRequest);


                if (registrationDetail == null || !(registrationDetail.ErrorCode == "E000"))
                    return;

                PaymentRegEntity paymentRegEntity = Global.uraInterface.PullRegistrationDetails(registrationDetail.PRN);
                this.tbPRN.Text = paymentRegEntity.Prn;
                this.tbName.Text = paymentRegEntity.TaxpayerName;
                this.tbTIN.Text = paymentRegEntity.Tin;
                this.tbAmountDue.Text = paymentRegEntity.Amount;
                this.tbRegdate.Text = paymentRegEntity.PaymentRegDt;
                this.tbExpiredate.Text = paymentRegEntity.ExpiryDt;
                this.tbStatus.Text = paymentRegEntity.StatusCode;
                this.tbStatusDesc.Text = paymentRegEntity.StatusDesc;
                this.tbStatus.BackColor = paymentRegEntity.StatusCode == "A" ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                this.tbStatusDesc.BackColor = paymentRegEntity.StatusCode == "A" ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                this.btnSubmit.Enabled = paymentRegEntity.StatusCode == "A";
                this.tbValueDate.Text = mSession.LcyDate.ToString("dd-MMM-yyyy");
                this.tbPassportNo.Text = this.tbDcicPassportNumber.Text;
                this.tbPassportCountry.Text = this.ddlDcicPassportCountry.SelectedItem.Text;
                this.tbPassportName.Text = this.tbDcicPassportName.Text;
                this.tbEntryPoint.Text = this.ddlDcicEntryPoint.SelectedItem.Text;
                this.tbPaymentType.Text = this.ddlDcicPaymentType.SelectedItem.Text;
                this.tbAmount.Text = this.tbDcicAmount.Text;
                Decimal num = Convert.ToDecimal(this.Session["Charges"]);
                this.tbCharges.Text = (Convert.ToDecimal(this.tbAmount.Text.Trim()) + Math.Round((Convert.ToDecimal(this.tbAmount.Text.Trim()) * (num / new Decimal(100))), (this.tbDcicCurrency.Text.ToUpper() == "USD") ? 2 : 0)).ToString("#,##0.00");
                this.tbCurrency.Text = this.tbDcicCurrency.Text;
                this.mvPaymentDetails.SetActiveView(this.step2);
                mBase.LogAudit(this.Page, string.Format("Created PRN for Document No {0},Document name {1}, PRN {2}", this.tbPassportNo.Text, this.tbPassportName.Text, this.tbPRN.Text), mSession.UserId, eStatus.CREATED);

            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        protected void ddlDcicPaymentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                URAPAYMENTTYPES uraPaymentTypeId = this.dm.getUraPaymentTypeId(Convert.ToInt32(this.ddlDcicPaymentType.SelectedValue));
                if (uraPaymentTypeId == null)
                    return;
                this.tbDcicAmount.Text = uraPaymentTypeId.BASE_VALUE > Decimal.Zero ? uraPaymentTypeId.BASE_VALUE.ToString("#,##0") : "";
                this.tbDcicAmount.Enabled = uraPaymentTypeId.BASE_VALUE == Decimal.Zero;
                this.tbDcicCurrency.Text = uraPaymentTypeId.TAX_HEAD_CURRENCY;
                this.hfUraPaymentTypeCode.Value = uraPaymentTypeId.CODE;
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
        }

        private string getReport(string _reference)
        {
            try
            {
                DataTable dataTable = new DataTable();
                string str = this.dm.getParameterKey("REPORTS_LOCATION").ITEMVALUE.Trim();
                if (string.IsNullOrEmpty(str))
                {
                    mBase.ShowMsgBox((Page)this, "Reports location parameter is not maintained!", MsgBoxType.Error);
                    return (string)null;
                }
                string path = string.Format("{0}{1}Reports\\", (object)str, str.EndsWith("\\") ? (object)"" : (object)"\\");
                if (!Directory.Exists(path))
                {
                    mBase.ShowMsgBox((Page)this, "Reports location maintained does not exists!", MsgBoxType.Error);
                    return (string)null;
                }
                ReportEngine reportEngine = new ReportEngine();
                reportEngine.maxDate = mSession.LcyDate;
                reportEngine.minDate = mSession.LcyDate;
                reportEngine.maxAmount = Decimal.Zero;
                reportEngine.minAmount = Decimal.Zero;
                reportEngine.reference = _reference;
                reportEngine.report = this.dm.getReportId(1010);
                reportEngine.ReportsDir = path;
                reportEngine.MyBank = this.dm.getParameterKey("BANK_NAME").ITEMVALUE.Trim();
                reportEngine.UserName = mSession.FullNames;
                return reportEngine.WriteCrystalReport(0,reportEngine.ReportData(""));
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                mBase.ShowMsgBox(this.Page, "An error occured: " + ex.Message, MsgBoxType.Error);
            }
            return (string)null;
        }


        private byte[] LoadImage(string FilePath)
        {
            try
            {
                FileStream fs = new FileStream(FilePath, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                byte[] Image = new byte[fs.Length];
                fs.Read(Image, 0, Convert.ToInt32(fs.Length));
                fs.Close();
                return Image;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        private string GeneratePDF(IMIGRATIONPAYMENTS tran)
        {
            try
            {
                if (tran != null)
                {
                    var rptPath = HttpContext.Current.Server.MapPath("rpt");
                    var logo = HttpContext.Current.Server.MapPath("img/report.png");
                    var rptUrl = Guid.NewGuid().ToString().ToUpper().Replace("-", "") + ".pdf";
                    var rpt = Path.Combine(rptPath, rptUrl);
                    var fs = new FileStream(rpt, FileMode.Create);


                    iText.Document doc = new iText.Document(iTextSharp.text.PageSize.A4, 5, 5, 42, 35);//Document(iTextSharp.text.PageSize.LETTER, 10, 10, 42, 35);
                    PdfWriter writer = PdfWriter.GetInstance(doc, fs);
                    PdfContentByte cb = new PdfContentByte(writer);
                    doc.Open();
                    iTextSharp.text.Rectangle page = doc.PageSize;
                    PdfPCell c = new PdfPCell();

                    /*
                         HEADERS SETTINGS
                     */



                    PdfPTable header = new PdfPTable(1);
                    header.TotalWidth = doc.PageSize.Width;
                    float[] widths = new float[] { 1f };
                    header.SetWidths(widths);
                    header.HorizontalAlignment = 1;

                    //logo
                    iText.Image imglog = iText.Image.GetInstance(LoadImage(logo));
                    imglog.ScalePercent(100f);
                    c = new PdfPCell(imglog, true);
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.BorderWidthBottom = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_CENTER;
                    header.AddCell(c);

                    ////bank name
                    //c = new PdfPCell(new iText.Phrase(mSession.UserBank, new iText.Font(iText.Font.FontFamily.COURIER, 40, iText.Font.BOLD)));
                    //c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //c.HorizontalAlignment = iText.Element.ALIGN_CENTER;
                    //header.AddCell(c);


                    c = new PdfPCell(new iText.Phrase("UGANDA VISA ON ARRIVAL PAYMENT RECIEPT", new iText.Font(iText.Font.FontFamily.COURIER, 20, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_CENTER;
                    header.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("************************************", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_CENTER;
                    header.AddCell(c);



                    PdfPTable data = new PdfPTable(2);
                    data.TotalWidth = doc.PageSize.Width;
                    widths = new float[] { 1f, 2f };
                    data.SetWidths(widths);
                    data.HorizontalAlignment = 1;


                    c = new PdfPCell(new iText.Phrase("PRN:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(tran.PRN, new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("DOCUMENT No:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(tran.PASSPORTNO, new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("DOCUMENT NAME:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(tran.PASSPORTNAME, new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("ENTRY POINT:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(tran.PASSPORTENTRYPOINT, new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);


                    c = new PdfPCell(new iText.Phrase("VISA TYPE:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(tran.PASSPORTPAYMENTTYPE, new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);


                    c = new PdfPCell(new iText.Phrase("PAYMENT STATUS:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(tran.MC_TRANSACTION_RESPONSE_GATEWAYCODE, new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("PAYMENT DATE:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(tran.PAY_DATE.ToString("dd-MMM-yyyy"), new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("BANK REF:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(tran.REFERENCE, new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("EXT. REF:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(tran.MC_TRANSACTION_RESPONSE_RECEIPT, new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("CURRENCY:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(tran.CURRENCY, new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("  ", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_CENTER;
                    c.Colspan = 2;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("AMOUNT:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(tran.AMOUNT_DUE.ToString("#,##0.00"), new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("TRAN FEES:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    var bankCharge = Math.Round((tran.AMOUNT_PAID - tran.AMOUNT_DUE) * ((100 - Convert.ToDecimal(this.Session["EXCISE_DUTY"].ToString())) / 100), (tran.CURRENCY.ToUpper() == "USD") ? 2 : 0);
                    c = new PdfPCell(new iText.Phrase((bankCharge).ToString("#,##0.00"), new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(string.Format("TAX ({0}{1}):", this.Session["EXCISE_DUTY"].ToString().Trim(), "%"), new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(((tran.AMOUNT_PAID - tran.AMOUNT_DUE) - bankCharge).ToString("#,##0.00"), new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("TOTAL AMOUNT:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(tran.AMOUNT_PAID.ToString("#,##0.00"), new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    data.AddCell(c);


                    c = new PdfPCell(data);
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_CENTER;

                    header.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("************************************", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_CENTER;
                    //c.Colspan = 2;
                    header.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("  ", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_CENTER;
                    //c.Colspan = 2;
                    header.AddCell(c);

                    PdfPTable user = new PdfPTable(2);
                    user.TotalWidth = doc.PageSize.Width;
                    widths = new float[] { 1f, 2f };
                    user.SetWidths(widths);
                    user.HorizontalAlignment = 1;


                    c = new PdfPCell(new iText.Phrase("Served By:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    user.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(mSession.Username, new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    user.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("Print Date:", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.NORMAL)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    user.AddCell(c);

                    c = new PdfPCell(new iText.Phrase(DateTime.Now.ToString("ddd, dd-MMM-yyyy hh:mm tt"), new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_LEFT;
                    user.AddCell(c);

                    c = new PdfPCell(user);
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_CENTER;

                    header.AddCell(c);

                    c = new PdfPCell(new iText.Phrase("  ", new iText.Font(iText.Font.FontFamily.COURIER, 16, iText.Font.BOLD)));
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.HorizontalAlignment = iText.Element.ALIGN_CENTER;
                    header.AddCell(c);

                    // ADD BARCODE

                    iTextSharp.text.pdf.Barcode128 bc = new Barcode128();
                    bc.TextAlignment = Element.ALIGN_CENTER;
                    bc.Code = tran.PRN;
                    bc.StartStopText = false;
                    bc.CodeType = iTextSharp.text.pdf.Barcode128.CODE128;
                    bc.X = 1f;
                    bc.Extended = true;

                    iTextSharp.text.Image PatImage1 = bc.CreateImageWithBarcode(cb, iTextSharp.text.BaseColor.BLACK, iTextSharp.text.BaseColor.BLACK);
                    PatImage1.ScaleAbsolute(480f, 175.25f);
                    c = new PdfPCell(PatImage1);
                    c.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    c.FixedHeight = 61f;
                    c.HorizontalAlignment = 1;
                    c.VerticalAlignment = 1;
                    header.AddCell(c);

                    doc.Add(header);


                    doc.Close();
                    return "~/rpt/" + rptUrl;
                }
                return "";
            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
                return "";
            }
        }

        void InitializeReader()
        {
            Session["MyIPAddress"] = mBase.GetIP4Address(Page);
            var myIp = Session["MyIPAddress"] as string;
            var sBind = "http://localhost:9090/PassportReaderService";
            string str = sBind.Replace("localhost", string.IsNullOrEmpty(myIp) ? "localhost" : myIp);

            WSHttpBinding myBinding = new WSHttpBinding
            {
                MaxBufferPoolSize = 52428800,
                MaxReceivedMessageSize = 65536000,
                ReceiveTimeout = new TimeSpan(0, 30, 30),
                SendTimeout = new TimeSpan(0, 30, 30),
                Security = { Mode = SecurityMode.None },


            };

            passportReaderService = new PassportReaderService.PassportReaderServiceClient(myBinding, new EndpointAddress(str));

        }

        protected void btnScan_Click(object sender, EventArgs e)
        {
            try
            {
                mBase.LogAudit(this.Page, string.Format("User Initiated scanning of Document"), mSession.UserId, eStatus.CREATED);
                InitializeReader();
                var data = passportReaderService.ScanPassport();
                if (data.SuccessFul)
                {
                    tbDcicPassportNumber.Text = data.DocNumber.Trim();
                    tbDcicPassportName.Text = data.Surname + " " +  data.Forenames;
                }
                else
                {
                    mBase.ShowMsgBox(this.Page, "An error occured: " + HttpUtility.HtmlEncode(data.ResponseMsg), MsgBoxType.Error);
                }

                

            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
            }
        }
    }
}