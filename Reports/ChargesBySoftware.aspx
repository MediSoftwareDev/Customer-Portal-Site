<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ChargesBySoftware.aspx.vb" Inherits="Customer_Portal.ChargesBySoftware" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="2" align="left">
                    <h3>Charge Report By Software</h3>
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
                <td style="padding-top: 5px; padding-bottom: 4px" width="15%">Report To Run:</td>
                <td style="padding-top: 5px; padding-bottom: 4px">
                    <asp:DropDownList ID="ddlReportRun" runat="server" AutoPostBack="false" Height="22px" Width="290px">
                        <asp:ListItem Value="ChargeSummary">Charges Summary by Software</asp:ListItem>
                        <asp:ListItem Value="ChargeDetail">Charges Detail by Software</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td style="padding-top: 5px; padding-bottom: 4px" width="15%">Report To Run:</td>
                <td style="padding-top: 5px; padding-bottom: 4px">
                    <asp:DropDownList ID="ddlReportType" runat="server" AutoPostBack="false" Height="22px" Width="160px">
                        <asp:ListItem Value="DOE">Date of Entry</asp:ListItem>
                        <asp:ListItem Value="DOS">Date of Service</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td width="15%">Software:</td>
                <td>
                    <asp:DropDownList ID="ddlSoftware" runat="server" AutoPostBack="false" Height="22px" Width="160px">
                        <asp:ListItem Value="ESO">ESO</asp:ListItem>
                        <asp:ListItem Value="Tritech">Tritech</asp:ListItem>
                        <asp:ListItem Value="All">All</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td width="15%">Begin Date:</td>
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
            <tr>
                <td>Data To Display:</td>
                <td>
                    <asp:RadioButton ID="RadioButton1" runat="server" Checked="True" GroupName="MVA" TextAlign="Left" Text="ALS/BLS Data" />
                    <asp:RadioButton ID="RadioButton2" runat="server" GroupName="MVA" TextAlign="Left" Text="MVA Data" />
                </td>
            </tr>
            <tr>
                <td>Show Only:</td>
                <td>
                    <asp:CheckBox ID="chkNonTX" runat="server" Checked="False" Text="Non TransPorts" TextAlign="Left" />
                    <asp:CheckBox ID="chkNonEM" runat="server" Checked="False" Text="Non Emergency" TextAlign="Left" />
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
                <td style="padding-top: 5px;" width="15%">File Format:</td>
                <td style="padding-top: 5px;">
                    <asp:DropDownList ID="ddlFormat" runat="server" Height="20px">
                        <asp:ListItem Selected="True">PDF</asp:ListItem>
                        <asp:ListItem>Excel</asp:ListItem>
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
