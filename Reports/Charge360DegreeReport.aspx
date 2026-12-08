<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Charge360DegreeReport.aspx.vb" Inherits="Customer_Portal.Charge360DegreeReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="2" align="left">
                    <h3>Charge 360 Degree Report</h3>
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
                <td colspan="2">Please select a client or clients, enter a begin and end date, then click Run Report. Processing may take a little while so please be patient.</td>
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
                    <asp:ListBox ID="lstClients" runat="server" SelectionMode="Multiple" Height="150" Width="350"></asp:ListBox>
                </td>
            </tr>

            <tr>
                <td style="padding-top: 5px; padding-bottom: 4px" width="20%">Current Payer Group:</td>
                <td style="padding-top: 5px; padding-bottom: 4px">
                    <asp:DropDownList ID="ddlPayerGroup" runat="server" AutoPostBack="False" Height="22px" Width="350px">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td style="padding-top: 5px; padding-bottom: 4px" width="15%">Accident Type:</td>
                <td style="padding-top: 5px; padding-bottom: 4px">
                    <asp:DropDownList ID="ddlAccident" runat="server" AutoPostBack="false" Height="22px" Width="160px">
                        <asp:ListItem Value="All" Selected="True">All</asp:ListItem>
                        <asp:ListItem Value="AA">Auto Accident</asp:ListItem>
                         <asp:ListItem Value="EM">Employment</asp:ListItem>
                         <asp:ListItem Value="OA">Other Accident</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td style="padding-top: 5px; padding-bottom: 4px" width="15%">Report To Run:</td>
                <td style="padding-top: 5px; padding-bottom: 4px">
                    <asp:DropDownList ID="ddlReportType" runat="server" AutoPostBack="false" Height="22px" Width="160px">
                        <asp:ListItem Value="DOE">Charge by DOE</asp:ListItem>
                        <asp:ListItem Value="DOS">Charge by DOS</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td width="10%">Begin Date:</td>
                <td>
                    <asp:TextBox ID="tbBeginDate" runat="server" CssClass="datebox" />
                    <asp:RequiredFieldValidator ID="RequiredBeginDate" runat="server" ControlToValidate="tbBeginDate" SetFocusOnError="True" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="RunReport"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="BeginDateValidator" runat="server" ControlToValidate="tbBeginDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="RunReport" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
                <td>End Date:</td>
                <td>
                    <asp:TextBox ID="tbEndDate" runat="server" CssClass="datebox" />
                    <asp:RequiredFieldValidator ID="RequiredEndDate" runat="server" ControlToValidate="tbEndDate" SetFocusOnError="True" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="RunReport"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="EndDateValidator" runat="server" ControlToValidate="tbEndDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="RunReport" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr id="trESSplit" runat="server">
                <td>Report Type:</td>
                <td>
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
                <td colspan="4">
                    <asp:Button ID="btnRunReport" runat="server" Text="Run Report" ValidationGroup="RunReport" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Label ID="lbError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
