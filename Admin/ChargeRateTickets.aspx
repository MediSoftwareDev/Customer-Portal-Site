<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ChargeRateTickets.aspx.vb" Inherits="Customer_Portal.ChargeRateTickets" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <script type="text/javascript">

        function validateDates() {

            var fromDateStr = document.getElementById("<%= txtFromDate.ClientID %>").value
            var toDateStr = document.getElementById("<%= txtToDate.ClientID %>").value

          

            if (fromDateStr == '' && toDateStr == '') {
                return true;
            }

            if (fromDateStr != '' && toDateStr == '') {
                alert("Invalid: Choose To Date to apply filter");
                return false;
            }


            if (toDateStr != '' && fromDateStr == '' ) {
                alert("Invalid: Choose From Date to apply filter");
                return false;
            }


            // Convert input strings to Date objects 
            const fromdt = new Date(fromDateStr);
            const todt = new Date(toDateStr);


            // Check if fromDate is less than toDate 
            if (fromdt < todt) {
                return true;
            }
            else {
                alert("Invalid: From date should be less than To date.");
                return false;
            }
        }

    </script>

    <!-- MAINTAIN COMPANY -->
    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="2" align="left" width="50%">
                    <h3>Charge Rate Change Tickets</h3>
                </td>
                <td align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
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
                            <td>
                                <asp:Label ID="lblSearch" runat="server" Text="Company Name/Code like "></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblFileStatus" runat="server" Text="File Status: "></asp:Label></td>
                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date (MM/DD/YYYY): "></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblToDate" runat="server" Text="To (MM/DD/YYYY):"></asp:Label>
                            </td>
                            <td colspan="2"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:TextBox ID="txtSearch" runat="server" Text=""></asp:TextBox>
                            </td>

                            <td>
                                <asp:DropDownList ID="ddlFileStatus" runat="server">
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">Pending</asp:ListItem>
                                    <asp:ListItem Value="2">InProgress</asp:ListItem>
                                    <asp:ListItem Value="3">Completed</asp:ListItem>
                                    <asp:ListItem Value="4">InValid</asp:ListItem>
                                </asp:DropDownList></td>

                            <td>
                                <asp:TextBox ID="txtFromDate" runat="server" Text="" CssClass="datebox"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="BeginDateValidator" runat="server" ControlToValidate="txtFromDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="RunReport" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>

                            </td>

                            <td>
                                <asp:TextBox ID="txtToDate" runat="server" Text="" CssClass="datebox"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="EndDateValidator" runat="server" ControlToValidate="txtToDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="RunReport" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                            </td>
                            <td>
                                <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="button" OnClientClick="if(Page_ClientValidate()) return validateDates();" />
                            </td>
                            <td>
                                <asp:Button ID="btnClearFilter" Text="Clear All" runat="server" CssClass="button" />
                            </td>
                            <td></td>
                            <td align="right" valign="bottom">
                                <asp:LinkButton ID="lbExportExcel" runat="server" ValidationGroup="RunReport" CssClass="ExportLink">Export To Excel</asp:LinkButton></td>
                        </tr>
                    </table>
                </td>
            </tr>

            <tr>
                <td colspan="3">
                    <asp:GridView ID="gvChargeRates" runat="server"
                        OnRowEditing="gvChargeRates_RowEditing"
                        OnRowCancelingEdit="gvChargeRates_RowCancelEdit"
                        OnRowUpdating="gvChargeRates_RowUpdating"
                        AutoGenerateDeleteButton="false"
                        AutoGenerateEditButton="true"
                        AllowPaging="True"
                        AllowSorting="True"
                        AutoGenerateColumns="False"
                        CellPadding="3"
                        ForeColor="Black"
                        GridLines="Vertical"
                        PageSize="50"
                        BackColor="White"
                        BorderColor="#999999"
                        BorderStyle="Solid"
                        BorderWidth="1px">
                        <Columns>

                            <asp:TemplateField HeaderText="Form ID" ItemStyle-HorizontalAlign="Center" SortExpression="SeqID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol">
                                <ItemTemplate>
                                    <asp:Label ID="lbSeqID" runat="server" Text='<%# Bind("SeqID")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Company Code" ItemStyle-HorizontalAlign="Center" SortExpression="AccessCode">
                                <ItemTemplate>
                                    <asp:Label ID="lbCompanyNumber" runat="server" Text='<%# Bind("AccessCode")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Company Name" SortExpression="DisplayCompanyName">
                                <ItemStyle Width="350px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbDisplayCompanyName" runat="server" Text='<%# Bind("DisplayCompanyName")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="File Name" SortExpression="FileName">
                                <ItemStyle Width="350px" />
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnDownload" runat="server" Text='<%#Eval("FileName") %>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Uploaded Date" SortExpression="FileUploadedDate">
                                <ItemTemplate>
                                    <asp:Label ID="lbFileUploadedDate" runat="server" Text='<%# Bind("FileUploadedDate")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Action By" SortExpression="FileLastActionBy">
                                <ItemTemplate>
                                    <asp:Label ID="lbFileLastActionBy" runat="server" Text='<%# Bind("FileLastActionBy")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Action Date" SortExpression="FileLastActionDate">
                                <ItemTemplate>
                                    <asp:Label ID="lbFileLastActionDate" runat="server" Text='<%# Bind("FileLastActionDate")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="File Status">
                                <ItemTemplate>
                                    <asp:Label ID="lbFileStatus" runat="server" Text='<%# Bind("FileStatusDesc")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:DropDownList ID="ddlFileStatus" runat="server" SelectedValue='<%# Bind("FileStatus")%>' Height="20px" Font-Size="8pt">
                                        <asp:ListItem Value="1">Pending</asp:ListItem>
                                        <asp:ListItem Value="2">InProgress</asp:ListItem>
                                        <asp:ListItem Value="3">Completed</asp:ListItem>
                                        <asp:ListItem Value="4">InValid</asp:ListItem>
                                    </asp:DropDownList>
                                </EditItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>No Charge Rates found.</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <EditRowStyle BackColor="#ffff99" Font-Size="8pt" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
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
                    <asp:Label ID="lbSuccess" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
                </td>
            </tr>
        </table>
    </div>

</asp:Content>
