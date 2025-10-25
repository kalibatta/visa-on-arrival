<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Authorise.aspx.cs" Inherits="U_Collection.Authorise" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <asp:Panel runat="server" ID="pnlDetails" GroupingText="Filter Maintenance">
                <table width="100%">
                    <tr>
                        <td class="label">
                            Maintenance Type:
                        </td>
                        <td class="control">
                            <asp:DropDownList ID="cboType" runat="server" CssClass="combo">
                            </asp:DropDownList>
                        </td>
                        <td class="label">
                            Maker:
                        </td>
                        <td class="control">
                            <asp:DropDownList ID="cboUser" runat="server" CssClass="combo">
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
                    Width="100%" CellPadding="4" ForeColor="#333333">
                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                    <Columns>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:HiddenField ID="hfKey" runat="server" EnableViewState="True" Value='<%# Bind("Id") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="ObjectName" HeaderText="MAINTENANCE" ReadOnly="True" SortExpression="ObjectName" />
                        <asp:BoundField DataField="Description" HeaderText="DESCRIPTION" ReadOnly="True"
                            SortExpression="Description" />
                        <asp:TemplateField HeaderText="MAKER">
                            <ItemTemplate>
                                <asp:Label ID="Label1" runat="server" EnableViewState="True" Text='<%# Bind("Maker.Username") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:ButtonField HeaderText="REJECT" Text="Reject" ButtonType="Link" CommandName="reject" />
                        <asp:CommandField HeaderText="APPROVE" SelectText="Approve" ShowSelectButton="True" />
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
