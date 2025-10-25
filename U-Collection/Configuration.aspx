<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Configuration.aspx.cs" Inherits="Web.Configuration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td style="width: 100%">
                        <table width="100%">
                            <tr>
                                <td style="width: 30%" valign="bottom">
                                    <table style="width: 100%">
                                        <tr>
                                            <td style="width: 30%">SEARCH</td>
                                            <td style="width: 60%">
                                                <asp:TextBox ID="tbsearchValue" Width="90%" runat="server"> </asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>

                                            <td style="width: 30%"></td>
                                            <td style="width: 60%" align="right">
                                                <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td>
                                    <asp:Panel ID="Panel1" runat="server" GroupingText="Edit - Update Parameters" Width="100%">
                                        <table width="100%">
                                            <tr valign="top">
                                                <td style="width: 70%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td>
                                                                <table width="100%">
                                                                    <tr>
                                                                        <td style="width: 10%">KEY</td>
                                                                        <td style="width: 40%">
                                                                            <asp:TextBox ID="tbKey" Width="90%" runat="server"></asp:TextBox>
                                                                        </td>
                                                                        <tr>
                                                                            <td style="width: 10%">VALUE </td>
                                                                            <td style="width: 40%">
                                                                                <asp:TextBox ID="tbValue" runat="server" Width="90%"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr valign="top">
                                                                            <td style="width: 10%">DESCRIPTION</td>
                                                                            <td style="width: 90%">
                                                                                <asp:TextBox ID="tbDescription" runat="server" Rows="3" Height="45px" Width="90%"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td>
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 25%" align="center">
                                                                <asp:Button ID="btnAdd" runat="server" Width="100px" Text="Add" OnClick="btnAdd_Click" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 25%" align="center">
                                                                <asp:Button ID="btnDelete" runat="server" Width="100px" Text="Delete" OnClick="btnDelete_Click" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 25%" align="center">
                                                                <asp:Button ID="btnReset" runat="server" Width="100px" Text="Reset" OnClick="btnReset_Click" />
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
                        <asp:Panel ID="Panel2" runat="server" GroupingText="Parameter list">
                            <asp:GridView ID="gvParameter" runat="server" CellPadding="4" ForeColor="#333333"
                                Width="100%" AutoGenerateColumns="False" DataKeyNames="SYSCONGFIGID" OnRowCommand="gvParameter_RowCommand" OnPageIndexChanging="gvParameter_PageIndexChanging"
                                EmptyDataText="No data found" AllowPaging="True"
                                ShowHeaderWhenEmpty="True">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:ButtonField CommandName="Select" HeaderText="SELECT" Text="Select" />
                                    <asp:BoundField DataField="SYSCONFIGNAME" HeaderText="KEY" ReadOnly="True"
                                        SortExpression="SYSCONFIGNAME" />
                                    <asp:BoundField DataField="SYSCONFIGVALUE" HeaderText="VALUE" ReadOnly="True"
                                        SortExpression="SYSCONFIGVALUE" />
                                    <asp:BoundField DataField="SYSCONFIGDESC" HeaderText="DESCRIPTION"
                                        ReadOnly="True" SortExpression="SYSCONFIGDESC" />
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
