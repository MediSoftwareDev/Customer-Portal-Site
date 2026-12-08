<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Reports.aspx.vb" Inherits="Customer_Portal.Reports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- REPORTING -->
    <div align="center">
        <table width="65%">
            <tr>
                <td>
                    <h3>Reports</h3>
                </td>
            </tr>
            <tr>
                <td valign="top">
                    <asp:Panel ID="pnlMgmtReports" runat="server" Width="400px">
                        <h2>Company Reports</h2>
                        <a href="MonthEndReportDownload.aspx" id="MonthEndReports" title="Go to Month End reports download" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Month End Reports</a><br />
                        <br />

                        <a href="../Reports/UserReports.aspx?ReportName=ChargesByDateOfService" id="ChargesService" title="Get charge details based on date of service" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Charges by Date of Service</a><br />
                        <a href="../Reports/UserReports.aspx?ReportName=ChargesByDateOfEntry" id="ChargesEntry" title="Get charge details based on date of entry" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Charges by Date of Entry</a><br />
                        <br />
                        <a href="../Reports/UserReports.aspx?ReportName=PaymentsByDateOfService" id="PaymentService" title="Get payment details based on date of service" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Payments by Date of Service</a><br />
                        <a href="../Reports/UserReports.aspx?ReportName=PaymentSummaryByDateOfEntry" id="PaymentSummaryByDateOfEntry" title="Payment Summary By Date of Entry" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Payment Summary by Date of Entry (Deposit Date)</a><br />
                        <a href="../Reports/UserReports.aspx?ReportName=PaymentsByDateOfEntry" id="PaymentsEntry" title="Get payment details based on date of entry" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Payments by Date of Entry (Deposit Date)</a><br />
                        <br />
                        <a href="../Reports/UserReports.aspx?ReportName=RefundsByDateOfService" id="RefundService" title="Get refund details based on date of service" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Refunds by Date of Service</a><br />
                        <a href="../Reports/UserReports.aspx?ReportName=RefundSummaryByDateOfEntry" id="RefundsSummaryEntry" title="Get refunds summary based on date of entry" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Refund Summary by Date of Entry</a><br />
                        <a href="../Reports/UserReports.aspx?ReportName=RefundsByDateOfEntry" id="RefundsEntry" title="Get refund details based on date of entry" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Refunds by Date of Entry</a><br />
                        <br />
                        <a href="../Reports/AdjustmentDetailByDateOfService.aspx" id="AdjustmentsService" title="Get adjustment details based on date of service" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Adjustment/Write-off Detail by Date of Service</a><br />
                        <a href="../Reports/AdjustmentDetailByDateOfEntry.aspx" id="AdjustmentsEntry" title="Get adjustment details based on date of entry" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Adjustment/Write-off Detail by Date of Entry (Deposit Date)</a><br />
                        <br />
                        <a href="../Reports/SignatureHoldReport.aspx" id="lnkSignaruteHoldReport" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Signature Hold Report</a><br />
                        <br />
                        <a href="../Reports/PatientSearch.aspx" id="lnkPatientSearch" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Individual Patient Search</a><br />
                        <br />
                        <a href="../Reports/UserReports.aspx?ReportName=BalanceReport" id="BalanceReport" title="An inclusive report with charge, payment, adjustment, WO, balance and current payor details" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Balance</a><br />

                        <a href="../Reports/NetRevenueComparison.aspx" id="NetRevenue" title="Get summary of charges by month for current and prior year" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Net Revenue Year Comparison</a><br />
                        <a href="../Reports/AveragePaymentPerCall.aspx" id="AveragePayment" title="Get average of payments received per call based on call date" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Average Payment per Call by Call Date</a><br />
                        <a href="../Reports/ClientReview.aspx" id="lnkClienbtReview" title="Client Review (Compare by Month, Quarter, Year)" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Client Review (Compare by Month, Quarter, Year)</a><br />
                        
                    </asp:Panel>
                </td>
                <td valign="top">
                    <asp:Panel ID="pnlAudit" runat="server" Width="300px">

                        <asp:Label ID="lbAudit" runat="server"><h2>Certificate of Insurance</h2></asp:Label>
                        <asp:GridView ID="grdAudit" runat="server"
                            AllowPaging="False"
                            AllowSorting="False"
                            AutoGenerateColumns="False"
                            BackColor="#F7F7F7"
                            GridLines="None"
                            CellPadding="3"
                            ForeColor="Black"
                            
                            ShowHeader="False">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <img alt="" src="~/images/Bullet.png" runat="server" /><asp:LinkButton ID="btnAuditDownload" runat="server" Text='<%#Eval("FileName")%>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command" Font-Size="9pt" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" CssClass="SubMenu" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <FooterStyle BackColor="#CCCCCC" />
                            <EmptyDataTemplate>No files available.</EmptyDataTemplate>
                        </asp:GridView>

                        <asp:Label ID="lbService" runat="server"><h2>Service Organization Controls</h2></asp:Label>
                        <asp:GridView ID="grdService" runat="server"
                            AllowPaging="False"
                            AllowSorting="False"
                            AutoGenerateColumns="False"
                            BackColor="#F7F7F7"
                            GridLines="None"
                            CellPadding="3"
                            ForeColor="Black"
                            ShowHeader="False">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <img alt="" src="~/images/Bullet.png" runat="server" /><asp:LinkButton ID="btnServiceDownload" runat="server" Text='<%#Eval("FileName")%>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command" Font-Size="9pt" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" CssClass="SubMenu" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <FooterStyle BackColor="#CCCCCC" />
                            <EmptyDataTemplate>No files available.</EmptyDataTemplate>
                        </asp:GridView>

                         <asp:Label ID="lbW9" runat="server"><h2>W-9 Form</h2></asp:Label>
                        <asp:GridView ID="grdW9Form" runat="server"
                            AllowPaging="False"
                            AllowSorting="False"
                            AutoGenerateColumns="False"
                            BackColor="#F7F7F7"
                            GridLines="None"
                            CellPadding="3"
                            ForeColor="Black"
                            ShowHeader="False">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <img alt="" src="~/images/Bullet.png" runat="server" /><asp:LinkButton ID="btnW9Download" runat="server" Text='<%#Eval("FileName")%>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command" Font-Size="9pt" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" CssClass="SubMenu" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <FooterStyle BackColor="#CCCCCC" />
                            <EmptyDataTemplate>No files available.</EmptyDataTemplate>
                        </asp:GridView>

                        <asp:Label ID="lbDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>

                        <br />
                        <h3>
                        <a href="../Reports/PatientSafetyPadFiles.aspx" runat="server" id="lnkPatientSafetyPadSearch" visible="False"
                            onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Safety Pad Report</a><br />
                        </h3>
                        <br />

                    </asp:Panel>
                </td>
            </tr>
        </table>
    </div>

</asp:Content>
