<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ClientCompare.aspx.vb" Inherits="Customer_Portal.ClientCompare" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="2" align="left">
                    <h3>Client Review Comparison Report</h3>
                </td>
                <td colspan="1" align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="../Admin/SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="3">Please select a client or clients, enter a begin date and end date then click Run Report. Processing can take a little while so please be patient.</td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>

            <tr>

                <td colspan="3">
                    <table>
                        <tr>
                            <td>Begin Date:
                                <asp:TextBox ID="tbP1BeginDate" runat="server" AutoCompleteType="Disabled" CssClass="datebox" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="tbP1BeginDate" Display="Dynamic" ErrorMessage="* Required" SetFocusOnError="True" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="P1BeginDateValidator" runat="server" ControlToValidate="tbP1BeginDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                            </td>
                            <td></td>
                            <td>End Date:
                                <asp:TextBox ID="tbP1EndDate" runat="server" AutoCompleteType="Disabled" CssClass="datebox" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="tbP1EndDate" Display="Dynamic" ErrorMessage="* Required" SetFocusOnError="True" ForeColor="Red" ValidationGroup="Run"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="P1EndDateValidator" runat="server" ControlToValidate="tbP1EndDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="tbP1BeginDate" ControlToValidate="tbP1EndDate" Type="Date" Operator="GreaterThanEqual" SetFocusOnError="true" Display="Dynamic" ErrorMessage="End Date must be greater than or equal to Begin Date" ForeColor="Red" ValidationGroup="Run"></asp:CompareValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>Select Vendor Group: 
                                <asp:DropDownList ID="ddlVendorGroup" runat="server" Height="24px" Width="100px" AutoPostBack="True"></asp:DropDownList>
                            </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblChooseClients" runat="server" Text="Choose Clients" Font-Bold="true"></asp:Label>
                            </td>
                            <td></td>
                            <td>
                                <asp:Label ID="lblSelectedClients" runat="server" Text="Selected Clients (choose upto 6 clients)" Font-Bold="true"></asp:Label>
                            </td>
                        </tr>
                        <tr>

                            <td>
                                <asp:ListBox ID="lstClients" runat="server" Width="320px" Height="200px"></asp:ListBox>
                            </td>
                            <td>
                                <table width="20px">
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnNext" runat="server" Text="&#8658;" Font-Bold="true" OnClick="btnNext_Click" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnPrevious" runat="server" Text="&#8656;" Font-Bold="true" OnClick="btnPrevious_Click" />

                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnUP" runat="server" Text="&#8657;" Font-Bold="true" OnClick="btnUP_Click" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnDown" runat="server" Text="&#8659;" Font-Bold="true" OnClick="btnDown_Click" /></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnRefreshAll" runat="server" Text="&#8635;" Font-Bold="true" ToolTip="Refresh" OnClick="btnRefreshAll_Click" /></td>
                                    </tr>
                                </table>
                            </td>
                            <td>
                                <asp:ListBox ID="lstSelectedClients" runat="server" Width="320px" Height="200px"></asp:ListBox>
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
                <td colspan="3">
                    <asp:Button ID="btnRunReport" runat="server" Text="Run Report" ValidationGroup="Run" OnClick="btnRunReport_Click" />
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
