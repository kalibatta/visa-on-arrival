<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Access.aspx.cs" Inherits="U_Collection.Access" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type='text/javascript' language='javascript'>
        function checkAll(chk) {
            var gdv = document.getElementById('<%= gvRights.ClientID %>');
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
            <asp:Panel runat="server" ID="pnlDetails" GroupingText="Add/Edit Profile">
                <table cellpadding="0" cellspacing="0">
                    <tr>
                        <td class="label" style="vertical-align: top;">Profile Code:
                        </td>
                        <td class="control" style="vertical-align: top;">
                            <asp:TextBox ID="txtCode" runat="server" MaxLength="4"></asp:TextBox>
                        </td>
                        <td class="label" style="vertical-align: top;">Profile Name:
                        </td>
                        <td class="control" style="vertical-align: top;">
                            <asp:TextBox ID="txtName" runat="server" MaxLength="30" CssClass="alphanum"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtName"
                                Display="Dynamic" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        </td>
                        <td class="control" style="vertical-align: top;">
                            <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" Text="Save" Width="100px" />
                        </td>
                    </tr>
                    <tr>
                        <td class="label" style="vertical-align: top;">Description:
                        </td>
                        <td class="control" style="vertical-align: top;">
                            <asp:TextBox ID="txtDesc" runat="server" CssClass="alphanum"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtDesc"
                                Display="Dynamic" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        </td>
                        <td class="label" style="vertical-align: top;">Deleted:
                        </td>
                        <td class="control" style="vertical-align: top;">
                            <asp:CheckBox ID="chkDeleted" runat="server" />
                        </td>
                        <td class="control" style="vertical-align: top;">
                            <asp:Button ID="btnReset" runat="server" CausesValidation="False" OnClick="btnReset_Click"
                                Text="Reset" UseSubmitBehavior="False" Width="100px" />
                            <asp:HiddenField ID="hfId" runat="server" Value="0" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server" ID="pnlList" GroupingText="Profile List">
                <asp:Button runat="server" ID="btnAdd" Text="Add Profile" OnClick="btnAdd_Click"
                    CausesValidation="False" UseSubmitBehavior="False" />
                <br />
                <br />
                <asp:GridView ID="gv" runat="server" AllowPaging="True" AllowSorting="True" ACellPadding="4" ForeColor="#333333" GridLines="Both"
                    Width="100%" AutoGenerateColumns="False" ShowHeaderWhenEmpty="True"
                    EmptyDataText="No data found" OnPageIndexChanging="gv_PageIndexChanging" OnRowCommand="gv_RowCommand" CellPadding="4">
                    <AlternatingRowStyle BackColor="White" />
                    <Columns>
                        <asp:CommandField HeaderText="EDIT" SelectText="Edit" ShowSelectButton="True" />
                        <asp:ButtonField HeaderText="RIGHTS" Text="Access Rights" ButtonType="Link" CommandName="rights" />
                        <asp:BoundField DataField="PROFILECODE" HeaderText="PROFILE CODE" ReadOnly="True" SortExpression="PROFILECODE" />
                        <asp:BoundField DataField="PROFILENAME" HeaderText="PROFILE NAME" ReadOnly="True" SortExpression="PROFILENAME" />
                        <asp:BoundField DataField="PROFILEDESC" HeaderText="PROFILE DESCRIPTION" ReadOnly="True"
                            SortExpression="PROFILEDESC" />
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:HiddenField ID="hfKey" runat="server" EnableViewState="True" Value='<%# Bind("PROFILEID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <span style="font: 1.3em bold; text-align: center">NO RECORDS FOUND</span>
                    </EmptyDataTemplate>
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
            <asp:Panel runat="server" ID="pnlRights" GroupingText="Profile Access Rights">
                <table width="100%">
                    <tr>
                        <td style="vertical-align: top" class="label">Profile:
                        </td>
                        <td style="vertical-align: top" class="control">
                            <asp:DropDownList runat="server" ID="cboProfile" AutoPostBack="True" OnSelectedIndexChanged="cboProfile_SelectedIndexChanged" />
                        </td>
                        <td style="vertical-align: top" class="label">Rights Category:
                        </td>
                        <td style="vertical-align: top" class="control">
                            <asp:DropDownList runat="server" ID="cboCategory" AutoPostBack="True" OnSelectedIndexChanged="cboCategory_SelectedIndexChanged">
                                <asp:ListItem Value="1">COLLECTION</asp:ListItem>
                                <asp:ListItem Value="2">REPORTS</asp:ListItem>
                                <asp:ListItem Value="3">ADMINISTRATION</asp:ListItem>
                                <asp:ListItem Value="4">MAINTAINANCE</asp:ListItem>
                                <asp:ListItem Value="5">SECURITY</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="control" style="vertical-align: top">
                            <asp:Button ID="btnRights" runat="server" CausesValidation="False" Text="Save Rights"
                                UseSubmitBehavior="False" OnClick="btnRights_Click" />
                        </td>
                        <td class="control" style="vertical-align: top">
                            <asp:Button ID="btnCancel" runat="server" CausesValidation="False" Text="Cancel"
                                UseSubmitBehavior="False" OnClick="btnCancel_Click" />
                        </td>
                    </tr>
                </table>
                <br />
                <br />
                <asp:GridView ID="gvRights" runat="server" AutoGenerateColumns="False" ShowHeaderWhenEmpty="True"
                    Width="100%" CellPadding="4" ForeColor="#333333" GridLines="Both">
                    <AlternatingRowStyle BackColor="White" />
                    <Columns>
                        <asp:BoundField DataField="MENU.MENUCODE" HeaderText="MENU CODE" ReadOnly="True" SortExpression="MENU.MENUCODE" />
                        <asp:BoundField DataField="MENU.MENUNAME" HeaderText="MENU NAME" ReadOnly="True" SortExpression="MENU.MENUNAME" />
                        <asp:BoundField DataField="MENU.MENUURL" HeaderText="MENU URL" ReadOnly="True" SortExpression="MENU.MENUURL" />
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:HiddenField ID="hfId" runat="server" EnableViewState="True" Value='<%# Bind("ACCESSRIGHTID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="AUTHORIZE">
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkAll" runat="server" onclick="javascript:checkAll(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkAuthorize" runat="server" Enabled="true" Checked='<%# Bind("ACTIVE") %>' />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                    </Columns> 
                    <EmptyDataTemplate>
                        <span style="font: 1.3em bold; text-align: center">NO RECORDS FOUND</span>
                    </EmptyDataTemplate>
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
