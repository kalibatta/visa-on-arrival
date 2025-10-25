<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="reports.aspx.cs" Inherits="Web.report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%" style="height: 521px">
                <tr valign="top">
                    <td style="width: 40%" align="left">

                        <table width="100%" style="height: 492px"> 
                            <tr valign="top">
                                <td>
                                    <asp:Panel ID="Panel1" CssClass="reportList" runat="server" GroupingText="Reports" Height="348px">
                                        <asp:ListBox ID="lbReports" runat="server" Width="100%" Height="322px"
                                            DataTextField="REPORTNAME"
                                            DataValueField="REPORTID" Font-Names="Calibri" Font-Size="11pt" Rows="10" OnSelectedIndexChanged="lbReports_SelectedIndexChanged"></asp:ListBox>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="width: 60%" align="left">
                        <table width="100%" style="height: 492px">
                            <tr valign="top">
                                <td style="width: 100%">
                                    <asp:Panel ID="Panel2" runat="server" GroupingText="Filter">
                                        <table width="100%">
                                            <tr valign="top">
                                                <td style="width: 50%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 30%">TENANT CODE
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbTenantcode" Placeholder="Payment Reference" Width="90%" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">RECIEPT NO.</td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbReceiptNo" CssClass="number" Placeholder="Reciept Number" Width="90%" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">REFERENCE
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbReference" Placeholder="Bank reference"  Width="90%" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">PHONE
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbPhone" Placeholder="PHONE" CssClass="number" Width="90%" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td>
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 20%">CUS.NAME
                                                            </td>
                                                            <td style="width: 80%">
                                                                <asp:TextBox ID="tbName" Placeholder="Customer Name" CssClass="alphanum" Width="95%" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 20%">PAY.DATE&nbsp;&nbsp;
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="tbFromDate" Placeholder="From Date" CssClass="date" Width="90%" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="tbToDate" Placeholder="To date" CssClass="date" Width="90%" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 20%">AMOUNT</td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="tbFromAmount" Placeholder="From Amount" CssClass="amount" Width="90%" runat="server">0</asp:TextBox>
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="tbToAmount" Placeholder="To Amount" Width="90%" CssClass="amount" runat="server">9999999999</asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <br />
                                                    <table width="100%">
                                                        <tr>
                                                            <td align="center" style="width: 33%">
                                                                <asp:Button ID="btnSearch" runat="server" Text="Search" Width="124px" OnClick="btnSearch_Click" />
                                                            </td>
                                                            <td></td>
                                                            <td align="center" style="width: 33%">
                                                                <asp:Button ID="btnReset" runat="server" Text="Reset" Width="124px"  OnClick="btnReset_Click" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr> 
                                        </table> 
                                    </asp:Panel>
                                </td>
                            </tr>
                            <tr valign="top">
                                <td>
                                    <asp:Panel ID="Panel3" runat="server" GroupingText="Print" >
                                        <table width="100%">
                                            <tr>
                                                <td>
                                                    <asp:GridView ID="gvPrint" runat="server" CellPadding="4"
                                                        ForeColor="#333333" Width="100%" AutoGenerateColumns="False" EmptyDataText="No data found"
                                                        AllowPaging="True" ShowHeaderWhenEmpty="True" PageSize="5" OnSelectedIndexChanged="gvPrint_SelectedIndexChanged">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField HeaderText="ID" DataField="ID" ReadOnly="True" SortExpression="ID"
                                                                Visible="False" />
                                                            <asp:TemplateField HeaderStyle-Width="100px" HeaderText="EXPORT">
                                                                <ItemTemplate>
                                                                    <asp:ImageButton ID="btnPdf" runat="server" Height="22px" ImageUrl="~/img/pdf.gif"
                                                                        Width="22px" OnClick="btnPdf_Click" />
                                                                    <asp:ImageButton ID="btnExcel" runat="server" Height="22px" ImageUrl="~/img/excel.png"
                                                                        Width="22px" OnClick="btnExcel_Click" />
                                                                </ItemTemplate>
                                                                <HeaderStyle Width="100px" />
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="REPORTNAME" HeaderText="REPORT NAME" ReadOnly="True" SortExpression="REPORTNAME" />
                                                            <asp:BoundField DataField="RECORDS" HeaderText="RECORDS" ReadOnly="True" SortExpression="RECORDS" />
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
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
