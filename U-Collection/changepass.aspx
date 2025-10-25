<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="changepass.aspx.cs" Inherits="U_Collection.changepass" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link type="text/css" href="styles/password.css" rel="stylesheet" />
    <script type="text/javascript" src="Scripts/password.strength.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%= txtNew.ClientID %>').passStrength({
                shortPass: "top_shortPass",
                badPass: "top_badPass",
                goodPass: "top_goodPass",
                strongPass: "top_strongPass",
                baseStyle: "top_testresult",
                userid: '#<%= txtOld.ClientID %>',
                messageloc: 0
            });
        });
    </script> 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server"> 
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <fieldset>
                <legend>Change Password</legend>
                <table>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            <asp:Label ID="lblCriteria" runat="server" ForeColor="Red" 
                                Text="Atleast: 1 uppercase; 1 lowercase; 1 numeric; 1special character;" 
                                Width="235px"></asp:Label>
                        </td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            Current Password:
                        </td>
                        <td>
                            <asp:TextBox ID="txtOld" runat="server" TabIndex="1" TextMode="Password" 
                                Width="200px"></asp:TextBox>
                        </td>
                        <td> 
                        </td>
                    </tr>
                    <tr>
                        <td>
                            New Password:
                        </td>
                        <td>
                            <asp:TextBox ID="txtNew" runat="server" TextMode="Password" TabIndex="2" Width="200px"></asp:TextBox>
                        </td>
                        <td> 
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Confirm Password:
                        </td>
                        <td>
                            <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" TabIndex="3" Width="200px"></asp:TextBox>
                        </td>
                        <td> 
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Button ID="btnChange" runat="server" OnClick="btnChange_Click" Text="Change"
                                TabIndex="4" Width="95px" />
                            &nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnClear" runat="server" OnClick="btnClear_Click"
                                TabIndex="5" Text="Clear"  Width="95px" />
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
