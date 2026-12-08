<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="PaymentDetailByDateOfEntryGB.aspx.vb" Inherits="Customer_Portal.PaymentDetailByDateOfEntryGB" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- PAYMENT DETAIL BY DATE OF ENTRY -->
    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="2" align="left">
                    <h3>Payment Detail By Date of Entry (Group by CheckNumber)</h3>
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
                <td></td>
                <td>* Hold down the CTRL key to select multiple clients.</td>
                <td></td>
            </tr>
            <tr>
                <td>Select One Or More Clients:</td>
                <td>
                    <asp:ListBox ID="lstClients" runat="server" SelectionMode="Multiple" Height="150"></asp:ListBox>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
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
            <tr>
                <td style="white-space: nowrap">Data To Display:</td>
                <td>
                    <asp:RadioButton ID="RadioButton1" runat="server" Checked="True" GroupName="MVA" TextAlign="Left" Text="ALS/BLS Data" />&nbsp;&nbsp;&nbsp;
                <asp:RadioButton ID="RadioButton2" runat="server" GroupName="MVA" TextAlign="Left" Text="MVA Data" /></td>
            </tr>
            <tr>
                <td>Show Only:</td>
                <td>
                    <asp:CheckBox ID="chkNonTX" runat="server" Checked="False" Text="Non TransPorts" TextAlign="Left" />
                    <asp:CheckBox ID="chkNonEM" runat="server" Checked="False" Text="Non Emergency" TextAlign="Left" />
                </td>
            </tr>
            <tr id="trESSplit" runat="server" visible="true">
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
                    <asp:Button ID="btnRunReport" runat="server" Text="Run Report" ValidationGroup="RunReport" /></td>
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

