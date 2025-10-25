<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Uploads.aspx.cs" Inherits="U_Collection.Uploads" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%">
                <tr valign="top">
                    <td style="width: 20%">
                        <asp:Panel ID="Panel3" runat="server" GroupingText="Branches">
                            <asp:GridView ID="gvBranches" runat="server" CellPadding="4" ForeColor="#333333"
                                Width="100%" AutoGenerateColumns="False" DataKeyNames="BRANCHID" OnRowCommand="gvBranches_RowCommand" OnPageIndexChanging="gvBranches_PageIndexChanging"
                                EmptyDataText="No data found" AllowPaging="True"
                                ShowHeaderWhenEmpty="True" PageSize="20">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:ButtonField CommandName="Select" HeaderText="VIEW" ShowHeader="True" ItemStyle-Width="20%"
                                        Text="view" />
                                    <asp:BoundField DataField="BRANCHNAME" HeaderText="BRANCH" ReadOnly="True"
                                        SortExpression="BRANCHNAME" />
                                    <asp:BoundField DataField="SOLID" HeaderText="SOL ID" ReadOnly="True"
                                        SortExpression="SOLID" />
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
                                    <asp:Panel ID="Panel4" runat="server" GroupingText="Upload parameter details">
                                        <table width="100%">
                                            <tr valign="top">
                                                <td style="width: 40%">
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 30%">BRANCH
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:DropDownList ID="ddlBranch" runat="server" Enabled="false" Width="240px" CssClass="combo">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">CURRENCY
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:DropDownList ID="ddlCurrency" runat="server" Width="240px" CssClass="combo">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">UPLOAD CODE</td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbUploadCode" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">CLEARING ACCOUNT
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbclearingAccount" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">KCCA COMM ACC
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tbkccaCommAccount" Width="240px" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 30%">URA COMM ACC
                                                            </td>
                                                            <td style="width: 60%">
                                                                <asp:TextBox ID="tburaCommAccount" Width="240px" runat="server"></asp:TextBox>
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
                                                                        <td style="width: 30%">NSSF COMM ACC
                                                                        </td>
                                                                        <td style="width: 60%">
                                                                            <asp:TextBox ID="tbnssfCommAccount" Width="240px" runat="server"></asp:TextBox>
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td style="width: 30%">UMEME COMM ACC
                                                                        </td>
                                                                        <td style="width: 60%">
                                                                            <asp:TextBox ID="tbumemeCommAccount" Width="240px" runat="server"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 30%">NWSC COMM ACC
                                                                        </td>
                                                                        <td style="width: 60%">
                                                                            <asp:TextBox ID="tbmwscCommAccount" Width="240px" runat="server"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 30%">PAYWAY COMM ACC
                                                                        </td>
                                                                        <td style="width: 60%">
                                                                            <asp:TextBox ID="tbpaywayCommAccount" Width="240px" runat="server"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 30%">LOCAL.GOV COM ACC
                                                                        </td>
                                                                        <td style="width: 60%">
                                                                            <asp:TextBox ID="tblocalGovCommAccount" Width="240px" runat="server"></asp:TextBox>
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
                                    <asp:Panel ID="pnlLimits" runat="server" GroupingText="Upload Parameter summary">
                                        <asp:GridView ID="gvUploadParams" runat="server" CellPadding="4" ForeColor="#333333" OnPageIndexChanging="gvUploadParams_PageIndexChanging"
                                            OnRowCommand="gvUploadParams_RowCommand"
                                            Width="100%" AutoGenerateColumns="False" DataKeyNames="UPLOADPARAMID" AllowPaging="True" PageSize="8"
                                            ShowHeaderWhenEmpty="True">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:ButtonField CommandName="Select" HeaderText="VIEW" ShowHeader="True"
                                                    Text="view" ItemStyle-Width="10%">
                                                    <ItemStyle Width="5%" />
                                                </asp:ButtonField>
                                                <asp:TemplateField HeaderText="ACOUNTS" SortExpression="LOWER">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("COMM_ACCOUNT_URA") %>'></asp:Label>,
                                                <asp:Label ID="Label2" runat="server" Text='<%# Bind("COMM_ACCOUNT_KCCA") %>'></asp:Label>,
                                                <asp:Label ID="Label3" runat="server" Text='<%# Bind("COMM_ACCOUNT_NSSF") %>'></asp:Label>,
                                                <asp:Label ID="Label4" runat="server" Text='<%# Bind("COMM_ACCOUNT_UMEME") %>'></asp:Label>,
                                                <asp:Label ID="Label5" runat="server" Text='<%# Bind("COMM_ACCOUNT_NWSC") %>'></asp:Label>,
                                                <asp:Label ID="Label6" runat="server" Text='<%# Bind("COMM_ACCOUNT_LG") %>'></asp:Label>,
                                                <asp:Label ID="Label7" runat="server" Text='<%# Bind("COMM_ACCOUNT_PW") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="75%" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="SOLID" HeaderText="SOL ID" ItemStyle-Width="5%" ReadOnly="True" SortExpression="SOLID">
                                                    <ItemStyle Width="10%" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CURRENCY.CURRENCYCODE" HeaderText="CUR" ItemStyle-Width="5%" ReadOnly="True" SortExpression="CURRENCY.CURRENCYCODE">
                                                    <ItemStyle Width="10%" />
                                                </asp:BoundField>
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
                                        <asp:HiddenField ID="hfBranchId" runat="server" />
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
