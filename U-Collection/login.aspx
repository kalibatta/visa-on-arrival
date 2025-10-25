<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="U_Collection.login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server"> 
    <link rel="stylesheet" type="text/css" href="styles/msgBoxLight.css" />
    <link href="styles/Site.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" charset="utf-8" src="Scripts/jquery-1.12.4.min.js"></script> 
    <script type="text/javascript" charset="utf-8" src="/Scripts/jquery.msgBox.js"></script>

    <title>Login</title>
</head>
<body id="login">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <asp:UpdatePanel runat="server" ID="UpdatePanel1">
            <ContentTemplate>
                <div class="logind" runat="server">
                    <div class="title_login">
                        Login
                    </div>
                    <div class="content">

                        <table width="100%">
                            <tr>
                                <td>&nbsp;
                                </td>
                                <td>&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 30%">User Name:
                                </td>
                                <td style="width: 60%">
                                    <asp:TextBox ID="txtUsername" Width="240px" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>Password:
                                </td>
                                <td>
                                    <asp:TextBox ID="txtPassword" Width="240px" runat="server" TextMode="Password"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;
                                </td>
                                <td>
                                    <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                        <ProgressTemplate>
                                            <img src="img/progress.gif" alt="Processing" width="245px" />
                                        </ProgressTemplate>
                                    </asp:UpdateProgress>
                                    <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;
                                </td>
                                <td>
                                    <asp:Button ID="btnLogin" runat="server" Width="100px" OnClick="btnLogin_Click" Text="Login" />

                                    &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="btnReset" runat="server"
                                        OnClick="btnReset_Click" Text="Clear" Width="100px" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
