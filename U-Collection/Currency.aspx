<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Currency.aspx.cs" Inherits="U_Collection.Currency" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td>
                        <table width="100%">
                            <tr valign="bottom">
                                <td style="width: 30%">
                                    <asp:Panel ID="Panel2" runat="server" GroupingText="Search">
                                        <table width="100%">
                                            <tr>
                                                <td style="width: 20%">NAME
                                                </td>
                                                <td style="width: 70%">
                                                    <asp:TextBox ID="tbNameSearch" Placeholder="Customer Name" CssClass="alphanum" Width="95%" runat="server"></asp:TextBox>
                                                </td>
                                                <td style="width: 10%">
                                                    <asp:Button ID="tbnSearch" runat="server" Text="Search" Width="70px" OnClick="tbnSearch_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                                <td style="width: 70%">
                                    <asp:Panel ID="Panel1" runat="server" GroupingText="Currency Details">
                                        <table width="100%">
                                            <tr valign="top">
                                                <td style="width: 45%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 30%">NAME
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbName" Width="200px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">CODE
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbCode" CssClass="date" Width="200px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">ISO CODE</td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbIsoCode" Width="200px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">UPLOAD CODE</td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbUploadCode" Width="200px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td style="width: 45%">
                                                    <table width="100%">

                                                        <tr>
                                                            <td style="width: 30%">VALUE CAP</td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbValueCap" Width="200px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">EXCHANGE RATE</td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbExchangeRate" Width="200px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">ROUND CENTS</td>
                                                            <td style="width: 60%">
                                                                <asp:CheckBox ID="chkRoundOff" runat="server" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td style="width: 10%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td>
                                                                <asp:Button ID="btnAdd" Width="100px" runat="server" Text="Add" OnClick="btnAdd_Click" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Button ID="btnReset" runat="server" Width="100px" Text="Reset" OnClick="btnReset_Click" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                                <td></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="Panel3" runat="server" GroupingText="Holiday">
                            <asp:GridView ID="gvCurrency" runat="server" CellPadding="4" ForeColor="#333333" OnRowCommand="gvCurrency_RowCommand"
                                OnPageIndexChanging="gvCurrency_PageIndexChanging"
                                Width="100%" AutoGenerateColumns="False" DataKeyNames="CURRENCYID" AllowPaging="True"
                                ShowHeaderWhenEmpty="True">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:ButtonField CommandName="Select" HeaderText="SELECT" ShowHeader="True"
                                        Text="Select" />
                                    <asp:BoundField DataField="CURRENCYNAME" HeaderText="NAME" ReadOnly="True"
                                        SortExpression="CURRENCYNAME" />
                                    <asp:BoundField DataField="CURRENCYCODE" HeaderText="CODE" ReadOnly="True"
                                        SortExpression="CURRENCYCODE" />
                                    <asp:BoundField DataField="ISOCODE" HeaderText="ISO CODE"
                                        ReadOnly="True" SortExpression="ISOCODE" />
                                    <asp:BoundField DataField="UPLOADCODE" HeaderText="UPLOAD CODE" ReadOnly="True"
                                        SortExpression="UPLOADCODE" />
                                    <asp:BoundField DataField="VALUECAP" HeaderText="VALUE CAP"
                                        ReadOnly="True" SortExpression="VALUECAP" DataFormatString="{0:#,##0.00}" />
                                    <asp:BoundField DataField="EXCHANGERATE" HeaderText="EXCHANGE RATE"
                                        ReadOnly="True" SortExpression="EXCHANGERATE" DataFormatString="{0:#,##0.00}" />
                                    <asp:CheckBoxField DataField="ROUNDCENTS" HeaderText="ROUND CENTS"
                                        ReadOnly="True" SortExpression="ROUNDCENTS" />
                                </Columns>
                                <EditRowStyle BackColor="#2461BF" />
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
