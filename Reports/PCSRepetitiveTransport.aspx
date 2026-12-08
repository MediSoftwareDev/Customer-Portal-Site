<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="PCSRepetitiveTransport.aspx.vb" Inherits="Customer_Portal.PCSReptitiveTransport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="3" align="left">
                    <h3>PCS Reptitive Transport Report</h3>
                </td>
                <td colspan="2" align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="../Admin/SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>

            <tr>
                <td colspan="5">Please select a client or clients, enter a begin and end date, Report Type, then click Run Report. Processing may take a little while so please be patient.</td>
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
                <td>Select One Or More Clients:</td>
                <td colspan="2">
                    <asp:ListBox ID="lstClients" runat="server" SelectionMode="Multiple" Width="300px" Height="150"></asp:ListBox>
                </td>
                <td colspan="2">* Hold down the CTRL key to select multiple clients.</td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <table>
                        <tr>
                            <td width="15%">Report Type:</td>
                            <td>
                                <asp:DropDownList ID="ddlReportType" runat="server" AutoPostBack="false" Height="22px" Width="160px">
                                    <asp:ListItem Value="SummaryReport">Summary Report</asp:ListItem>
                                    <asp:ListItem Value="DetailReport">Detail Report</asp:ListItem>
                                </asp:DropDownList>
                            </td>

                            <td style="padding-top: 5px; padding-bottom: 4px" width="15%">Report By:</td>
                            <td style="padding-top: 5px; padding-bottom: 4px">
                                <asp:DropDownList ID="ddlReportBy" runat="server" AutoPostBack="false" Height="22px" Width="160px">
                                    <asp:ListItem Value="DOE">Date of Entry</asp:ListItem>
                                    <asp:ListItem Value="DOS">Date of Service</asp:ListItem>
                                </asp:DropDownList>
                            </td>

                        </tr>
                        <tr>

                            <td width="15%">PCS Type:</td>
                            <td>
                                <asp:DropDownList ID="ddlPCSType" runat="server" AutoPostBack="false" Height="22px" Width="160px">
                                    <asp:ListItem Value="All">All</asp:ListItem>
                                    <asp:ListItem Value="Valid PCS on File">Valid PCS on File</asp:ListItem>
                                    <asp:ListItem Value="PCS Needed">PCS Needed</asp:ListItem>
                                    <asp:ListItem Value="No PCS Needed">No PCS Needed</asp:ListItem>
                                </asp:DropDownList>
                            </td>

                            <td width="15%">Begin Date:</td>
                            <td>
                                <asp:TextBox ID="tbBeginDate" runat="server" CssClass="datebox" />
                                <asp:RequiredFieldValidator ID="RequiredBeginDate" runat="server" ControlToValidate="tbBeginDate" SetFocusOnError="True" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="RunReport"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="BeginDateValidator" runat="server" ControlToValidate="tbBeginDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="RunReport" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                            </td>

                        </tr>

                        <tr>
                            <td width="15%">Patient Name like:</td>
                            <td>
                                <asp:TextBox ID="txtPatientName" runat="server" Width="153px" MaxLength="100"></asp:TextBox>
                            </td>
                            <td>End Date:</td>
                            <td>
                                <asp:TextBox ID="tbEndDate" runat="server" CssClass="datebox" />
                                <asp:RequiredFieldValidator ID="RequiredEndDate" runat="server" ControlToValidate="tbEndDate" SetFocusOnError="True" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="RunReport"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="EndDateValidator" runat="server" ControlToValidate="tbEndDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="RunReport" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                            </td>

                        </tr>
                        <tr>
                            <td colspan="5">
                                <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToCompare="tbBeginDate" ControlToValidate="tbEndDate" Type="Date" Operator="GreaterThanEqual" SetFocusOnError="true" Display="Dynamic" ErrorMessage="End Date must be greater than or equal to Begin Date" ForeColor="Red" ValidationGroup="RunReport"></asp:CompareValidator></td>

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
