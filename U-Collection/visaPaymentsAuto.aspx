<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="visaPaymentsAuto.aspx.cs" Inherits="U_Collection.visaPaymentsAuto" %>

<%@ Register Assembly="PdfViewer" Namespace="PdfViewer" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" src="https://orientbank.test.gateway.mastercard.com/checkout/version/40/checkout.js"
        data-error="errorCallback"
        data-cancel="cancelCallback"
        data-complete="completeCallback">
    </script> 

    <script type="text/javascript"> 

        function cancelCallback() {
            console.log('Payment cancelled'); 
            $("#<%= btnGwCancek.ClientID %>").click();
        }

        function errorCallback(err) {
            console.log('errorCallback:-');
            console.log(err); 
            $("#<%= hfErrorObject.ClientID %>").val(JSON.stringify(err));
            $("#<%= btnGwError.ClientID %>").click();
        }

        function completeCallback(res, sess) {

            console.log('completeCallback:- res:');
            console.log(res);
            console.log('  sess:');
            console.log(sess);
            $("#<%= hfCompleteResult.ClientID %>").val(res);
            $("#<%= hfCompleteSession.ClientID %>").val(sess); 
            $("#<%= btnGwSuccess.ClientID %>").click();
        }
    </script>


    <style type="text/css">
        .auto-style1 {
            width: 168%;
        }
    </style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%">
                <tr valign="top">
                    <td style="width: 30%">
                        <table width="100%">
                            <tr>
                                <td>
                                    <asp:Panel ID="Panel2" runat="server" GroupingText="Search filter">
                                        <table width="100%">
                                            <tr valign="top">
                                                <td style="width: 50%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 30%">
                                                                <asp:CheckBox ID="chkPRN" runat="server" Text="PRN" />
                                                            </td>
                                                            <td style="width: 70%">
                                                                <asp:TextBox ID="tbfilterPRN" Width="95%" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">
                                                                <asp:CheckBox ID="chkReference" runat="server" Text="REFERENCE" />
                                                            </td>
                                                            <td style="width: 70%">
                                                                <asp:TextBox ID="tbfilterReference" Width="95%" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 30%">
                                                                <asp:CheckBox ID="chkDate" Checked="true" Enabled="false" runat="server" Text="PAY. DATE" />
                                                            </td>
                                                            <td style="width: 35%">
                                                                <asp:TextBox ID="tbfilterfromDate" Width="80%" CssClass="date" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td style="width: 35%">
                                                                <asp:TextBox ID="tbfiltertoDate" Width="90%" CssClass="date" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">
                                                                <asp:CheckBox ID="chkAmount" runat="server" Text="AMOUNT" />
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="tbfilterfromAmount" Width="80%" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="tbfiltertoAmount" Width="90%" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <table width="100%">
                                                        <tr>
                                                            <td align="center" style="width: 33%">&nbsp;</td>
                                                            <td>
                                                                <asp:Button ID="btnReset" Width="100px" runat="server" Text="Reset" OnClick="btnReset_Click" />
                                                            </td>
                                                            <td align="center" style="width: 33%">
                                                                <asp:Button ID="btnSearch" Width="100px" runat="server" Text="Search" OnClick="btnSearch_Click" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>

                                        </table>

                                    </asp:Panel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Panel ID="Panel1" runat="server" GroupingText="Search Results">
                                        <table width="100%">
                                            <tr>
                                                <td>
                                                    <asp:GridView ID="gvTransactions" runat="server" CellPadding="4" ForeColor="#333333"
                                                        Width="100%" AutoGenerateColumns="False"
                                                        AllowPaging="True" DataKeyNames="TRANSACTIONID"
                                                        OnPageIndexChanging="gvTransactions_PageIndexChanging"
                                                        OnRowCommand="gvTransactions_RowCommand" OnRowDataBound="gvTransactions_RowDataBound"
                                                        ShowHeaderWhenEmpty="True">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:ButtonField CommandName="Select" ShowHeader="True" Text="Print" />
                                                            <%--<asp:ButtonField CommandName="Status" ShowHeader="True" Text="Status" />--%>
                                                            <asp:BoundField DataField="PRN" HeaderText="PRN" ReadOnly="True" SortExpression="PRN" />
                                                            <asp:BoundField DataField="AMOUNT_PAID" HeaderText="AMOUNT" ReadOnly="True" SortExpression="AMOUNT_PAID" />
                                                            <asp:BoundField DataField="STATUS" HeaderText="STATUS" ReadOnly="True" SortExpression="STATUS" />
                                                        </Columns>
                                                        <EditRowStyle BackColor="#2461BF" />
                                                        <EmptyDataTemplate>
                                                            NO RECORDS FOUND
                                                        </EmptyDataTemplate>
                                                        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                        <RowStyle BackColor="#EFF3FB" />
                                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                    </asp:GridView>

                                                </td>
                                            </tr>
                                        </table>

                                    </asp:Panel>
                                    <asp:HiddenField ID="hfCompleteSession" runat="server" />
                                    <asp:HiddenField ID="HiddenField1" runat="server" />
                                    <asp:HiddenField ID="HiddenField6" runat="server" />
                                    <asp:HiddenField ID="hfpaymentId" runat="server" />
                                    <asp:HiddenField ID="hfCompleteResult" runat="server" />
                                    <asp:HiddenField ID="hfErrorObject" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="width: 60%">
                        <table width="100%">
                            <tr>
                                <td>

                                    <asp:MultiView ID="mvURApayments" runat="server" ActiveViewIndex="0">
                                        <asp:View ID="vNewPayment" runat="server">
                                            <asp:Panel ID="pnlNewPayment" runat="server" GroupingText="PROCESS NEW PAYMENT">
                                                <asp:Label ID="tbResponse" runat="server" Text=""></asp:Label>
                                                <table width="100%"> 
                                                    <tr>
                                                        <td>
                                                            <asp:MultiView ID="mvPaymentDetails" runat="server">
                                                                <asp:View ID="step1" runat="server">
                                                                    <table width="100%">
                                                                        <tr valign="top">
                                                                            <td style="width: 70%">
                                                                                <table width="100%">
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <b>PAYMENT details</b><hr />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">DOCUMENT NO</td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:TextBox ID="tbDcicPassportNumber" Width="60%" runat="server"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator20" runat="server" ValidationGroup="form1" ErrorMessage="*" ControlToValidate="tbDcicPassportNumber" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                             
                                                                                            <asp:Button ID="btnScan" runat="server" Text="Scan" Width="65px" OnClick="btnScan_Click" />

                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">DOCUMENT NAME</td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:TextBox ID="tbDcicPassportName" Width="80%" runat="server"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator21" runat="server" ValidationGroup="form1" ErrorMessage="*" ControlToValidate="tbDcicPassportName" ForeColor="Red"></asp:RequiredFieldValidator>

                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">COUNTRY</td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:DropDownList ID="ddlDcicPassportCountry" Width="80%" runat="server">
                                                                                                        </asp:DropDownList>
                                                                                           <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" ValidationGroup="form1" ErrorMessage="*" ControlToValidate="ddlDcicPassportCountry" ForeColor="Red"></asp:RequiredFieldValidator>

                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">ENTRY POINT</td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:DropDownList ID="ddlDcicEntryPoint"  Width="80%" runat="server">
                                                                                                        </asp:DropDownList>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator22" runat="server" ValidationGroup="form1" ErrorMessage="*" ControlToValidate="ddlDcicEntryPoint" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                        </td>
                                                                                    </tr>
                                                                                     <tr>
                                                                                        <td style="width: 30%">TAX HEAD</td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:DropDownList ID="ddlDcicPaymentType" AutoPostBack="true" Width="80%" runat="server" OnSelectedIndexChanged="ddlDcicPaymentType_SelectedIndexChanged" >
                                                                                                        </asp:DropDownList>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ValidationGroup="form1" ErrorMessage="*" ControlToValidate="ddlDcicPaymentType" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">AMOUNT</td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:TextBox ID="tbDcicAmount" Width="80%" runat="server" Enabled="false"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ValidationGroup="form1" ErrorMessage="*" ControlToValidate="tbDcicAmount" ForeColor="Red"></asp:RequiredFieldValidator>

                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">CURRENCY</td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:TextBox ID="tbDcicCurrency" Width="80%" runat="server" Enabled="false"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ValidationGroup="form1" ErrorMessage="*" ControlToValidate="tbDcicCurrency" ForeColor="Red"></asp:RequiredFieldValidator>

                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">
                                                                                            
                                                                                        </td>
                                                                                        <td style="width: 70%">
                                                                                          
                                                                                            <asp:Label ID="errorstep1" runat="server" Text=""></asp:Label>
                                                                                          
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">
                                                                                           
                                                                                        </td>
                                                                                        <td style="width: 70%">
                                                                                            &nbsp;</td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">&nbsp;</td>
                                                                                        <td style="width: 70%">&nbsp;</td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <table width="100%">
                                                                                                <tr>
                                                                                                    <td align="left">
                                                                                                        <asp:Button ID="Button2" Width="100px" runat="server" Text="Cancel" OnClick="btnCancel_Click" /></td>
                                                                                                    <td align="right">
                                                                                                        <asp:Button ID="btnCreatePrn" Width="100px" ValidationGroup="form1" runat="server" Text="Create PRN" OnClick="btnCreatePrn_Click" /></td>
                                                                                                </tr>
                                                                                            </table>

                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <div style="display:none"> 
                                                                                                <table class="auto-style1">
                                                                                                    <tr>
                                                                                                        <td align="left">
                                                                                                            <asp:Button ID="Button4" Width="100px" runat="server" Text="GateWay" OnClick="btnGateWay_Click"/></td>
                                                                                                        <td align="right">
                                                                                                            <asp:Button ID="Button5" Width="100px" runat="server" Text="NotifyURA" OnClick="btnNotifyURA_Click"/></td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td align="left">
                                                                                                            <asp:Button ID="Button6" runat="server" Text="GwError" Width="100px" OnClick="btnGwError_Click" />
                                                                                                        </td>
                                                                                                        <td align="right">
                                                                                                            <asp:Button ID="Button7" runat="server" Text="GwCancek" Width="100px" OnClick="btnGwCancek_Click" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td align="left">
                                                                                                            <asp:Button ID="Button8" runat="server" Text="GwSuccess" Width="100px" OnClick="btnGwSuccess_Click" />
                                                                                                        </td>
                                                                                                        <td align="right">
                                                                                                            <asp:Button ID="Button9" runat="server"  Text="RecieptPrint" Width="100px" OnClick="btnRecieptPrint_Click" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </div>
                                                                                            
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">&nbsp;</td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                            <td>
                                                                                &nbsp;</td>
                                                                        </tr>
                                                                    </table>
                                                                </asp:View>
                                                                <asp:View ID="step2" runat="server">
                                                                    <table width="100%">
                                                                        <tr valign="top">
                                                                            <td style="width: 50%">
                                                                                <table width="100%">
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <br />
                                                                                            <b>PRN details</b><hr />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">PRN </td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:TextBox ID="tbPRN" Width="80%" runat="server" ReadOnly="True" Enabled="False"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="tbPRN" ForeColor="Red"></asp:RequiredFieldValidator></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>CUSTOMER NAME </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="tbName" Width="80%" runat="server" ReadOnly="True" Enabled="False"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ValidationGroup="form" ControlToValidate="tbName" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>COIN(TIN) </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="tbTIN" Width="80%" runat="server" ReadOnly="True" Enabled="False"></asp:TextBox>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left">AMOUNT DUE </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="tbAmountDue" Width="80%" runat="server" ReadOnly="True" Enabled="False"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="*" ValidationGroup="form" ControlToValidate="tbAmountDue" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                        </td>
                                                                                    </tr>
                                                                                    
                                                                                    <tr>
                                                                                        <td>REG DATE </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="tbRegdate" Width="80%" runat="server" ReadOnly="True" Enabled="False"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="*" ValidationGroup="form" ControlToValidate="tbRegdate" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>EXPIRE DATE </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="tbExpiredate" Width="80%" runat="server" ReadOnly="True" Enabled="False"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="*" ValidationGroup="form" ControlToValidate="tbExpiredate" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>STATUS </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="tbStatus" Width="20%" runat="server" ForeColor="White" ReadOnly="True" Enabled="False">
                                                                                            </asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="*" ValidationGroup="form" ControlToValidate="tbStatus" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                            <asp:Label ID="tbStatusDesc" Width="60%" runat="server" ForeColor="White"></asp:Label>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>VALUE DATE 
                                                                                            </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="tbValueDate" Width="80%" runat="server"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="tbValueDate" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                            <td style="width: 50%">
                                                                                <table width="100%">
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <br />
                                                                                            <b>PASSPORT details</b><hr />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">DOCUMENT NO</td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:TextBox ID="tbPassportNo" Width="80%" runat="server"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="tbPassportNo" ForeColor="Red"></asp:RequiredFieldValidator>

                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">DOCUMENT NAME</td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:TextBox ID="tbPassportName" Width="80%" runat="server"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="tbPassportName" ForeColor="Red"></asp:RequiredFieldValidator>

                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">COUNTRY</td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:TextBox ID="tbPassportCountry" Width="80%" runat="server"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator19" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="tbPassportCountry" ForeColor="Red"></asp:RequiredFieldValidator>

                                                                                        </td>
                                                                                    </tr>
                                                                                       <tr>
                                                                                        <td style="width: 30%">ENTRY POINT</td>
                                                                                        <td style="width: 70%">
                                                                                              <asp:TextBox ID="tbEntryPoint" Width="80%" runat="server"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ValidationGroup="form1" ErrorMessage="*" ControlToValidate="tbEntryPoint" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                        </td>
                                                                                    </tr>
                                                                                     <tr>
                                                                                        <td style="width: 30%">TAX HEAD</td>
                                                                                        <td style="width: 70%">
                                                                                             <asp:TextBox ID="tbPaymentType" Width="80%" runat="server"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ValidationGroup="form1" ErrorMessage="*" ControlToValidate="tbPaymentType" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">CURRENCY</td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:TextBox ID="tbCurrency" Width="80%" runat="server" Enabled="false"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ValidationGroup="form1" ErrorMessage="*" ControlToValidate="tbCurrency" ForeColor="Red"></asp:RequiredFieldValidator>

                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">AMOUNT</td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:TextBox ID="tbAmount" Width="80%" runat="server" Enabled="false"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ValidationGroup="form1" ErrorMessage="*" ControlToValidate="tbAmount" ForeColor="Red"></asp:RequiredFieldValidator>

                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">TOTAL AMOUNT</td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:TextBox ID="tbCharges" Width="80%" runat="server" Enabled="false"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator23" runat="server" ValidationGroup="form1" ErrorMessage="*" ControlToValidate="tbCharges" ForeColor="Red"></asp:RequiredFieldValidator>

                                                                                        </td>
                                                                                    </tr>
                                                                                    
                                                                                    <tr>
                                                                                        <td align="left">CONFIRM AMOUNT</td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="tbAmountAPaid" Width="80%" runat="server"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="tbAmountAPaid" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                            <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="tbAmountAPaid" ValidationGroup="form"
                                                                                                ControlToCompare="tbCharges" Operator="Equal" Type="String"
                                                                                                ErrorMessage="Invalid Amount" ForeColor="OrangeRed"></asp:CompareValidator>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 30%">&nbsp;</td>
                                                                                        <td style="width: 70%">&nbsp;</td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <table width="100%">
                                                                                                <tr>
                                                                                                    <td align="left">
                                                                                                        <asp:Button ID="btnCancel" Width="100px" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
                                                                                                        <asp:HiddenField ID="hfUraPaymentTypeCode" runat="server" />
                                                                                                    </td>
                                                                                                    <td align="right">
                                                                                                        <asp:Button ID="btnSubmit" Width="100px" ValidationGroup="form" runat="server" Text="Pay" OnClick="btnSubmit_Click" /></td>
                                                                                                </tr>
                                                                                            </table>

                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <div style="display:none"> 
                                                                                                <table class="auto-style1">
                                                                                                    <tr>
                                                                                                        <td align="left">
                                                                                                            <asp:Button ID="btnGateWay" Width="100px" runat="server" Text="GateWay" OnClick="btnGateWay_Click"/></td>
                                                                                                        <td align="right">
                                                                                                            <asp:Button ID="btnNotifyURA" Width="100px" runat="server" Text="NotifyURA" OnClick="btnNotifyURA_Click"/></td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td align="left">
                                                                                                            <asp:Button ID="btnGwError" runat="server" Text="GwError" Width="100px" OnClick="btnGwError_Click" />
                                                                                                        </td>
                                                                                                        <td align="right">
                                                                                                            <asp:Button ID="btnGwCancek" runat="server" Text="GwCancek" Width="100px" OnClick="btnGwCancek_Click" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td align="left">
                                                                                                            <asp:Button ID="btnGwSuccess" runat="server" Text="GwSuccess" Width="100px" OnClick="btnGwSuccess_Click" />
                                                                                                        </td>
                                                                                                        <td align="right">
                                                                                                            <asp:Button ID="btnRecieptPrint" runat="server"  Text="RecieptPrint" Width="100px" OnClick="btnRecieptPrint_Click" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </div> 
                                                                                            
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </asp:View>
                                                            </asp:MultiView>


                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </asp:View>
                                        <asp:View ID="vprintReciept" runat="server">
                                            <table width="100%">
                                                <tr>
                                                    <td>
                                                        <asp:Button ID="Button1" runat="server" Width="100px" Text="Back" OnClick="btnBack_Click" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="Panel4" runat="server" GroupingText="Print reciept">
                                                            <table width="100%">
                                                                <tr valign="top">
                                                                    <td style="width: 50%">
                                                                        <table width="100%">
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">PRN </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctPRN" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">CUSTOMER NAME </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctName" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">COIN (TIN) </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctTIN" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">AMOUNT DUE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctAmountDue" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">AMOUNT PAID </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctAmountPaid" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">REG DATE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctRegDate" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">EXPIRE DATE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctExpireDate" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">VALUE DATE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctValueDate" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                    <td style="width: 50%">
                                                                        <table width="100%">
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">STATUS </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctStatus" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">DOCUMENT NO</td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctPassportNo" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">DOCUMENT NAME</td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctPassportName" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">ENTRY POINT</td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctEntryPoint" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">TAX HEAD</td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctPaymentType" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr> 
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">PAYMENT DATE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctPayDate" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">REFERENCE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctBankRef" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                             <tr>
                                                                                <td style="width: 30%" align="left">ORDER STATUS </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctOrderStatus" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                             <tr>
                                                                                <td style="width: 30%" align="left">ACQUIRER MASSAGE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctAcquirerMessage" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                             <tr>
                                                                                <td style="width: 30%" align="left">RECEIPT </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctRecieptNo" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left"></td>
                                                                                <td style="width: 70%" align="right">
                                                                                    <asp:Button ID="btnPrint" Width="100px" runat="server" Text="Print" OnClick="btnPrint_Click" /></td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                            </table>

                                        </asp:View>
                                    </asp:MultiView>

                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
