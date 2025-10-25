<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="U_Collection._Default" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate> 
            <asp:Panel runat="server" ID="Panel1" GroupingText="Session Deatails">
                <table border="1" cellspacing="0" class="formatth">
                    <tr>
                        <th>
                            Current User:
                        </th>
                        <td>
                            <%: GetSessionData(100) %>
                        </td>
                        <th>
                            Branch:
                        </th>
                        <td>
                            <%: GetSessionData(230)%>
                        </td>
                        <th>
                            Processing Date:
                        </th>
                        <td>
                            <%: GetSessionData(152)%>
                        </td> 
                    </tr>
                </table>
            </asp:Panel> 
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
