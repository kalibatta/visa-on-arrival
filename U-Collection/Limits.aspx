<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Limits.aspx.cs" Inherits="U_Collection.Limits" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%">
                <tr valign="top">
                    <td style="width: 40%">
                        <asp:Panel ID="Panel3" runat="server" GroupingText="Teller">
                            <table width="100%">
                                <tr>
                                    <td style="width: 20%">BRANCH</td>
                                    <td style="width: 50%">
                                        <asp:DropDownList ID="ddlBranch" runat="server" Width="200px" CssClass="combo">
                                        </asp:DropDownList>

                                    </td>
                                    <td style="width: 40%">
                                        <asp:Button ID="btnSearch" runat="server" Text="Search" Width="100px" OnClick="btnSearch_Click" /></td>
                                </tr>
                            </table>
                            <br />
                            <br />
                            <asp:GridView ID="gvUser" runat="server" CellPadding="4" ForeColor="#333333"
                                Width="100%" AutoGenerateColumns="False" DataKeyNames="USERID" OnRowCommand="gvUser_RowCommand" OnPageIndexChanging="gvUser_PageIndexChanging"
                                EmptyDataText="No data found" AllowPaging="True"
                                ShowHeaderWhenEmpty="True" PageSize="20">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:ButtonField CommandName="Select" HeaderText="VIEW" ShowHeader="True"
                                        Text="view" />
                                    <asp:TemplateField HeaderText="NAME" SortExpression="SURNAME">
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("SURNAME") %>'></asp:Label>
                                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("OTHERNAMES") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="BRANCH.BRANCHNAME" HeaderText="BRANCH" ReadOnly="True"
                                        SortExpression="BRANCHID" />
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
                    <td style="width: 60%">
                        <table width="100%">
                            <tr>
                                <td>
                                    <asp:Panel ID="Panel2" runat="server" GroupingText="Teller Limit Details">
                                        <table width="100%">
                                            <tr valign="top">
                                                <td style="width: 45%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 30%">LOWER
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbLowerlimit" Width="200px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">UPPER</td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbUpperLimit" Width="200px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%"></td>
                                                            <td style="width: 60%"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td style="width: 45%">
                                                    <table width="100%">

                                                        <tr>
                                                            <td style="width: 30%">CURRENCY</td>
                                                            <td style="width: 60%">
                                                                <asp:DropDownList ID="ddlCurrency" runat="server" Width="200px" CssClass="combo">
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">ACCOUNT</td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbAccount" Width="200px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%"></td>
                                                            <td style="width: 60%">&nbsp;</td>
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
                            </tr>
                            <tr>
                                <td>
                                    <br />
                                    <asp:Panel ID="pnlLimits" runat="server" GroupingText="Teller Limit summary">
                                        <asp:GridView ID="gvLimits" runat="server" CellPadding="4" ForeColor="#333333" OnRowCommand="gvLimits_RowCommand" OnPageIndexChanging="gvLimits_PageIndexChanging"
                                            Width="100%" AutoGenerateColumns="False" DataKeyNames="LIMITID" AllowPaging="True" PageSize="15"
                                            ShowHeaderWhenEmpty="True">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:ButtonField CommandName="Select" HeaderText="VIEW" ShowHeader="True"
                                                    Text="view" />
                                                <asp:BoundField DataField="LOWER" HeaderText="LOWER" ReadOnly="True"
                                                    SortExpression="LOWER" DataFormatString="{0:#,##0.00}" />
                                                <asp:BoundField DataField="UPPER" HeaderText="UPPER" ReadOnly="True"
                                                    SortExpression="UPPER" DataFormatString="{0:#,##0.00}" />
                                                <asp:BoundField DataField="CURRENCY.CURRENCYCODE" HeaderText="CURRENCY" ReadOnly="True"
                                                    SortExpression="CURRENCY.CURRENCYCODE" />
                                                <asp:BoundField DataField="ACCOUNT" HeaderText="ACCOUNT" ReadOnly="True"
                                                    SortExpression="ACCOUNT" />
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
                                        <asp:HiddenField ID="hfUserId" runat="server" />
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
