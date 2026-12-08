<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="AssignmentReport.aspx.vb" Inherits="Customer_Portal.AssignmentReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="2" align="left">
                    <h3>ESO Assignment Report</h3>
                </td>
                <td align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="../Admin/SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="2">Please select Assignment,Status then click Run Report. Processing may take a little while so please be patient.</td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>

            <tr>
                <td>Select Vendor Group: </td>
                <td>
                    <asp:DropDownList ID="ddlVendorGroup" runat="server" Height="24px" Width="300px" AutoPostBack="True"></asp:DropDownList>
                </td>
                <td></td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td></td>
                <td>* Hold down the CTRL key to select multiple clients.</td>
                <td></td>
            </tr>
            <tr>
                <td>Select One Or More Clients:</td>
                <td>
                    <asp:ListBox ID="lstClients" runat="server" SelectionMode="Multiple" Width="300px" Height="150"></asp:ListBox>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>

            <tr>
                <td style="padding-top: 5px; padding-bottom: 4px" width="15%">Assignment:</td>
                <td style="padding-top: 5px; padding-bottom: 4px">
                    <asp:DropDownList ID="ddlAssignment" runat="server" AutoPostBack="False" Height="22px" Width="300">
                    </asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td style="padding-top: 5px; padding-bottom: 4px" width="15%">Assignment:</td>
                <td style="padding-top: 5px; padding-bottom: 4px">
                    <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="False" Height="22px" Width="100px">
                        <asp:ListItem Value="99" Text="All" Selected="True"></asp:ListItem>
                        <asp:ListItem Value="0" Text="Patient Needed"></asp:ListItem>
                        <asp:ListItem Value="1" Text="New"></asp:ListItem>
                        <asp:ListItem Value="2" Text="Ready To Bill"></asp:ListItem>
                        <asp:ListItem Value="3" Text="Billed"></asp:ListItem>
                        <asp:ListItem Value="4" Text="Closed"></asp:ListItem>
                        <asp:ListItem Value="5" Text="Billing Audit Failure"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Button ID="btnRunReport" runat="server" Text="Run Report" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Label ID="lbError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                </td>
            </tr>
        </table>

    </div>
</asp:Content>
