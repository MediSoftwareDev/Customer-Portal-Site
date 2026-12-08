<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ClientReview_Consolidated.aspx.vb" Inherits="Customer_Portal.ClientReview_Consolidated" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- CLIENT REVIEW CONSOLIDATED -->
    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="2" align="left">
                    <h3>Client Review Consolidated</h3>
                </td>
                <td align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="../Admin/SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="4">Please select a client or clients, enter a begin date and end date for each period then click Run Report. Processing can take a little while so please be patient.</td>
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
                <td colspan="2"></td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td></td>
                <td colspan="2">* Hold down the CTRL key to select multiple clients.</td>
            </tr>
            <tr>
                <td>Select One Or More Clients:</td>
                <td>
                    <asp:ListBox ID="lstClients" runat="server" SelectionMode="Multiple" Width="300px" Height="150"></asp:ListBox>
                </td>

            </tr>

            <tr>
                <td colspan="4">
                    <table>
                        <tr>
                            <td>Exclude No Run Clients for Past 6 Months:</td>
                            <td>
                                <asp:CheckBox ID="chkExcludeNoRuns" runat="server" Checked="false" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <table>
                        <tr>
                            <td>Report to Run:</td>
                            <td>
                                <asp:DropDownList ID="ddlReportToRun" runat="server" AutoPostBack="true" Height="24px" Width="155px">
                                    <asp:ListItem Value="DOE">Date of Entry</asp:ListItem>
                                    <asp:ListItem Value="DOS">Date of Service</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td colspan="3"></td>
                        </tr>
                        <tr>
                            <td>Period 1 Begin Date:</td>
                            <td>
                                <asp:TextBox ID="tbP1BeginDate" runat="server" CssClass="datebox" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="tbP1BeginDate" Display="Dynamic" ErrorMessage="* Required" SetFocusOnError="True" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="P1BeginDateValidator" runat="server" ControlToValidate="tbP1BeginDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                            </td>
                            <td width="10px"></td>
                            <td>Period 2 Begin Date:</td>
                            <td>
                                <asp:TextBox ID="tbP2BeginDate" runat="server" CssClass="datebox" />
                                <asp:RegularExpressionValidator ID="P2BeginDateValidator" runat="server" ControlToValidate="tbP2BeginDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>Period 1 End Date:</td>
                            <td>
                                <asp:TextBox ID="tbP1EndDate" runat="server" CssClass="datebox" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="tbP1EndDate" Display="Dynamic" ErrorMessage="* Required" SetFocusOnError="True" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="P1EndDateValidator" runat="server" ControlToValidate="tbP1EndDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="tbP1BeginDate" ControlToValidate="tbP1EndDate" Type="Date" Operator="GreaterThanEqual" SetFocusOnError="true" Display="Dynamic" ErrorMessage="End Date must be greater than or equal to Begin Date" ForeColor="Red" ValidationGroup="Run"></asp:CompareValidator>
                            </td>
                            <td width="10px"></td>
                            <td>Period 2 End Date:</td>
                            <td>
                                <asp:TextBox ID="tbP2EndDate" runat="server" CssClass="datebox" />
                                <asp:RegularExpressionValidator ID="P2EndDateValidator" runat="server" ControlToValidate="tbP2EndDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                                <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToCompare="tbP2BeginDate" ControlToValidate="tbP2EndDate" Type="Date" Operator="GreaterThanEqual" SetFocusOnError="true" Display="Dynamic" ErrorMessage="End Date must be greater than or equal to Begin Date" ForeColor="Red" ValidationGroup="Run"></asp:CompareValidator>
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
                    </table>
                </td>
            </tr>

            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Button ID="btnRunReport" runat="server" Text="Run Report" ValidationGroup="Run" />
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
                </td>
            </tr>
        </table>
    </div>

</asp:Content>
