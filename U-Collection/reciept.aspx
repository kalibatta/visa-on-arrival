<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="reciept.aspx.cs" Inherits="Web.reciept" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%">
                <tr valign="top">
                    <td style="width: 40%" align="left">
                        <asp:Panel ID="Panel1" runat="server" GroupingText="Reports" Height="571px">
                            <table width="100%" style="height: 466px">
                                <tr valign="top">
                                    <td>
                                        <asp:Panel ID="Panel4" runat="server" GroupingText="Utility">
                                            <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal"
                                                Width="100%">
                                                <asp:ListItem Value="0">URA</asp:ListItem>
                                                <asp:ListItem Value="1">KCCA</asp:ListItem>
                                                <asp:ListItem Value="2">NSSF</asp:ListItem>
                                                <asp:ListItem Value="3">NWSC</asp:ListItem>
                                                <asp:ListItem Value="4">UMEME</asp:ListItem>
                                                <asp:ListItem Value="2">LOCAL GOV</asp:ListItem>
                                                <asp:ListItem Value="3">PAYWAY</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </asp:Panel>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td>
                                        <asp:ListBox ID="ListBox1" runat="server" Width="100%" Height="307px"
                                            DataSourceID="EntityDataSource2" DataTextField="REPORTNAME"
                                            DataValueField="REPORTID" Font-Names="Calibri" Font-Size="12pt" Rows="10">
                                            <asp:ListItem> item 1</asp:ListItem>
                                            <asp:ListItem>item 2</asp:ListItem>
                                            <asp:ListItem>item 3</asp:ListItem>
                                        </asp:ListBox>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                    <td style="width: 60%" align="left">
                        <table width="100%">
                            <tr valign="top">
                                <td style="width: 100%">
                                    <asp:Panel ID="Panel2" runat="server" GroupingText="Filter">
                                        <table width="100%">
                                            <tr valign="top">
                                                <td style="width: 50%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 30%">PRN
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="TextBox7" Width="140px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">Receipt No
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="TextBox1" Width="140px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">Trace No
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="TextBox2" Width="140px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td>
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 20%">Account
                                                            </td>
                                                            <td style="width: 80%">
                                                                <asp:TextBox ID="TextBox3" Width="90%" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 20%">PayDate
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="TextBox4" Width="80%" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="TextBox5" Width="80%" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 20%">Amount
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="TextBox6" Width="80%" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="TextBox8" Width="80%" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <br />
                                                    <br />
                                                    <table width="100%">
                                                        <tr>
                                                            <td align="center" style="width: 33%">
                                                                <asp:Button ID="Button1" runat="server" Text="Search" />
                                                            </td>
                                                            <td></td>
                                                            <td align="center" style="width: 33%">
                                                                <asp:Button ID="Button2" runat="server" Text="Reset" />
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
                                    <asp:Panel ID="Panel3" runat="server" GroupingText="Results">
                                        <table width="100%">
                                            <tr>
                                                <td>
                                                    <asp:GridView ID="gvCustomers" runat="server" CellPadding="4"
                                                        ForeColor="#333333" Width="100%" AutoGenerateColumns="False" EmptyDataText="No data found"
                                                        AllowPaging="True" ShowHeaderWhenEmpty="True" PageSize="5">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField HeaderText="ID" DataField="ID" ReadOnly="True" SortExpression="ID"
                                                                Visible="False" />
                                                            <asp:TemplateField HeaderStyle-Width="100px" HeaderText="EXPORT">
                                                                <ItemTemplate>
                                                                    <asp:ImageButton ID="btnPdf" runat="server" Height="22px" ImageUrl="~/img/pdf.gif"
                                                                        Width="22px" />
                                                                    <asp:ImageButton ID="btnExcel" runat="server" Height="22px" ImageUrl="~/img/excel.png"
                                                                        Width="22px" />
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
