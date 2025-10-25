 <%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="contract.aspx.cs" Inherits="Web.contract" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%">
                <tr valign="top">
                    <td style="width: 20%">
                        <asp:Panel ID="Panel3" runat="server" GroupingText="Utlity">
                            <asp:GridView ID="gvUtlity" runat="server" CellPadding="4" ForeColor="#333333"
                                Width="100%" AutoGenerateColumns="False" DataKeyNames="UTILITYID" OnRowCommand="gvUtlity_RowCommand" OnPageIndexChanging="gvUtlity_PageIndexChanging"
                                EmptyDataText="No data found" AllowPaging="True"
                                ShowHeaderWhenEmpty="True" PageSize="20">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:ButtonField CommandName="Select" HeaderText="VIEW" ShowHeader="True" ItemStyle-Width="20%"
                                        Text="select" />
                                    <asp:BoundField DataField="BUSINESSNAME" HeaderText="BUSINESS NAME" ReadOnly="True"
                                        SortExpression="BUSINESSNAME" />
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
                    <td style="width: 60%">
                        <table width="100%">
                            <tr>
                                <td>
                                    <asp:Panel ID="Panel4" runat="server" GroupingText="Contract details">
                                        <table width="100%">
                                            <tr valign="top">
                                                <td style="width: 40%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 30%">CURRENCY
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:DropDownList ID="ddlCurrency" runat="server" Width="240px" CssClass="combo">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">CASH ACCOUNT</td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbCashAcc" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">CHEQUE ACCOUNT
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbchequeAccount" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">RTGS OFFSET ACCOUNT
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbrtgsAccount" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">INHOUSE CHQ OFFSET
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbinchqAccount" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">CLEARING CHQ OFFSET
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tboutchqAccount" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td style="width: 40%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td>
                                                                <table width="100%">

                                                                    <tr>
                                                                        <td style="width: 30%">EFT ACCOUNT
                                                                        </td>
                                                                        <td style="width: 60%">
                                                                            <asp:TextBox ID="tbeftAccount" Width="240px" runat="server"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 30%">EXCISE ACCOUNT
                                                                        </td>
                                                                        <td style="width: 60%">
                                                                            <asp:TextBox ID="tbexciseAccount" Width="240px" runat="server"></asp:TextBox>
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td style="width: 30%">EXCISE DUTY
                                                                        </td>
                                                                        <td style="width: 60%">
                                                                            <asp:TextBox ID="tbExciseDuty" Width="240px" runat="server"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 30%">COMMISSION
                                                                        </td>
                                                                        <td style="width: 60%">
                                                                            <asp:TextBox ID="tbCommission" Width="240px" runat="server"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 30%">BRANCH
                                                                        </td>
                                                                        <td style="width: 60%">
                                                                            <asp:DropDownList ID="ddlBranch" Width="240px" runat="server">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </td>
                                                        </tr>
                                                    </table>

                                                </td>
                                            </tr>
                                        </table>
                                        <table width="100%">
                                            <tr>
                                                <td style="width: 20%" align="center">
                                                    <asp:Button ID="btnAdd" runat="server" Width="124px" Text="Add" OnClick="btnAdd_Click" />
                                                </td>

                                                <td style="width: 20%" align="center">&nbsp;</td>

                                                <td style="width: 20%" align="center">
                                                    <asp:Button ID="btnReset" runat="server" Width="124px" Text="Reset" OnClick="btnReset_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <br />
                                    <asp:Panel ID="pnlLimits" runat="server" GroupingText="Contract summary">
                                        <asp:GridView ID="gvUploadParams" runat="server" CellPadding="4" ForeColor="#333333" OnPageIndexChanging="gvUploadParams_PageIndexChanging"
                                            OnRowCommand="gvUploadParams_RowCommand"
                                            Width="100%" AutoGenerateColumns="False" DataKeyNames="CONTRACTID" AllowPaging="True" PageSize="8"
                                            ShowHeaderWhenEmpty="True">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:ButtonField CommandName="Select" HeaderText="VIEW" ShowHeader="True"
                                                    Text="view" ItemStyle-Width="10%">
                                                    <ItemStyle Width="5%" />
                                                </asp:ButtonField>
                                                <asp:TemplateField HeaderText="ACOUNTS" SortExpression="CONTRACTID">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("CASH_ACCOUNT") %>'></asp:Label>,
                                                <asp:Label ID="Label2" runat="server" Text='<%# Bind("CHEQUE_ACCOUNT") %>'></asp:Label>,
                                                <asp:Label ID="Label3" runat="server" Text='<%# Bind("RTGS_ACCOUNT_OFFSET") %>'></asp:Label>,
                                                <asp:Label ID="Label4" runat="server" Text='<%# Bind("EFT_ACCOUNT_OFFSET") %>'></asp:Label>,
                                                <asp:Label ID="Label5" runat="server" Text='<%# Bind("EXCISE_DUTY_ACCOUNT") %>'></asp:Label>,
                                                <asp:Label ID="Label6" runat="server" Text='<%# Bind("CHEQUE_INHOUSE_OFFSET") %>'></asp:Label>,
                                                <asp:Label ID="Label7" runat="server" Text='<%# Bind("CHEQUE_CLEARING_OFFSET") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="75%" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="EXCISE_DUTY" HeaderText="EXCISE" ItemStyle-Width="5%" ReadOnly="True" SortExpression="EXCISE_DUTY" />
                                                <asp:BoundField DataField="COMMISSION" HeaderText="COMMISSION" ItemStyle-Width="5%" ReadOnly="True" SortExpression="COMMISSION" />
                                                <asp:BoundField DataField="CURRENCY.CURRENCYCODE" HeaderText="CUR" ItemStyle-Width="5%" ReadOnly="True" SortExpression="CURRENCY.CURRENCYCODE" />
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
                                        <asp:HiddenField ID="hfUtility" runat="server" />
                                        <asp:HiddenField ID="hfUtility0" runat="server" />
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
