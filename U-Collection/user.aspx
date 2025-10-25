<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="user.aspx.cs" Inherits="Web.user" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .auto-style1 {
            height: 18px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td style="width: 100%">
                        <table width="100%">
                            <tr valign="top">
                                <td style="width: 30%">
                                    <asp:Panel ID="Panel3" runat="server" GroupingText="Search">
                                        <table width="100%">

                                            <tr>
                                                <td style="width: 40%">
                                                    <asp:CheckBox ID="chkName" runat="server" Text="USER NAME" />
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:TextBox ID="tbsearchName" Width="240px" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 30%">
                                                    <asp:CheckBox ID="chkProfile" runat="server" Text="PROFILE" />
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:DropDownList ID="ddlProfilesearch" runat="server" Width="255px" CssClass="combo">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 30%">
                                                    <asp:CheckBox ID="chkBranch" runat="server" Text="BRANCH" />
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:DropDownList ID="ddlBranchsearch" runat="server" Width="255px" CssClass="combo">
                                                    </asp:DropDownList>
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
                                <td>
                                    <asp:Panel ID="Panel1" runat="server" GroupingText="New Customer">
                                        <table width="100%">
                                            <tr valign="top">
                                                <td style="width: 45%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 30%">USER NAME
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbUsername" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">SURNAME
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbSurname" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">OTHER NAMES
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbOthernames" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">PHONE</td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbPhone" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>

                                                    </table>
                                                </td>
                                                <td style="width: 45%">
                                                    <table width="100%">

                                                        <tr>
                                                            <td style="width: 30%">EMAIL</td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbEmail" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">BRANCH
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:DropDownList ID="ddlBranch" runat="server" Width="255px" CssClass="combo">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">PROFILE
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:DropDownList ID="ddlProfile" runat="server" Width="255px" CssClass="combo">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">STATUS
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:DropDownList ID="ddlStatus" runat="server" Width="255px" CssClass="combo">
                                                                </asp:DropDownList>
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
                                                                <asp:Button ID="btnResetPassword" runat="server" Width="100px" Text="Reset Password" OnClick="btnResetPassword_Click" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Button ID="btnClearLogins" runat="server" Width="100px" Text="Clear Attempts" OnClick="btnClearLogins_Click" />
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
                                        <asp:GridView ID="gvUser" runat="server" CellPadding="4" ForeColor="#333333"
                                            Width="100%" AutoGenerateColumns="False" DataKeyNames="USERID" OnRowCommand="gvUser_RowCommand" OnPageIndexChanging="gvUser_PageIndexChanging"
                                            EmptyDataText="No data found" AllowPaging="True"
                                            ShowHeaderWhenEmpty="True">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:ButtonField CommandName="Select" HeaderText="SELECT" ShowHeader="True"
                                                    Text="Select" />
                                                <asp:BoundField DataField="USERNAME" HeaderText="USERNAME" ReadOnly="True"
                                                    SortExpression="USERNAME" />
                                                <asp:TemplateField HeaderText="FULL NAME" SortExpression="SURNAME">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("SURNAME") %>'></asp:Label>
                                                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("OTHERNAMES") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="BRANCH.BRANCHNAME" HeaderText="BRANCH" ReadOnly="True"
                                                    SortExpression="BRANCHID" />
                                                <asp:BoundField DataField="PROFILE.PROFILENAME" HeaderText="PROFILE" ReadOnly="True"
                                                    SortExpression="PROFILEID" />
                                                <asp:BoundField DataField="FAILEDATTEMPTS" HeaderText="ATTEMPTS"
                                                    ReadOnly="True" SortExpression="FAILEDATTEMPTS" />
                                                <asp:CheckBoxField DataField="ACTIVESESSION" HeaderText="ACTIVE"
                                                    ReadOnly="True" SortExpression="ACTIVESESSION" />
                                                <asp:BoundField DataField="STATUS.STATUSDESC" HeaderText="STATUS"
                                                    ReadOnly="True" SortExpression="ACTIVESESSION" />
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
