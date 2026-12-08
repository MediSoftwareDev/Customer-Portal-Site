<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ClientReview_2year2Qtr_Allclients.aspx.vb" Inherits="Customer_Portal.ClientReview_2year2Qtr_Allclients" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
    <script type="text/javascript">

        function yearsDiff(d1, d2) { let date1 = new Date(d1); let date2 = new Date(d2); let yearsDiff = date2.getFullYear() - date1.getFullYear(); return yearsDiff; }

        function monthsDiff(d1, d2) { let date1 = new Date(d1); let date2 = new Date(d2); let years = yearsDiff(d1, d2); let months = (years * 12) + (date2.getMonth() - date1.getMonth()); return months; }

        function checkDateDiff() {

            var p1BeginDate = document.getElementById("<%= tbP1BeginDate.ClientID %>").value
            var p1EndDate = document.getElementById("<%= tbP1EndDate.ClientID %>").value

            var p2BeginDate = document.getElementById("<%= tbP2BeginDate.ClientID %>").value
            var p2EndDate = document.getElementById("<%= tbP2EndDate.ClientID %>").value

            var p3BeginDate = document.getElementById("<%= tbQ1BeginDate.ClientID %>").value
            var p3EndDate = document.getElementById("<%= tbQ1EndDate.ClientID %>").value

            var p4BeginDate = document.getElementById("<%= tbQ2BeginDate.ClientID %>").value
            var p4EndDate = document.getElementById("<%= tbQ2EndDate.ClientID %>").value

            if (monthsDiff(p1BeginDate, p1EndDate) > 11) {
                alert("Period 1 Date Range difference should be less than or equal to 12 months")
                return false
            }

            if (monthsDiff(p2BeginDate, p2EndDate) > 11) {
                alert("Period 2 Date Range difference should be less than or equal to 12 months")
                return false
            }

            if (monthsDiff(p3BeginDate, p3EndDate) > 3) {
                alert("Quarter 1 Date Range difference should be less than or equal to 3 months")
                return false
            }

            if (monthsDiff(p4BeginDate, p4EndDate) > 3) {
                alert("Quarter 2 Date Range difference should be less than or equal to 3 months")
                return false
            }

            return true
        }

    </script>

        <!-- CLIENT REVIEW -->
    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="2" align="left"><h3>Two year and Two quarter Client Review Report with Clients Selection</h3></td>
                 <td align="right"><asp:HyperLink ID="HyperLink1" runat="server"  NavigateUrl="../Admin/SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="5">Please select a client or clients, enter a begin and end date for each period then click Run Report. Processing can take a little while so please be patient.</td>
            </tr>
            
           <tr><td><br /></td></tr>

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
                <td>Select One Or More Clients:</td>
                <td colspan="1">
                    <asp:ListBox ID="lstClients" runat="server" SelectionMode="Multiple"  Width="300px" Height="150"></asp:ListBox>
                </td>
                <td colspan="2">* Hold down the CTRL key to select multiple clients.</td>
            </tr>
          

            <tr><td><br /></td></tr>
            <tr>
                <td colspan="5">
                    <table>
                        <tr>
                            <td>Data to Display:</td>
                            <td>
                                <asp:DropDownList ID="ddlVersion" runat="server" AutoPostBack="true" Height="24px">
                                    <asp:ListItem Value="DOE">Date of Entry</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td width="10px"></td>
                            <td colspan="3">* Date Range difference should be less than or equal to 12 months. </td>
                        </tr>
                        <tr>
                            <td>Year 1 Begin Date:</td>
                            <td>
                                <asp:TextBox ID="tbP1BeginDate" runat="server" CssClass="datebox" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="tbP1BeginDate" Display="Dynamic" ErrorMessage="* Required" SetFocusOnError="True" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="P1BeginDateValidator" runat="server" ControlToValidate="tbP1BeginDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                            </td>
                            <td width="10px"></td>
                             <td>Year 1 End Date:</td>
                            <td>
                                <asp:TextBox ID="tbP1EndDate" runat="server" CssClass="datebox" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="tbP1EndDate" Display="Dynamic" ErrorMessage="* Required" SetFocusOnError="True" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="P1EndDateValidator" runat="server" ControlToValidate="tbP1EndDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="tbP1BeginDate" ControlToValidate="tbP1EndDate" Type="Date" Operator="GreaterThanEqual" SetFocusOnError="true" Display="Dynamic" ErrorMessage="End Date must be greater than or equal to Begin Date" ForeColor="Red" ValidationGroup="Run"></asp:CompareValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>Year 2 Begin Date:</td>
                            <td>
                                <asp:TextBox ID="tbP2BeginDate" runat="server" CssClass="datebox" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="tbP2BeginDate" Display="Dynamic" ErrorMessage="* Required" SetFocusOnError="True" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="P2BeginDateValidator" runat="server" ControlToValidate="tbP2BeginDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                            </td>
                            <td width="10px"></td>
                            <td>Year 2 End Date:</td>
                            <td>
                                <asp:TextBox ID="tbP2EndDate" runat="server" CssClass="datebox" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="tbP2EndDate" Display="Dynamic" ErrorMessage="* Required" SetFocusOnError="True" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="P2EndDateValidator" runat="server" ControlToValidate="tbP2EndDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                                <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToCompare="tbP2BeginDate" ControlToValidate="tbP2EndDate" Type="Date" Operator="GreaterThanEqual" SetFocusOnError="true" Display="Dynamic" ErrorMessage="End Date must be greater than or equal to Begin Date" ForeColor="Red" ValidationGroup="Run"></asp:CompareValidator>
                            </td>
                            
                        </tr>
                            <tr>
                            <td>Quarter 1 Begin Date:</td>
                            <td>
                                <asp:TextBox ID="tbQ1BeginDate" runat="server" CssClass="datebox" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="tbQ1BeginDate" Display="Dynamic" ErrorMessage="* Required" SetFocusOnError="True" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="tbQ1BeginDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                            </td>
                            <td width="10px"></td>
                             <td>Quarter 1 End Date:</td>
                            <td>
                                <asp:TextBox ID="tbQ1EndDate" runat="server" CssClass="datebox" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="tbQ1EndDate" Display="Dynamic" ErrorMessage="* Required" SetFocusOnError="True" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="tbQ1EndDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                                <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToCompare="tbQ1BeginDate" ControlToValidate="tbQ1EndDate" Type="Date" Operator="GreaterThanEqual" SetFocusOnError="true" Display="Dynamic" ErrorMessage="End Date must be greater than or equal to Begin Date" ForeColor="Red" ValidationGroup="Run"></asp:CompareValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>Quarter 2 Begin Date:</td>
                            <td>
                                <asp:TextBox ID="tbQ2BeginDate" runat="server" CssClass="datebox" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="tbQ2BeginDate" Display="Dynamic" ErrorMessage="* Required" SetFocusOnError="True" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="tbQ2BeginDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                            </td>
                            <td width="10px"></td>
                            <td>Quarter 2 End Date:</td>
                            <td>
                                <asp:TextBox ID="tbQ2EndDate" runat="server" CssClass="datebox" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="tbQ2EndDate" Display="Dynamic" ErrorMessage="* Required" SetFocusOnError="True" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="tbQ2EndDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                                <asp:CompareValidator ID="CompareValidator4" runat="server" ControlToCompare="tbQ2BeginDate" ControlToValidate="tbQ2EndDate" Type="Date" Operator="GreaterThanEqual" SetFocusOnError="true" Display="Dynamic" ErrorMessage="End Date must be greater than or equal to Begin Date" ForeColor="Red" ValidationGroup="Run"></asp:CompareValidator>
                            </td>
                            
                        </tr>
                    </table>
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="4"><asp:Button ID="btnRunReport" runat="server" Text="Run Report" ValidationGroup="Run" OnClientClick="if(Page_ClientValidate()) return checkDateDiff();"  /></td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="4">
                    <asp:Label ID="lbError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                </td>
            </tr>
        </table>

    </div>

</asp:Content>
