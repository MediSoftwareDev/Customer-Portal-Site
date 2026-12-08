<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="AuditReports.aspx.vb" Inherits="Customer_Portal.AuditReports" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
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
                    <asp:Panel ID="pnlMgmtReports" runat="server" Width="350px">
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

                        <a href="../Reports/AgingReport_Audit.aspx" id="lnkAgingReports" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Combined Aging Reports</a><br />
                        <a href="../Reports/MedicareMCO_Audit.aspx" id="lnkMedicareHMO" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Medicare And Medicare MCO</a><br />
                        <a href="../Reports/MedicaidMCO_Audit.aspx" id="lnkMedicaidHMO" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Medicaid And Medicaid MCO</a><br />
                        </asp:Panel>
                </td>
                <td valign="top">
                    <asp:Panel ID="pnlAudit" runat="server" Width="350px">
                        <asp:Label ID="lbAudit" runat="server"><h2>Audit and Compliance</h2></asp:Label>
                        <asp:GridView ID="grdAudit" runat="server"
                            AllowPaging="False"
                            AllowSorting="False"
                            AutoGenerateColumns="False"
                            BackColor="#F7F7F7"
                            BorderColor="#F7F7F7"
                            BorderStyle="Solid"
                            BorderWidth="0px"
                            CellPadding="3"
                            ForeColor="Black"
                            GridLines="Vertical"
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

                        <asp:Label ID="lbDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    </asp:Panel>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
