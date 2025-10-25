<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="branch.aspx.cs" Inherits="Web.branch" %>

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
                                                    <asp:CheckBox ID="chkBank" runat="server" Text="BANK" />
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:DropDownList ID="ddlSearchBank" Width="80%" runat="server">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 40%">
                                                    <asp:CheckBox ID="chkBranch" runat="server" Text="BRANCH" />
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:TextBox ID="tbSearchBranch" Width="80%" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                        <table width="100%">
                                            <tr>
                                                <td>
                                                    <asp:Button ID="btnsReset" runat="server" Width="124px" Text="Reset" OnClick="btnsReset_Click" /></td>
                                                <td>
                                                    <asp:Button ID="btnsSearch" runat="server" Width="124px" Text="Search" OnClick="btnSearch_Click" /></td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                                <td style="width: 70%">
                                    <asp:Panel ID="Panel4" runat="server" GroupingText="Add / Edit Branch">
                                        <table width="100%">
                                            <tr valign="top">
                                                <td style="width: 40%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 30%">BANK
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:DropDownList ID="ddlBank" runat="server" Width="240px" CssClass="combo">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">BRANCH NAME
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbBranchName" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">BRANCH CODE
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbBranchCode" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">SOL ID</td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbBranchSOL" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td style="width: 40%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 30%">BOU CODE
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbBOUCode" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>HEAD OFFICE</td>
                                                            <td>
                                                                <asp:CheckBox ID="cbHeadOfice" Text="Yes" runat="server" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">STATUS
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:DropDownList ID="ddlStatus" Width="240px" runat="server">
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
                        <asp:Panel ID="Panel2" runat="server" GroupingText="Pending Authorization">
                            <table width="100%">
                                <tr>
                                    <td>
                                        <asp:GridView ID="gvBranchs" runat="server" CellPadding="4" ForeColor="#333333"
                                            Width="100%" AutoGenerateColumns="False"
                                            EmptyDataText="No data found" AllowPaging="True" DataKeyNames="BRANCHID"
                                            ShowHeaderWhenEmpty="True" OnPageIndexChanging="gvBranchs_PageIndexChanging" OnRowCommand="gvBranchs_RowCommand">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:ButtonField CommandName="Select" ShowHeader="True"
                                                    Text="Select" />
                                                <asp:BoundField DataField="BRANCHID" HeaderText="BRANCHID" ReadOnly="True"
                                                    SortExpression="BRANCHID" Visible="False" />
                                                <asp:BoundField DataField="BANK.BANKNAME" HeaderText="BANK" ReadOnly="True"
                                                    SortExpression="BANKID" />
                                                <asp:BoundField DataField="BRANCHCODE" HeaderText="BRANCH CODE" ReadOnly="True"
                                                    SortExpression="BRANCHCODE" />
                                                <asp:BoundField DataField="BRANCHNAME" HeaderText="BRANCH NAME" ReadOnly="True" SortExpression="BRANCHNAME" />
                                                <asp:BoundField DataField="BOUCODE" HeaderText="BOU CODE" ReadOnly="True" SortExpression="BOUCODE" />
                                                <asp:CheckBoxField DataField="HEADOFFICE" HeaderText="HEAD OFFICE" ReadOnly="True" SortExpression="HEADOFFICE" />
                                                <asp:BoundField DataField="SOLID" HeaderText="SOL ID" ReadOnly="True" SortExpression="SOLID" />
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
