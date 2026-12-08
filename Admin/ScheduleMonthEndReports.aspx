<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ScheduleMonthEndReports.aspx.vb" Inherits="Customer_Portal.ScheduleMonthEndReports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- SCHEDULE MONTH END REPORTS -->
    <div align="center">

        <table width="70%">
            <tr>
                <td colspan="2" align="left" width="20%"><h3>Schedule Month End Reports</h3></td>
                <td colspan="2" align="right"><asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr><td colspan="4"><p>Schedule when MEDL monthly reports: Payment Detail by Date of Entry, Adjustments/Write-offs by Date of Entry, Payment Summary by Date of Entry.</p></td></tr>
            <tr><td colspan="4"></td></tr>
            <tr>
                <td style="white-space:nowrap" width="25%">Run Date:&nbsp;<asp:TextBox ID="txtRunDate" runat="server" CssClass="datebox" Width="80px" />
                    <asp:RequiredFieldValidator ID="RequiredRunDate" runat="server" SetFocusOnError="true" ControlToValidate="txtRunDate" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RunDateValidator" runat="server" ControlToValidate="txtRunDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                </td>
                <td style="white-space:nowrap" width="25%">Report Start Date:&nbsp;<asp:TextBox ID="txtStartDate" runat="server" CssClass="datebox" Width="80px" />
                    <asp:RequiredFieldValidator ID="RequiredStartDate" runat="server" SetFocusOnError="true" ControlToValidate="txtStartDate" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="StartDateValidator" runat="server" ControlToValidate="txtStartDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                </td> 
                <td style="white-space:nowrap">Report End Date:&nbsp;<asp:TextBox ID="txtEndDate" runat="server" CssClass="datebox" Width="80px" />
                    <asp:RequiredFieldValidator ID="RequiredEndDate" runat="server" SetFocusOnError="true" ControlToValidate="txtEndDate" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="EndDateValidator" runat="server" ControlToValidate="txtEndDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                </td>
                <td><p style="color: #99CC00">Processing begins at 6:00pm on scheduled day.</p></td>
            </tr>
            <tr><td colspan="4"><br /></td></tr>
            <tr>
                <td colspan="4">Previous Schedule:  <asp:Label ID="lbPrevRunDate" runat="server" ForeColor="DarkCyan" /></td>
            </tr>
            <tr><td colspan="4"><br /></td></tr>
            <tr>
                <td colspan="4">
                <asp:Button ID="btnSave" runat="server" Text="Save Schedule" Height="34px" ValidationGroup="Run" />
            </td>
            </tr>
            <tr><td colspan="4"><br /></td></tr>
            <tr>
                <td colspan="4">
                    <asp:Label ID="lbError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    <asp:Label ID="lbNotify" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
                </td>
            </tr>
        </table>
    </div>

 </asp:Content>
