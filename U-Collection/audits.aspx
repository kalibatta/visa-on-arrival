<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="audits.aspx.cs" Inherits="U_Collection.audits" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td style="vertical-align: top" class="style3">
                        <asp:Panel runat="server" ID="pnlFilters" GroupingText="Audit Report Filter">
                            <table style="width: 87%">
                                <tr>
                                    <td>
                                        User Branch:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboOurBranch" runat="server" AutoPostBack="True" Height="20px"
                                            Width="167px" OnSelectedIndexChanged="cboOurBranch_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        User Name:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cbouser" runat="server" Height="20px" Width="167px" OnSelectedIndexChanged="cbouser_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Audit Date:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtMinDate" runat="server" CssClass="date" OnTextChanged="txtMinDate_TextChanged"
                                            Width="97px"></asp:TextBox>
                                        &nbsp; To&nbsp;
                                        <asp:TextBox ID="txtMaxDate" runat="server" CssClass="date" Width="101px"></asp:TextBox>
                                    </td>
                                    <td>
                                        Work Station:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboworkstation" runat="server" Height="20px" Width="167px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Search Text:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtSearchText" runat="server" Width="180px"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td style="vertical-align: top" class="style3">
                        &nbsp;
                        <asp:Button ID="btnSearch" runat="server" OnClick="btnSearch_Click" Text="Search"
                            Width="100px" />
                        &nbsp;&nbsp;
                        <asp:Button ID="btnClear" runat="server" OnClick="btnClear_Click" Text="Clear" Width="100px" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel runat="server" ID="pnlDetails" GroupingText="Report Details">
                            <asp:ImageButton runat="server" ID="btnPdf" ImageUrl="img/pdf.gif" Width="32px" Height="22px"
                                OnClick="btnPdf_Click" />
                            &nbsp;
                            <asp:ImageButton runat="server" ID="btnExcel" ImageUrl="img/excel.png" Width="22px"
                                Height="22px" OnClick="btnExcel_Click" />
                            <%--&nbsp;
                            <asp:ImageButton runat="server" ID="btnCsv" ImageUrl="img/excel.png" Width="22px"
                                Height="22px" OnClick="btnCsv_Click" Visible="False" />--%>
                            <br />
                            <asp:GridView ID="gv" runat="server" AllowPaging="True" AllowSorting="True" OnPageIndexChanging="gv_PageIndexChanging" Width="100%" CellPadding="4" ForeColor="#333333">
                                <Columns>
                                </Columns>
                                <EditRowStyle BackColor="#2461BF" />
                                <EmptyDataTemplate>
                                    <span style="font: 1.3em bold; text-align: center">NO RECORDS FOUND</span>
                                </EmptyDataTemplate>
                                <FooterStyle CssClass="pgr" BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <PagerStyle CssClass="pgr" HorizontalAlign="Center" BackColor="#2461BF" ForeColor="White" />
                                <AlternatingRowStyle CssClass="alt" BackColor="White" />
                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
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
