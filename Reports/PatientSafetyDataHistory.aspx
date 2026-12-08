<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PatientSafetyDataHistory.aspx.vb" Inherits="Customer_Portal.PatientSafetyDataHistory" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link rel="stylesheet" href="<%=ResolveUrl("~/css/smoothness/jquery-ui-1.9.0.custom.min.css")%>" />
    <link rel="stylesheet" href="<%=ResolveUrl("~/css/CustomerPortal.css")%>" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table>
                <tr>
                    <td colspan="3">
                        <asp:Label ID="lblHistory" runat="server" Text="Patient SafetyPad Search History" Font-Bold="true" Font-Underline="true"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <asp:GridView ID="gvPatientSearchHistory" runat="server"
                            AutoGenerateColumns="False"
                            CellPadding="3"
                            ForeColor="Black"
                            GridLines="Vertical"
                            PageSize="50"
                            BackColor="White"
                            BorderColor="#999999"
                            BorderStyle="Solid"
                            BorderWidth="1px">

                            <Columns>
                                <asp:BoundField DataField="SearchBy" HeaderText="SearchBy" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="SearchDate" HeaderText="SearchDate" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="Incident" HeaderText="Incident" ItemStyle-HorizontalAlign="Left" />

                            </Columns>

                            <FooterStyle BackColor="#CCCCCC" />
                            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                            <EmptyDataTemplate>No History Found</EmptyDataTemplate>
                            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                            <EditRowStyle BackColor="#ffff99" Font-Size="8pt" />
                            <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
                            <AlternatingRowStyle BackColor="#CCCCCC" />
                        </asp:GridView>
                    </td>
                </tr>
               
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>


                <tr>
                    <td colspan="4">
                        <asp:Label ID="lbError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                        <asp:Label ID="lbSuccess" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
                    </td>
                </tr>
            </table>

        </div>
    </form>
</body>
</html>
