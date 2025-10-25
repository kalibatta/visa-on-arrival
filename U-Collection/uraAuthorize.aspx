<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="uraAuthorize.aspx.cs" Inherits="U_Collection.uraAuthorize" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type='text/javascript' language='javascript'> 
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
                    <td>
                        <table width="100%">
                            <tr valign="top">
                                <td style="width: 30%">
                                    <asp:Panel ID="Panel3" runat="server" GroupingText="Search filter">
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
                                                                <asp:CheckBox ID="chkDate"  Checked="true" Enabled="false" runat="server" Text="PAY. DATE" />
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
                                <td style="width: 70%" valign="top">
                                    <asp:Panel ID="Panel1" runat="server" GroupingText="Details">
                                        <asp:MultiView ID="mvTransactionDetails" ActiveViewIndex="0" runat="server">
                                            <asp:View ID="vDetails" runat="server"> 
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
                                                                                    <asp:DropDownList ID="ddlnotifyDestBank" Width="90%" runat="server">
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
                                                                    <td style="width: 30%" align="left">
                                                                        <asp:HiddenField ID="hfpaymentId" runat="server" />
                                                                    </td>
                                                                    <td style="width: 70%" align="right">
                                                                        <asp:Button ID="btnAuthorize" Width="100px" runat="server" Text="Authorize" OnClick="btnAuthorize_Click" /></td>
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
                                    </asp:Panel>
                                </td>
                            </tr>

                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="Panel2" runat="server" GroupingText="Transactions">
                            <asp:GridView ID="gvTransactions" runat="server" CellPadding="4" ForeColor="#333333"
                                Width="100%" AutoGenerateColumns="False" AllowPaging="True" DataKeyNames="PAYMENTID" ShowHeaderWhenEmpty="True"
                                OnRowCommand="gvTransactions_RowCommand" OnPageIndexChanging="gvTransactions_PageIndexChanging">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:ButtonField CommandName="Select" ShowHeader="True"
                                        Text="Select" />
                                    <asp:BoundField DataField="BANK_REFERENCE" HeaderText="REFERENCE" ReadOnly="True"
                                        SortExpression="BANK_REFERENCE" />
                                    <asp:BoundField DataField="PRN" HeaderText="PRN" ReadOnly="True"
                                        SortExpression="PRN" />
                                    <asp:BoundField DataField="AMOUNT_PAID" HeaderText="AMOUNT" ReadOnly="True"
                                        SortExpression="AMOUNT_PAID" DataFormatString="{0:#,##0.00}" />
                                    <asp:BoundField DataField="CUSTOMER_NAME" HeaderText="CUSTOMER NAME" ReadOnly="True"
                                        SortExpression="CUSTOMER_NAME" />
                                    <asp:BoundField DataField="CHEQUENO" HeaderText="CHEQUE" ReadOnly="True"
                                        SortExpression="CHEQUENO" />
                                    <asp:BoundField DataField="CHQ_BANK" HeaderText="BANK" ReadOnly="True"
                                        SortExpression="CHQ_BANK" />
                                    <asp:BoundField DataField="CHQ_BRANCH" HeaderText="BRANCH" ReadOnly="True"
                                        SortExpression="CHQ_BRANCH" />
                                    <asp:BoundField DataField="STATUS" HeaderText="STATUS" ReadOnly="True"
                                        SortExpression="STATUS" />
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
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
