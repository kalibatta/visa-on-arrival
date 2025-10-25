<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="eod.aspx.cs" Inherits="Web.eod" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <table width="100%">
                <tr valign="top">
                    <td style="width: 40%" align="left">
                        <asp:Panel ID="Panel1" runat="server" GroupingText="END OF DAY">
                            <table width="100%">
                                <tr valign="top">
                                    <td>
                                        <table width="100%">
                                            <tr>
                                                <td style="width: 20%">&nbsp;</td>
                                                <td style="width: 40%">OLD VALUE</td>
                                                <td style="width: 40%">NEW VALUE</td>
                                            </tr>
                                            <tr>
                                                <td style="width: 20%">PREVIOUS </td>
                                                <td style="width: 40%">
                                                    <asp:TextBox ID="lblOPrevDate" runat="server" Width="80%"    Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </td>
                                                <td style="width: 40%">
                                                    <asp:TextBox ID="lblNPrevDate" runat="server" Width="80%"   Enabled="false"  ReadOnly="true"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 20%">CURRENT</td>
                                                <td style="width: 40%">
                                                    <asp:TextBox ID="lblOCurDate" Width="80%" runat="server"   Enabled="false"  ReadOnly="true"></asp:TextBox>
                                                </td>
                                                <td style="width: 40%">
                                                    <asp:TextBox ID="lblNCurDate" Width="80%" runat="server"  Enabled="false"   ReadOnly="true"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 20%">NEXT</td>
                                                <td style="width: 40%">
                                                    <asp:TextBox ID="lblONextDate" runat="server" Width="80%"  Enabled="false"   ReadOnly="true"></asp:TextBox>
                                                </td>
                                                <td style="width: 40%">
                                                    <asp:TextBox ID="lblNNextDate" runat="server" Width="80%"  Enabled="false"   ReadOnly="true"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                        <table width="100%">
                                            <tr>
                                                <td align="center" style="width: 33%">&nbsp;</td>
                                                <td>
                                                    <asp:CheckBox ID="CheckBox1" Text="Archive Files" Checked="true" runat="server" />
                                                </td>
                                                <td align="center" style="width: 33%">
                                                    <asp:Button ID="btnEod" runat="server" Text="RUN EOD" OnClick="btnEod_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>

                            </table>

                        </asp:Panel>
                    </td>
                    <td style="width: 60%" align="left">
                        <table width="100%">
                            <tr valign="top">
                                <td style="width: 100%">
                                    <asp:Panel ID="Panel2" runat="server" GroupingText="END OF YEAR">
                                        <table width="100%">
                                            <tr valign="top">
                                                <td> 
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="width: 20%">COLLECTION</td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="lblIntCollection" Width="80%" runat="server"   ReadOnly="true" Enabled="false"></asp:TextBox>
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="lblExtCollection" Width="80%" runat="server" OnTextChanged="lblExtCollection_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 20%">INTEREST</td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="lblInterest" Width="80%" runat="server"   ReadOnly="true"  Enabled="false"></asp:TextBox>
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="lblProfite" Width="80%" runat="server"  ReadOnly="true"  Enabled="false"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 20%">YEAR
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="lblNextYear" Width="80%" runat="server"   ReadOnly="true"  Enabled="false"></asp:TextBox>
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:TextBox ID="lblPrevYear" Width="80%" runat="server"   ReadOnly="true"  Enabled="false"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <table width="100%">
                                                        <tr>
                                                            <td align="right">
                                                                <asp:CheckBox ID="CheckBox2" runat="server" Text="Tick to Confirm Action" />
                                                            </td>
                                                            <td align="center" style="width: 33%">
                                                                <asp:Button ID="btnEoY" runat="server" Text="RUN EOY" OnClick="btnEoY_Click" />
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
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
