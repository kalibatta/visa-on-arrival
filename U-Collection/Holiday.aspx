<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Holiday.aspx.cs" Inherits="U_Collection.Holiday" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td>
                        <table width="100%">
                            <tr>
                                <td style="width: 30%">
                                    <asp:Panel ID="Panel2" runat="server" GroupingText="Search">
                                        <table width="100%">
                                            <tr>
                                                <td style="width: 20%">
                                                    <asp:CheckBox ID="chkName" runat="server" Text="NAME" />
                                                </td>
                                                <td style="width: 80%">
                                                    <asp:TextBox ID="tbNameSearch" Placeholder="Customer Name" CssClass="alphanum" Width="95%" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                        <table width="100%">
                                            <tr>
                                                <td style="width: 20%">
                                                    <asp:CheckBox ID="chkDate" runat="server" Text="DATE" />
                                                </td>
                                                <td style="width: 40%">
                                                    <asp:TextBox ID="tbFromDate" Placeholder="From Date" CssClass="date" Width="90%" runat="server"></asp:TextBox>
                                                </td>
                                                <td style="width: 40%">
                                                    <asp:TextBox ID="tbToDate" Placeholder="To date" CssClass="date" Width="90%" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 20%"></td>
                                                <td style="width: 40%"></td>
                                                <td style="width: 40%">
                                                    <asp:Button ID="tbnSearch" runat="server" Text="Search" Width="100px" OnClick="tbnSearch_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                                <td style="width: 70%">
                                    <asp:Panel ID="Panel1" runat="server" GroupingText="Holiday Details">
                                        <table width="100%">
                                            <tr valign="top">
                                                <td style="width: 45%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 30%">HOLIDAY
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbName" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">DATE
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbDate" CssClass="date" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">RECURING</td>
                                                            <td style="width: 60%">
                                                                <asp:CheckBox ID="chkRecuring" runat="server" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td style="width: 45%">
                                                    <table width="100%">

                                                        <tr>
                                                            <td style="width: 30%">LOCAL</td>
                                                            <td style="width: 60%">
                                                                <asp:CheckBox ID="chkLocal" runat="server" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">INTERNATIONAL</td>
                                                            <td style="width: 60%">
                                                                <asp:CheckBox ID="chkInternational" runat="server" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">DELETED</td>
                                                            <td style="width: 60%">
                                                                <asp:CheckBox ID="chkDeleted" runat="server" />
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
                                                                <asp:Button ID="btnReset" runat="server" Width="100px" Text="Reset" OnClick="btnReset_Click" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                                <td></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="Panel3" runat="server" GroupingText="Holiday">
                            <asp:GridView ID="gvHolidays" runat="server" CellPadding="4" ForeColor="#333333" OnRowCommand="gvHolidays_RowCommand"
                                OnPageIndexChanging="gvHolidays_PageIndexChanging"
                                Width="100%" AutoGenerateColumns="False" DataKeyNames="HOLIDAYID" AllowPaging="True"
                                ShowHeaderWhenEmpty="True">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:ButtonField CommandName="Select" HeaderText="SELECT" ShowHeader="True"
                                        Text="Select" />
                                    <asp:BoundField DataField="HOLIDAYNAME" HeaderText="NAME" ReadOnly="True"
                                        SortExpression="HOLIDAYNAME" />
                                    <asp:BoundField DataField="HOLIDAYDATE" HeaderText="DATE" ReadOnly="True"
                                        SortExpression="HOLIDAYDATE" DataFormatString="{0:dd MMM yyyy}" />
                                    <asp:CheckBoxField DataField="LCYHOLIDAY" HeaderText="LCY" ReadOnly="True"
                                        SortExpression="LCYHOLIDAY" />
                                    <asp:CheckBoxField DataField="FCYHOLIDAY" HeaderText="FCY"
                                        ReadOnly="True" SortExpression="FCYHOLIDAY" />
                                    <asp:CheckBoxField DataField="RECURRENT" HeaderText="RECURRENT"
                                        ReadOnly="True" SortExpression="RECURRENT" />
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
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
