<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ExecutivePerformanceReport.aspx.vb" Inherits="Customer_Portal.ExecutivePerformanceReport" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">

    <script type="text/javascript">

        function checkDateDiff() {

            var tbCutOffDate = document.getElementById("<%= tbCutOffDate.ClientID %>").value
            const inputDate = new Date(tbCutOffDate);
            const currentDate = new Date();
            const diffTime = inputDate - currentDate;
            const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
            
            if (diffDays >=0 ) {
                alert("Cutoff Date should be less than today's Date")
                return false
            }

            return true
        }

    </script>

    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="2" align="left">
                    <h3>Executive Performance Report</h3>
                </td>
                <td align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="../Admin/SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="5">Please select a client or clients, enter a begin and end date, Receipt Type, then click Run Report. Processing may take a little while so please be patient.</td>
            </tr>
             <tr>
                <td colspan="5">The report is 24 hours behind from the current data.</td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td>Select Vendor Group: </td>
                <td colspan="2">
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
                <td colspan="2">
                    <asp:ListBox ID="lstClients" runat="server" SelectionMode="Multiple" Width="300px"  Height="150"></asp:ListBox>
                </td>
                <td colspan="2">* Hold down the CTRL key to select multiple clients.</td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>


            <tr>
                <td width="15%">CutOff Date:</td>
                <td>
                    <asp:TextBox ID="tbCutOffDate" runat="server" CssClass="datebox" />
                    <asp:RequiredFieldValidator ID="RequiredBeginDate" runat="server" ControlToValidate="tbCutOffDate" SetFocusOnError="True" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="RunReport"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="BeginDateValidator" runat="server" ControlToValidate="tbCutOffDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="RunReport" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                </td>
            </tr>

            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Button ID="btnRunReport" runat="server" Text="Run Report" ValidationGroup="RunReport" OnClientClick="if(Page_ClientValidate()) return checkDateDiff();" />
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
