<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FacilitySummaryReport.aspx.vb" Inherits="Customer_Portal.FacilitySummaryReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="2" align="left">
                    <h3>Facility Summary Report</h3>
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
                <td colspan="2">Please select a client or clients, enter a begin and end date, Report Type, then click Run Report. Processing may take a little while so please be patient.</td>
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
                <td style="padding-top: 5px; padding-bottom: 4px" width="15%">Report To Run by Payer:</td>
                <td style="padding-top: 5px; padding-bottom: 4px">
                    <asp:DropDownList ID="ddlReportType" runat="server" AutoPostBack="false" Height="22px" Width="160px">
                        <asp:ListItem Value="All" Selected="True">All</asp:ListItem>
                        <asp:ListItem Value="Correctional">Correctional</asp:ListItem>
                        <asp:ListItem Value="Non-Correctional">Non-Correctional</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td>
                    <br />
                </td>
            </tr>

            <tr>
                <td width="15%">Aging Date:</td>
                <td>
                    <asp:TextBox ID="tbAgingDate" runat="server" CssClass="datebox" />
                    <asp:RequiredFieldValidator ID="RequiredAgingDate" runat="server" ControlToValidate="tbAgingDate" SetFocusOnError="True" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="RunReport"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr id="trESSplit" runat="server">
                <td>Report Type:</td>
                <td colspan="4">
                    <asp:RadioButtonList ID="rdbtnESSplit" runat="server" RepeatDirection="Horizontal" TextAlign="Left">
                        <asp:ListItem Value="2" Selected="True">All</asp:ListItem>
                        <asp:ListItem Value="1">Emergency</asp:ListItem>
                        <asp:ListItem Value="0">Non-Emergency</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Button ID="btnRunReport" runat="server" Text="Run Report" ValidationGroup="RunReport" />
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
