<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="utilityReports.aspx.cs" Inherits="U_Collection.utilityReports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <table width="100%">
        <tr valign="top">
            <td style="width: 40%" align="left">
                <asp:Panel ID="Panel1" runat="server" GroupingText="Reports" Height="500px">
                    <table width="100%" style="height: 450px">
                        <tr valign="top">
                            <td>
                                <asp:ListBox ID="ListBox1" runat="server" Width="100%" Height="450px" Font-Names="Calibri" Font-Size="12pt" Rows="10">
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
                                                        <asp:TextBox ID="TextBox7" Width="90%" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 30%">CUST. NAME
                                                    </td>
                                                    <td style="width: 60%">
                                                        <asp:TextBox ID="TextBox1" Width="90%" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 30%">REFERENCE
                                                    </td>
                                                    <td style="width: 60%">
                                                        <asp:TextBox ID="TextBox2" Width="90%" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 20%">OUR BRANCH
                                                    </td>
                                                    <td style="width: 80%">
                                                        <asp:DropDownList ID="DropDownList4" Width="90%" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 20%">USER
                                                    </td>
                                                    <td style="width: 80%">
                                                        <asp:DropDownList ID="DropDownList1" Width="90%" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td>
                                            <table width="100%">
                                                <tr>
                                                    <td style="width: 30%">CHEQUE
                                                    </td>
                                                    <td style="width: 60%">
                                                        <asp:TextBox ID="TextBox3" Width="90%" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 20%">DEST BANK
                                                    </td>
                                                    <td style="width: 80%">
                                                        <asp:DropDownList ID="DropDownList2" Width="90%" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 20%">DEST BRANCH
                                                    </td>
                                                    <td style="width: 80%">
                                                        <asp:DropDownList ID="DropDownList3" Width="90%" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <table width="100%">
                                                            <tr>
                                                                <td style="width: 25%">PAYMENT DATE</td>
                                                                <td style="width: 35%">
                                                                    <asp:TextBox ID="TextBox4" Width="80%" CssClass="date" runat="server"></asp:TextBox>
                                                                </td>
                                                                <td style="width: 35%">
                                                                    <asp:TextBox ID="TextBox5" Width="80%" CssClass="date" runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 20%">AMOUNT&nbsp;</td>
                                                                <td style="width: 40%">
                                                                    <asp:TextBox ID="TextBox6" Width="80%" runat="server"></asp:TextBox>
                                                                </td>
                                                                <td style="width: 40%">
                                                                    <asp:TextBox ID="TextBox8" Width="80%" runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                             <tr>
                                                    <td  >
                                                        <asp:Button ID="Button2" runat="server" Text="Reset" Width="100px" />
                                                    </td>
                                                    <td></td>
                                                    <td >
                                                        <asp:Button ID="Button1" runat="server" Text="Search" Width="100px"  />
                                                    </td>
                                                </tr>
                                                        </table>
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
</asp:Content>
