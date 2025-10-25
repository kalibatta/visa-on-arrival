<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MakerChecker.aspx.cs" Inherits="U_Collection.MakerChecker" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <asp:Panel runat="server" ID="pnlDetails" GroupingText="Filter Maintenance">
                <table width="100%">
                    <tr>
                        <td class="label">
                            Maintenance Type:
                        </td>
                        <td class="control">
                            <asp:DropDownList ID="cboType" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td class="label">
                            Maker:
                        </td>
                        <td class="control">
                            <asp:DropDownList ID="cboUser" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td class="control">
                            <asp:Button ID="btnFilter" runat="server" Text="Filter" OnClick="btnFilter_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server" ID="pnlList" GroupingText="Maintenance List">
                <br />
                <asp:GridView ID="gv" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False"
                    CssClass="finGrid" OnPageIndexChanging="gv_PageIndexChanging" OnRowCommand="gv_RowCommand"
                    Width="100%">
                    <Columns>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:HiddenField ID="hfKey" runat="server" EnableViewState="True" Value='<%# Bind("MAKERCHECKERID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="OBJECTNAME" HeaderText="MAINTENANCE" ReadOnly="True" SortExpression="OBJECTNAME" />
                        <asp:BoundField DataField="ACTIONDESCRIPTION" HeaderText="DESCRIPTION" ReadOnly="True"
                            SortExpression="ACTIONDESCRIPTION" />
                        <asp:TemplateField HeaderText="MAKER">
                            <ItemTemplate>
                                <asp:Label ID="Label1" runat="server" EnableViewState="True" Text='<%# Bind("USER1.USERNAME") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:ButtonField HeaderText="REJECT" Text="Reject" ButtonType="Link" CommandName="reject" />
                        <asp:CommandField HeaderText="APPROVE" SelectText="Approve" ShowSelectButton="True" />
                    </Columns>
                    <EmptyDataTemplate>
                        <span style="font: 1.3em bold; text-align: center">NO RECORDS FOUND</span>
                    </EmptyDataTemplate>
                    <PagerSettings Mode="NumericFirstLast" />
                    <FooterStyle CssClass="pgr" />
                    <PagerStyle CssClass="pgr" HorizontalAlign="Center" />
                    <AlternatingRowStyle CssClass="alt" />
                    <HeaderStyle BackColor="#335CBB" Font-Bold="True" ForeColor="#3F1308" />
                    <SelectedRowStyle BackColor="#DEDEDE" Font-Bold="True" ForeColor="Red" />
                </asp:GridView>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
