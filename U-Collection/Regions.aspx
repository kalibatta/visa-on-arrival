<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Regions.aspx.cs" Inherits="U_Collection.Regions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td style="width: 100%">
                        <asp:Panel ID="Panel1" runat="server" GroupingText="Add / Edit Region">
                            <table width="100%">
                                <tr valign="top">
                                    <td style="width: 50%">
                                        <table width="100%">
                                            <tr>
                                                <td style="width: 30%">REGION NAME
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:TextBox ID="tbRegionName" Width="240px" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="Form"
                                                ControlToValidate="tbRegionName" ErrorMessage="Required">*
                                            </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td>
                                        <table width="100%">

                                            <tr>
                                                <td style="width: 30%">REGION CODE
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:TextBox ID="tbRegionAbbrev" Width="240px" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="Form"
                                                ControlToValidate="tbRegionAbbrev" ErrorMessage="Required">*
                                            </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>

                                        </table>
                                        <br />
                                        <table width="100%">
                                            <tr>

                                                <td style="width: 20%" align="center">
                                                    <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="btnAdd_Click"  ValidationGroup="Form"/>
                                                </td>
                                                <td style="width: 20%" align="center">
                                                    <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click"  ValidationGroup="Form" />
                                                </td>
                                                <td style="width: 20%" align="center">
                                                    <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" CauseValidation="false" />
                                                </td>
                                                <td style="width: 20%" align="center">
                                                    <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click"  CauseValidation="false" />
                                                </td>
                                                <td style="width: 20%" align="center">&nbsp;</td>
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
                        <asp:Panel ID="Panel2" runat="server" GroupingText="Region List">
                            <table width="100%">
                                <tr>
                                    <td>
                                        <asp:GridView ID="gvRegions" runat="server" CellPadding="4" ForeColor="#333333"
                                            Width="100%" AutoGenerateColumns="False"
                                            EmptyDataText="No data found" AllowPaging="True" DataKeyNames="ID"
                                            ShowHeaderWhenEmpty="True" OnRowCommand="gvRegions_RowCommand" OnPageIndexChanging="gvRegions_PageIndexChanging">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:ButtonField CommandName="Select" HeaderText="Select" ShowHeader="True"
                                                    Text="Select" />
                                                <asp:BoundField DataField="REGIONNAME" HeaderText="REGION" ReadOnly="True"
                                                    SortExpression="REGIONNAME" />
                                                <asp:BoundField DataField="REGIONCODE" HeaderText="CODE" ReadOnly="True"
                                                    SortExpression="REGIONCODE" />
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
