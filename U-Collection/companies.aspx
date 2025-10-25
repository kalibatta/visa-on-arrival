<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="companies.aspx.cs" Inherits="Web.companies" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        function ShowImagePreview(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $('#<%=logoFileUpload.ClientID%>').prop('src', e.target.result)
                                        .width(100)
                                        .height(100);
                };
                reader.readAsDataURL(input.files[0]);
                }
            }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td style="width: 100%">
                        <asp:Panel ID="Panel1" runat="server" GroupingText="Edit - Update Utility Company">
                            <table width="100%">
                                <tr valign="top">
                                    <td style="width: 50%">
                                        <table width="100%">
                                            <tr>
                                                <td style="width: 30%">BUSINESS NAME
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:TextBox ID="tbBusinessname" Width="240px" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 30%">EMAIL
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:TextBox ID="tbEmail" Width="240px" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 30%">ADDRESS
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:TextBox ID="tbAddress" Width="240px" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td>
                                        <table width="100%">
                                            <tr>
                                                <td style="width: 30%">COMPANY NAME
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:TextBox ID="tbCompanyName" Width="240px" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td style="width: 30%">PHONE
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:TextBox ID="tbPhone" Width="240px" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 30%">LOGO
                                                </td>
                                                <td style="width: 60%">
                                                    <asp:FileUpload Width="100px" ID="logoFileUpload" runat="server" />
                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                    <td>
                                        <table width="100%">
                                            <tr>
                                                <td>
                                                    <asp:Button ID="btnAdd" runat="server" Width="100px" Text="Add" OnClick="btnAdd_Click" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Button ID="btnDelete" runat="server" Width="100px" Text="Delete" OnClick="btnDelete_Click" />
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
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="Panel2" runat="server" GroupingText="Utility Company list">

                            <asp:GridView ID="gvUtility" runat="server" CellPadding="4" ForeColor="#333333"
                                Width="100%" AutoGenerateColumns="False" EmptyDataText="No data found" AllowPaging="True"
                                ShowHeaderWhenEmpty="True" DataKeyNames="UTILITYID" OnRowCommand="gvUtility_RowCommand" OnPageIndexChanging="gvUtility_PageIndexChanging">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:ButtonField CommandName="Select" HeaderText="SELECT" ShowHeader="True"
                                        Text="Select" />
                                    <asp:TemplateField HeaderText="COMPANY DETAILS" SortExpression="BUSINESSNAME">
                                        <EditItemTemplate>
                                            <asp:Label ID="Label1" runat="server" Text='<%# Eval("BUSINESSNAME") %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <table width="100%">
                                                <tr>
                                                    <td style="width: 30%">BUSINESSNAME
                                                    </td>
                                                    <td style="width: 70%">
                                                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("BUSINESSNAME") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 30%">COMPANY
                                                    </td>
                                                    <td style="width: 70%">
                                                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("COMPANY") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 30%">EMAIL
                                                    </td>
                                                    <td style="width: 70%">
                                                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("EMAIL") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 30%">MOBILE
                                                    </td>
                                                    <td style="width: 70%">
                                                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("MOBILE") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 30%">ADDRESS
                                                    </td>
                                                    <td style="width: 70%">
                                                        <asp:Label ID="Label5" runat="server" Text='<%# Bind("ADDRESS") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Image">
                                        <ItemTemplate>
                                            <asp:Image ID="test" ImageUrl='<%# "~/image.ashx?id=" + Eval("UTILITYID") %>' runat="server" Width="100px" Height="100px" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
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
