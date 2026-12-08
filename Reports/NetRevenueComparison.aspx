<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="NetRevenueComparison.aspx.vb" Inherits="Customer_Portal.NetRevenueComparison" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- NET REVENUE COMPARISON -->
    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="2" align="left"><h3>Net Revenue Year Comparison - Current Year vs Prior Year</h3></td>
                <td colspan="2" align="right"><asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="../Reports.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Reports</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="4">
                    <p>Please enter a begin date as the first month to begin comparison, then click Run Report. Processing may take a little while so please be patient.</p>
                </td>
            </tr>
            <tr>
                <td width="10%">Begin Date:</td>
                <td><asp:TextBox ID="tbBeginDate" runat="server" CssClass="datebox" />
                    <asp:RequiredFieldValidator ID="RequiredBeginDate" runat="server" ControlToValidate="tbBeginDate" SetFocusOnError="True" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="RunReport"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="BeginDateValidator" runat="server" ControlToValidate="tbBeginDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="RunReport" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
                <td>File Format:</td>
                <td><asp:DropDownList ID="ddlFormat" runat="server" Height="20px">
                        <asp:ListItem Selected="True">PDF</asp:ListItem>
                        <asp:ListItem>Excel</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="4"><asp:Button ID="btnRunReport" runat="server" Text="Run Report" ValidationGroup="RunReport" /></td>
            </tr>
            <tr><td colspan="4"><br /></td></tr>
            <tr>
                <td colspan="4">
                    <asp:Label ID="lbError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                </td>
            </tr>
        </table>
    </div>

 </asp:Content>

