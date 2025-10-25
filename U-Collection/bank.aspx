<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="bank.aspx.cs" Inherits="Web.bank" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td>
                        <table width="100%">
                            <tr valign="top">
                                <td style="width: 30%">
                                    <asp:Panel ID="Panel3" runat="server" GroupingText="Search">
                                        <table width="100%">
                                            <tr>
                                                <td style="width: 30%">
                                                    <asp:CheckBox ID="chkBank" runat="server" Text="NAME" />
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:TextBox ID="tbsearchBank" Width="240px" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 40%">
                                                    <asp:CheckBox ID="chkCode" runat="server" Text="CODE" />
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:TextBox ID="tbsearchCode" Width="240px" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                        <table width="100%">
                                            <tr>
                                                <td>
                                                    <asp:Button ID="btnsReset" runat="server" Width="124px" Text="Reset" /></td>
                                                <td>
                                                    <asp:Button ID="btnsSearch" runat="server" Width="124px" Text="Search" OnClick="btnsSearch_Click" /></td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                                <td style="width: 70%">
                                    <asp:Panel ID="Panel1" runat="server" GroupingText="Bank">
                                        <table width="100%">
                                            <tr valign="top">
                                                <td style="width: 40%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 40%">CODE
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbBankCode" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">NAME
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbBankName" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">ABBREV
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbBankAbbrev" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td style="width: 40%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 30%">OUR BANK
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:RadioButton ID="rbnOurBank" Width="240px" Text="Yes" runat="server" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">STATUS
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:DropDownList ID="ddlStatus" Width="140px" runat="server">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                    </table>

                                                </td>
                                                <td>
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 20%" align="center">
                                                                <asp:Button ID="btnAdd" runat="server" Width="124px" Text="Add" OnClick="btnAdd_Click" />
                                                            </td>

                                                        </tr>
                                                        <tr>
                                                            <td style="width: 20%" align="center">
                                                                <asp:Button ID="btnDelete" runat="server" Width="124px" Text="Delete" OnClick="btnDelete_Click" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 20%" align="center">
                                                                <asp:Button ID="btnReset" runat="server" Width="124px" Text="Reset" OnClick="btnReset_Click" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                            </tr>

                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="Panel2" runat="server" GroupingText="Bank List">
                            <table width="100%">
                                <tr>
                                    <td>
                                        <asp:GridView ID="gvBanks" runat="server" CellPadding="4" ForeColor="#333333"
                                            Width="100%" AutoGenerateColumns="False"
                                            EmptyDataText="No data found" AllowPaging="True" DataKeyNames="BANKID"
                                            ShowHeaderWhenEmpty="True" OnRowCommand="gvBanks_RowCommand" OnPageIndexChanging="gvBanks_PageIndexChanging">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:ButtonField CommandName="Select" HeaderText="Select" ShowHeader="True"
                                                    Text="Select" />
                                                <asp:BoundField DataField="BANKCODE" HeaderText="BANKCODE" ReadOnly="True"
                                                    SortExpression="BANKCODE" />
                                                <asp:BoundField DataField="BANKNAME" HeaderText="BANKNAME" ReadOnly="True"
                                                    SortExpression="BANKNAME" />
                                                <asp:BoundField DataField="BANKABBREV" HeaderText="BANKABBREV" ReadOnly="True"
                                                    SortExpression="BANKABBREV" />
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

                                    </td>
                                </tr>
                            </table>

                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
