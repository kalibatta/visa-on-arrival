<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="uraPayments.aspx.cs" Inherits="U_Collection.uraPayments" %>

<%@ Register Assembly="PdfViewer" Namespace="PdfViewer" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

    <script type='text/javascript' language='javascript'>
        function ValidateCheque() {

            var list = document.getElementById("<%=rbnPayType.ClientID%>"); //Client ID of the radiolist
            var inputs = list.getElementsByTagName("input");
            var selected;
            for (var i = 0; i < inputs.length; i++) {
                if (inputs[i].checked) {
                    selected = inputs[i];
                    break;
                }
            }
            if (selected) {
                alert(selected.value);
            }
        }

        function checkAll(chk) {
            var gdv = document.getElementById('<%= gvUploadData.ClientID %>');
            var chks = gdv.getElementsByTagName("input");
            for (var i = 0; i < chks.length; i++) {
                if (chks[i].type == 'checkbox' && chks[i] != chk) {
                    var elem = document.getElementById(chks[i].id);
                    elem.checked = chk.checked;
                }
            }
            return false;
        }

    </script>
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
                                                        AllowPaging="True" DataKeyNames="PAYMENTID"
                                                        OnPageIndexChanging="gvTransactions_PageIndexChanging"
                                                        OnRowCommand="gvTransactions_RowCommand" OnRowDataBound="gvTransactions_RowDataBound"
                                                        ShowHeaderWhenEmpty="True">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:ButtonField CommandName="Select" ShowHeader="True" Text="Print" />
                                                            <%--<asp:ButtonField CommandName="Status" ShowHeader="True" Text="Status" />--%>
                                                            <asp:BoundField DataField="PRN" HeaderText="PRN" ReadOnly="True" SortExpression="PRN" />
                                                            <asp:BoundField DataField="AMOUNT_PAID" HeaderText="AMOUNT" ReadOnly="True" SortExpression="AMOUNT_PAID" />
                                                            <asp:BoundField DataField="STATUS"  HeaderText="STATUS" ReadOnly="True" SortExpression="STATUS" />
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
                                                <table width="100%">
                                                    <tr>
                                                        <td>
                                                            <table width="100%">
                                                                <tr align="left">
                                                                    <td style="width: 10%">Enter PRN </td>
                                                                    <td style="width: 30%">
                                                                        <asp:TextBox ID="tbSearchPRN" Width="80%" runat="server"></asp:TextBox></td>
                                                                    <td style="width: 10%">
                                                                        <asp:Button ID="btnAdd" Width="100px" runat="server" Text="Search" OnClick="btnAdd_Click" />
                                                                    </td>
                                                                    <td>
                                                                        <asp:HiddenField ID="hfpaymentId" runat="server" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                            <hr />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:MultiView ID="mvPaymentDetails" runat="server">
                                                                <asp:View ID="vDetails" runat="server">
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
                                                                                        <td align="left">AMOUNT PAID </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="tbAmountAPaid" Width="80%" runat="server"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="tbAmountAPaid" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                            <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="tbAmountAPaid" ValidationGroup="form"
                                                                                                ControlToCompare="tbAmountDue" Operator="Equal" Type="String"
                                                                                                ErrorMessage="Invalid Amount" ForeColor="OrangeRed"></asp:CompareValidator>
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
                                                                                        <td>VALUE DATE </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="tbValueDate" Width="80%" runat="server"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="tbValueDate" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>PAYMENT TYPE </td>
                                                                                        <td>
                                                                                            <asp:RadioButtonList ID="rbnPayType" runat="server" Width="90%" RepeatColumns="3" RepeatDirection="Horizontal"
                                                                                                AutoPostBack="true" OnSelectedIndexChanged="rbnPayType_SelectedIndexChanged">
                                                                                            </asp:RadioButtonList>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" ValidationGroup="form" runat="server" ErrorMessage="*" ControlToValidate="rbnPayType" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <br />
                                                                                            <b>Cheque details</b>
                                                                                            <hr />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>CHEQUE </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="tbCheque" Width="80%" runat="server"></asp:TextBox>
                                                                                            <asp:CustomValidator ID="CustomValidator1" runat="server"
                                                                                                OnServerValidate="ValidateCheque"
                                                                                                ControlToValidate="tbCheque" ValidationGroup="form"
                                                                                                ErrorMessage="Invalid" ForeColor="Red">
                                                                                            </asp:CustomValidator>
                                                                                        </td>
                                                                                    </tr>

                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <table width="100%">
                                                                                                <tr>
                                                                                                    <td style="width: 10%">BANK </td>
                                                                                                    <td style="width: 40%">
                                                                                                        <asp:DropDownList ID="ddlDestBank" AutoPostBack="true" Width="80%" runat="server" OnSelectedIndexChanged="ddlDestBank_SelectedIndexChanged">
                                                                                                        </asp:DropDownList>
                                                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="ddlDestBank" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                                    </td>
                                                                                                    <td style="width: 10%">BRANCH </td>
                                                                                                    <td style="width: 40%">
                                                                                                        <asp:DropDownList ID="ddlDestBranch" Width="80%" runat="server">
                                                                                                        </asp:DropDownList>
                                                                                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ErrorMessage="*" ValidationGroup="form" ControlToValidate="ddlDestBranch" ForeColor="Red"></asp:RequiredFieldValidator>--%>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                            <td style="width: 50%">
                                                                                <table width="100%">
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <br />
                                                                                            <b>Debit information</b>
                                                                                            <hr />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <table width="100%">
                                                                                                <tr>
                                                                                                    <td style="width: 10%">ACCOUNT</td>
                                                                                                    <td style="width: 50%">
                                                                                                        <asp:TextBox ID="tbDebitAccount" Width="80%" runat="server"></asp:TextBox>
                                                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ErrorMessage="*" ValidationGroup="form" ControlToValidate="tbDebitAccount" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                                    </td>
                                                                                                    <td style="width: 10%">BRANCH</td>
                                                                                                    <td style="width: 30%">
                                                                                                        <asp:DropDownList ID="ddlDebitBranch" Width="80%" runat="server">
                                                                                                        </asp:DropDownList>
                                                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ErrorMessage="*" ValidationGroup="form" ControlToValidate="ddlDebitBranch" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td style="width: 10%">CURRENCY</td>
                                                                                                    <td style="width: 40%">
                                                                                                        <asp:DropDownList ID="ddlDebitCurrency" Width="80%" runat="server" OnSelectedIndexChanged="ddlDebitCurrency_SelectedIndexChanged">
                                                                                                        </asp:DropDownList>
                                                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="ddlDebitCurrency" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                                    </td>
                                                                                                    <td style="width: 10%">RATE</td>
                                                                                                    <td style="width: 40%">
                                                                                                        <asp:TextBox ID="tbDebitRate" Width="80%" runat="server"></asp:TextBox>
                                                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ErrorMessage="*" ValidationGroup="form" ControlToValidate="tbDebitRate" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 17%">AMOUNT</td>
                                                                                        <td style="width: 83%">
                                                                                            <asp:TextBox ID="tbDebitAmount" Width="80%" runat="server"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="tbDebitAmount" ForeColor="Red"></asp:RequiredFieldValidator>

                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <br />
                                                                                            <b>Credit information</b>
                                                                                            <hr />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <table width="100%">
                                                                                                <tr>
                                                                                                    <td style="width: 10%">ACCOUNT</td>
                                                                                                    <td style="width: 50%">
                                                                                                        <asp:TextBox ID="tbCreditAccount" Width="80%" runat="server"></asp:TextBox>
                                                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="tbCreditAccount" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                                    </td>
                                                                                                    <td style="width: 10%">BRANCH</td>
                                                                                                    <td style="width: 30%">
                                                                                                        <asp:DropDownList ID="ddlCreditBranch" Width="80%" runat="server">
                                                                                                        </asp:DropDownList>
                                                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator19" runat="server" ErrorMessage="*" ValidationGroup="form" ControlToValidate="ddlCreditBranch" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td style="width: 10%">CURRENCY</td>
                                                                                                    <td style="width: 40%">
                                                                                                        <asp:DropDownList ID="ddlCreditCurrency" Width="80%" runat="server" OnSelectedIndexChanged="ddlCreditCurrency_SelectedIndexChanged">
                                                                                                        </asp:DropDownList>
                                                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator20" ValidationGroup="form" runat="server" ErrorMessage="*" ControlToValidate="ddlCreditCurrency" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                                    </td>
                                                                                                    <td style="width: 10%">RATE</td>
                                                                                                    <td style="width: 40%">
                                                                                                        <asp:TextBox ID="tbCreditRate" Width="80%" runat="server"></asp:TextBox>
                                                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator21" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="tbCreditRate" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>AMOUNT</td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="tbCreditAmount" Width="80%" runat="server"></asp:TextBox>
                                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator22" ValidationGroup="form" runat="server" ErrorMessage="*" ControlToValidate="tbCreditAmount" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <br />
                                                                                            <b>Commission information</b>
                                                                                            <hr />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <table width="100%">
                                                                                                <tr>
                                                                                                    <td style="width: 10%">ACCOUNT</td>
                                                                                                    <td style="width: 50%">
                                                                                                        <asp:TextBox ID="tbComAccount" Width="80%" runat="server"></asp:TextBox>
                                                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator23" ValidationGroup="form" runat="server" ErrorMessage="*" ControlToValidate="tbComAccount" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                                    </td>
                                                                                                    <td style="width: 10%">BRANCH</td>
                                                                                                    <td style="width: 30%">
                                                                                                        <asp:DropDownList ID="ddlComBranch" Width="80%" runat="server">
                                                                                                        </asp:DropDownList>
                                                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator24" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="ddlComBranch" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td style="width: 10%">AMOUNT</td>
                                                                                                    <td style="width: 40%">
                                                                                                        <asp:TextBox ID="tbComAmount" Width="80%" runat="server"></asp:TextBox>
                                                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator25" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="tbComAmount" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                                    </td>
                                                                                                    <td style="width: 10%">WAIVED</td>
                                                                                                    <td style="width: 40%">
                                                                                                        <asp:CheckBox ID="chkComWaived" runat="server" Text="Yes" OnCheckedChanged="chkComWaived_CheckedChanged" />
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                    </tr>
                                                                                    <tr>

                                                                                        <td colspan="2">
                                                                                            <table width="100%">
                                                                                                <tr>
                                                                                                    <td style="width: 10%">TAX</td>
                                                                                                    <td style="width: 30%">
                                                                                                        <asp:TextBox ID="tbExciseDuty" Width="80%" runat="server"></asp:TextBox>
                                                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ValidationGroup="form" runat="server" ErrorMessage="*" ControlToValidate="tbExciseDuty" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                                    </td>
                                                                                                    <td style="width: 20%">TAX ACC</td>
                                                                                                    <td style="width: 40%">
                                                                                                        <asp:TextBox ID="tbExciseDutyAccount" Width="80%" runat="server"></asp:TextBox>
                                                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator28" runat="server" ValidationGroup="form" ErrorMessage="*" ControlToValidate="tbExciseDutyAccount" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>&nbsp;</td>
                                                                                        <td>&nbsp;</td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <table width="100%">
                                                                                                <tr>
                                                                                                    <td align="left">
                                                                                                        <asp:Button ID="btnCancel" Width="100px" runat="server" Text="Cancel" OnClick="btnCancel_Click" /></td>
                                                                                                    <td align="right">
                                                                                                        <asp:Button ID="btnSubmit" Width="100px" ValidationGroup="form" runat="server" Text="Submit" OnClick="btnSubmit_Click" /></td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </asp:View>
                                                                <asp:View ID="vPost" runat="server">
                                                                    <table width="100%">
                                                                        <tr>
                                                                            <td>
                                                                                <table width="100%">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <table width="100%">
                                                                                                <tr>
                                                                                                    <td style="width: 50%">

                                                                                                        <asp:Label ID="tbResponse" runat="server" Text=""></asp:Label>

                                                                                                    </td>
                                                                                                    <td style="width: 50%" align="right">
                                                                                                        <asp:Button ID="btnpost" Width="100px" runat="server" Text="Post" OnClick="btnpost_Click" />
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:GridView ID="gvUploadData" runat="server" CellPadding="4" ForeColor="#333333"
                                                                                    Width="100%" AutoGenerateColumns="False"
                                                                                    AllowPaging="True" DataKeyNames="UPLOADID"
                                                                                    OnPageIndexChanging="gvUploadData_PageIndexChanging"
                                                                                    ShowHeaderWhenEmpty="True">
                                                                                    <AlternatingRowStyle BackColor="White" />
                                                                                    <Columns>
                                                                                        <asp:BoundField DataField="SERIAL_N0" HeaderText="NO." ReadOnly="True"
                                                                                            SortExpression="SERIAL_N0" ItemStyle-Width="5%">
                                                                                            <ItemStyle Width="10%" />
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="PRN" HeaderText="PRN" ReadOnly="True"
                                                                                            SortExpression="PRN" ItemStyle-Width="15%">
                                                                                            <ItemStyle Width="15%" />
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="AMOUNT" HeaderText="AMOUNT" ReadOnly="True"
                                                                                            SortExpression="AMOUNT" ItemStyle-Width="15%" DataFormatString="{0:#,##0.00}">
                                                                                            <ItemStyle Width="15%" />
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="RESPMSG" HeaderText="STATUS" ReadOnly="True"
                                                                                            SortExpression="RESPMSG" ItemStyle-Width="30%" ItemStyle-Wrap="false">
                                                                                            <ItemStyle Width="25%" Wrap="False" />
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="NARRATION" HeaderText="REMARKS" ReadOnly="True"
                                                                                            SortExpression="NARRATION" ItemStyle-Width="30%" ItemStyle-Wrap="false">
                                                                                            <ItemStyle Width="30%" Wrap="False" />
                                                                                        </asp:BoundField>
                                                                                        <asp:TemplateField HeaderText="VERIFY" ItemStyle-Width="5%">
                                                                                            <HeaderTemplate>
                                                                                                <asp:CheckBox ID="chkAll" runat="server" onclick="javascript:checkAll(this);" />
                                                                                            </HeaderTemplate>
                                                                                            <ItemTemplate>
                                                                                                <asp:CheckBox ID="chkAuthorize" runat="server" Enabled="true" Checked='<%# Bind("AUTHORIZED") %>' />
                                                                                            </ItemTemplate>
                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                            <ItemStyle HorizontalAlign="Center" />
                                                                                        </asp:TemplateField>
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
                                                                </asp:View>
                                                            </asp:MultiView>


                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </asp:View>
                                        <asp:View ID="vRenotify" runat="server">
                                            <asp:Panel ID="Panel3" runat="server" GroupingText="Re-Notify Payment">
                                                <table width="100%">
                                                    <tr align="center">
                                                        <td>
                                                            <table width="100%">
                                                                <tr>
                                                                    <td style="width: 10%" align="left">
                                                                        <asp:Button ID="Button2" runat="server" Width="100px" Text="Back" OnClick="btnBack_Click" /></td>
                                                                    <td style="width: 90%">URA STATUS:
                                                                <asp:Label ID="tbStatusURA" ForeColor="White" runat="server"></asp:Label></td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <table width="100%">
                                                                <tr valign="top">
                                                                    <td style="width: 50%">
                                                                        <table width="100%">
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">PRN </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbnotifyPRN" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">CUSTOMER NAME </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbnotifyName" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">COIN (TIN) </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbnotifyTIN" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">AMOUNT DUE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbnotifyAmountDue" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">AMOUNT PAID </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbnotifyAmountPaid" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">REG DATE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbnotifyRegDate" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">EXPIRE DATE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbnotifyExpireDate" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>

                                                                        </table>
                                                                    </td>
                                                                    <td style="width: 50%">
                                                                        <table width="100%">
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">STATUS </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbnotifyStatus" Width="80%" runat="server" ForeColor="White" ReadOnly="True" Enabled="False">
                                                                                    </asp:TextBox>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">CHEQUE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbnotifyCheque" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">VALUE DATE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbnotifyValueDate" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td colspan="2">
                                                                                    <table width="100%">
                                                                                        <tr>
                                                                                            <td style="width: 20%">BANK </td>
                                                                                            <td style="width: 30%">
                                                                                                <asp:DropDownList ID="ddlnotifyDestBank" Width="90%" runat="server" OnSelectedIndexChanged="ddlnotifyDestBank_SelectedIndexChanged">
                                                                                                </asp:DropDownList>
                                                                                            </td>
                                                                                            <td style="width: 20%">BRANCH </td>
                                                                                            <td style="width: 30%">
                                                                                                <asp:DropDownList ID="ddlnotifyDestBranch" Width="80%" runat="server">
                                                                                                </asp:DropDownList>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">PAYMENT DATE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbnotifyPayDate" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">REFERENCE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbnotifyBankRef" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left"></td>
                                                                                <td style="width: 70%" align="right">
                                                                                    <asp:Button ID="btnNotify" Width="100px" runat="server" Text="Re-Notify" OnClick="btnNotify_Click" /></td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                            </table>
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
                                                                                <td style="width: 30%" align="left">CHEQUE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctCheque" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 30%" align="left">VALUE DATE </td>
                                                                                <td style="width: 70%">
                                                                                    <asp:TextBox ID="tbrctValueDate" Width="80%" runat="server"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td colspan="2">
                                                                                    <table width="100%">
                                                                                        <tr>
                                                                                            <td style="width: 10%">BANK </td>
                                                                                            <td style="width: 40%">
                                                                                                <asp:DropDownList ID="ddlrctDestBank" Width="80%" runat="server" OnSelectedIndexChanged="ddlrctDestBank_SelectedIndexChanged">
                                                                                                </asp:DropDownList>
                                                                                            </td>
                                                                                            <td style="width: 10%">BRANCH </td>
                                                                                            <td style="width: 40%">
                                                                                                <asp:DropDownList ID="ddlrctDestBranch" Width="80%" runat="server">
                                                                                                </asp:DropDownList>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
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
