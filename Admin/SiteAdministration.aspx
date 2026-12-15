<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SiteAdministration.aspx.vb" Inherits="Customer_Portal.SiteAdministration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- SITE ADMINISTRATION -->
    <div align="center">

        <table width="70%">
            <tr>
                <td valign="top" rowspan="2">
                    <asp:Panel ID="pnlMgmtReports" runat="server" Width="300px">

                        <h2>Links</h2>
                        <a id="lnkePCR" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu" onclick="javascript:w= window.open('http://172.31.16.66/ePCR_Info/AllInfo.aspx','mywin','left=10,top=10,width=1500,height=700,toolbar=0,resizable=0');" style="font-size: 10pt">ePCR Client Database (New Window)</a><br />
                        <a id="lnkIntranet" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu" onclick="javascript:w= window.open('http://jfisher96.wixsite.com/mediintra','mywin');" style="font-size: 10pt">Employee Intranet (New Window)</a>
                        <br />
                        <br />

                        <h2>Manager Reports</h2>
                        <!--<a href="../Reports/ClientReview.aspx" id="lnkClienbtReview" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Client Review</a><br />-->
                        <a href="../Reports/ClientReview_Consolidated.aspx" id="lnkClientConsolidated" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Client Review Consolidated</a><br />
                        <a href="../Reports/ClientReview_Allclients.aspx" id="lnkClientReviewAllClients" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Client Review All Clients</a><br />
                        <a href="../Reports/ClientReview_2year_FacilityReport.aspx" id="lnkClientReview2yearFacilityReport" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Client Review Facility Report</a><br />
                        <a href="../Reports/ClientReview_3year_Allclients.aspx" id="lnkClientReview3yearAllClients" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Client Review 3 Year All Clients</a><br />
                        <a href="../Reports/ClientReview_2year2Qtr_Allclients.aspx" id="lnkClientReview2yearAllClients" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Client Review 2 Year 2 Qtr All Clients</a><br />
                        <a href="../Reports/ClientCompare.aspx" id="lnkClientCompare" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Client Review Comparison Report</a><br />
                        <a href="../Reports/ChargesBySoftware.aspx" id="lnkChargesBySoftware" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Charge Report By Software</a><br />
                        <a href="../Reports/PaymentBySoftware.aspx" id="lnkPaymentBySoftware" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Payment Report By Software</a><br />
                        <a href="../Reports/PaymentForDaySheet.aspx" id="lnkPaymentForDaySheet" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Payment Day Sheet Report</a><br />
                        <a href="../Reports/AgingReports.aspx" id="lnkAgingReports" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Combined Aging Reports</a><br />
                        <a href="../Reports/Charge360DegreeReport.aspx" id="lnkCharge360DegreeReport" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Charge 360 Degree Report</a><br />
                        <a href="../Reports/HighLowRunCount.aspx" id="HighLow" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">High Low Run Count</a><br />
                        <a href="../Reports/PCSRepetitiveTransport.aspx" id="lnkPCSRepetitiveTransport" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">PCS Repetitive Transport</a><br />
                        <a href="../Reports/AdminReports.aspx?ReportName=AutoDialerReport" id="AutoDialer" title="Auto Dialer Report" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Auto Dialer Report</a><br />
                        <a href="../Reports/AuthDenialReport.aspx" id="lnkAuthDenialReport" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Auth Denial Report</a><br />
                        <a href="../Reports/FacilitySummaryReport.aspx" id="lnkFacilitySummaryReport" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Facility Summary Report</a><br />
                        <a href="../Reports/SignatureHoldReportAllClients.aspx" id="lnkSignaruteHoldReport" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Signature Hold Report</a><br />
                        <a href="../Reports/AdjustmentReviewReport.aspx" id="lnkAdjustmentReviewReport" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Adjustment Review Report</a><br />
                        <a href="../Reports/PayerReviewReport.aspx" id="lnkPayerReviewReport" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Payer Review Report</a><br />
                        <a href="../Reports/DeductibleReviewReport.aspx" id="lnkDeductibleReviewReport" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Deductible Review Report</a><br />
                        <a href="../Reports/AssignmentReport.aspx" id="lnkAssignmentwReport" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Assignment Report</a><br />
                        <a href="../Reports/ReturnMailReport.aspx" id="lnkReturnMailReport" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Return Mail Addressing Reports</a><br />
                        <a href="../Reports/ALSProtocolReport.aspx" id="lnkALSProtocol" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">ALS Protocol Report</a><br />
                        <a href="../Reports/ExecutivePerformanceReport.aspx" id="lnkExecutivePerformanceReport" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Executive Performance Report</a><br />
                        <a href="../Reports/SelfPayReport.aspx" id="lnkSelfPayReport" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Self-Pay Report</a><br />
                        <br />

                    </asp:Panel>
                </td>

                <td valign="top" rowspan="2">
                    <asp:Panel ID="pnlAdminReports" runat="server" Width="380px">
                        <h2>Admin Reports</h2>
                        <a href="../Reports/AdminReports.aspx?ReportName=AdminCompanyList" id="CompanyList" title="Get list of companies" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Company List</a><br />
                        <a href="../Reports/AdminReports.aspx?ReportName=AdminUserAccounts" id="UserList" title="Get list of user accounts" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">User Account List</a><br />
                        <a href="../Reports/AdminReports.aspx?ReportName=AdminChargeCategoryMappings" id="ChargeMapping" title="Charge Category Mappings" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Charge Category Mappings</a><br />
                        <a href="../Reports/AdminReports.aspx?ReportName=AdminCreditCategoryMappings" id="CreditMapping" title="Credit Category Mappings" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Credit Category Mappings</a><br />
                        <a href="../Reports/AdminReports.aspx?ReportName=AdminFindUnprocessedFiles_Excel" id="FindFiles" title="Unprocessed Upload Files" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Unprocessed Upload Files</a><br />
                        <a href="/Admin/GetUserFileDownloads.aspx" id="DownloadHistory" title="User File Download History" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">User File Download History</a><br />
                        <a href="/Admin/FileUpload.aspx" id="UploadReports" title="Upload Reports" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Upload Reports</a><br />

                    </asp:Panel>

                    <br />
                    <asp:Panel ID="pnlAuditReports" runat="server" Width="380px">
                        <h2>Audit Reports</h2>
                        <a href="../Reports/MedicareMCO.aspx" id="lnkMedicareHMO" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Medicare And Medicare MCO</a><br />
                        <a href="../Reports/MedicaidMCO.aspx" id="lnkMedicaidHMO" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Medicaid And Medicaid MCO</a><br />
                        <a href="../Reports/MedicaidMCOKYASPP.aspx" id="lnkMedicaidHMOKY" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Medicaid And Medicaid MCO KYASPP</a><br />

                        <br />
                        <h2>Month End Reporting</h2>
                        <a href="ScheduleMonthEndReports.aspx" title="Schedule when month end reports are to be created" id="lbMonthEnd" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Schedule Month End Report Run Date</a><br />

                        <a href="../Reports/PaymentSummaryByDOE.aspx" id="PaymentSummarybyDOE" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Payment Summary by Date of Entry</a><br />
                        <a href="../Reports/PaymentDetailByDOE.aspx" id="PaymentDetailbyDOE" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Payment Detail by Date of Entry</a><br />
                        <a href="../Reports/PaymentDetailByDateOfEntryGB.aspx" id="PaymentDetailsGB" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Payment Detail by Date of Entry (Group by Check#)</a><br />

                        <a href="../Reports/RefundSummaryByDOE.aspx" id="RefundSummarybyDOE" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Refund Summary by Date of Entry</a><br />
                        <a href="../Reports/RefundDetailByDOE.aspx" id="RefundDetailbyDOE" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Refund Detail by Date of Entry</a><br />

                        <a href="../Reports/AdjustmentDetailByDOE.aspx" id="AdjustmentDetailbyDOE" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Adjustment/Write-offs Detail by Date of Entry</a><br />


                    </asp:Panel>


                    <br />
                    <asp:Panel ID="pnlLogReports" runat="server" Width="380px">
                        <h2>Log Reports</h2>
                        <a href="../Reports/AdminReports.aspx?ReportName=AdminNightlyProcessing" id="NightlyProcessing" title="Nighly Processing Log" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Nightly Processing Log</a><br />
                        <a href="../Reports/AdminReports.aspx?ReportName=AdminMonthEndReportExecutionLog" id="MonthEnd" title="Month End Reporting Execution Log" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Month End Reporting Execution Log</a><br />
                        <a href="../Reports/AdminReports.aspx?ReportName=AdminArchiveFilesExecutionLog" id="ArchiveFiles" title="Archive Files Execution Log" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Archive Files Execution Log</a><br />
                        <a href="../Reports/AdminReports.aspx?ReportName=AdminTritechDatabaseRestoreLog" id="TritechRestore" title="Tritech database restore log" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Tritech Database Restore Log</a><br />
                        <a href="../Reports/AdminReports.aspx?ReportName=AdminErrorLog" id="ErrorLog" title="Customer Portal Error Log" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Customer Portal Error Log</a><br />
                        <a href="../Reports/AdminReports.aspx?ReportName=AdminReportExecutionLog" id="ReportLog" title="Report Execution Log" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Report Execution Log</a><br />
                        <a href="../Reports/AdminReports.aspx?ReportName=CustomerPortalSurvey" id="CustomerPortalSurvey" title="Survey Report" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Survey Report</a><br />
                        <a href="/Admin/FolderSyncLog.aspx" id="FolderSyncLog" title="Folder Sync Log" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Folder Sync Log</a><br />
                        <h2>Maintain AE User Accounts</h2>
                        <a href="/Admin/MaintainAEUserAccount.aspx" id="lbMaintainAEUser" title="Maintain account executive user accounts for anyone" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Maintain AE User Accounts</a><br />



                    </asp:Panel>
                </td>

                <td valign="top" rowspan="2">
                    <asp:Panel ID="pnlSiteConfigAdmin" runat="server" Width="300px">
                        <h2>Site Configuration</h2>
                        <a href="MaintainCompany.aspx" id="lbMaintainCompany" title="Maintain records in the company table" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Maintain Company</a><br />
                        <a href="MaintainContactUs.aspx" id="lbMaintainContactUs" title="Maintain Contact Us page contacts" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Maintain Contact Us Contacts</a><br />
                        <a href="MaintainReportCategories.aspx" id="lbCategories" title="Maintain records for Medicount report categories" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Maintain Report Categories</a><br />
                        <a href="MaintainReportFilters.aspx" id="lbFilters" title="Maintain records for Medicount report charge code exclusion" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Maintain Report Filters</a><br />
                        <a href="MaintainReportPayerGroup.aspx" id="lbReportPayer" title="Maintain records for Medicount Report Payer Group" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Maintain Report Payer Group</a><br />
                        <a href="MaintainAccountExecutive.aspx" id="lbExecutive" title="Maintain records for account executives association with companies" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Maintain Account Executives</a><br />
                        <a href="MaintainCompanyStaffNotification.aspx" id="lbNotification" title="Maintain records for company staff email notifications for file uploads" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Maintain Company Staff Notification</a><br />
                        <a href="MaintainUploadFileType.aspx" id="lbFileType" title="Maintain list of upload file types and email notification group" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Maintain Upload File Types</a><br />
                        <a href="MaintainEPCRType.aspx" id="lbEPCRType" title="Maintain list of EPCR Software types" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Maintain EPCR Types</a><br />
                        <a href="MaintainNewsFeed.aspx" id="lbNewsFeed" title="Maintain Alerts and News Feeds" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Maintain News Feed</a><br />
                    </asp:Panel>
                    <asp:Panel ID="pnlReportConfig" runat="server" Width="300px">
                        <h2>Report Configuration</h2>
                        <a href="../Admin/MaintainFacilityPayer.aspx" id="FacilityPayerConfig" title="Facility Payer Configuration" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Facility Payer Configuration</a><br />
                    </asp:Panel>

                    <asp:Panel ID="pnlSnapShotProcess" runat="server" Width="300px" Visible="true">
                        <h2>Snapshot Process</h2>
                        <a href="SnapshotProcess.aspx" id="lbSnapshotProcess" title="Snapshot Process" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Snapshot Process</a><br />

                    </asp:Panel>
                    <asp:Panel ID="pnlSiteConfigManager" runat="server" Width="300px">
                        <h2>Site Configuration</h2>
                        <a href="MaintainCompanyStaffNotification.aspx" id="lbMaintainNotification" title="Maintain records for company staff email notifications for file uploads" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Maintain Company Staff Notification</a><br />
                        <a href="MaintainEPCRType.aspx" id="lbMaintainEPCRType" title="Maintain list of EPCR Software types" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Maintain EPCR Types</a><br />
                    </asp:Panel>
                    <br />
                    <asp:Panel ID="pnlUserAccountMgr" runat="server" Width="300px">
                        <h2>User Account</h2>
                        <a href="CreateUserAccount.aspx" id="lbCreateUser" title="Add a new user account" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Create User Account</a><br />
                        <a href="../Reports/EmailAlertSubscribers.aspx" id="AdminEmailAlertSubscribers" title="Get list of user accounts subscribed to email alerts" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Active User Email Alert Subscriptions</a><br />
                    </asp:Panel>
                    <asp:Panel ID="pnlUserAccount" runat="server" Width="240px">
                        <h2>User Account Management</h2>
                        <a href="MaintainUserAccount.aspx" id="lbMaintainUser" title="Maintain user accounts for anyone" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Maintain User Accounts</a><br />
                        <a href="FindUser.aspx" id="lbFindUser" title="Search for a user account" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Find User Account</a><br />
                    </asp:Panel>

                    <asp:Panel ID="pnlChargeRateForms" runat="server" Width="240px">
                        <h2>Charge Rate Forms</h2>
                        <a href="ChargeRateTickets.aspx" id="lbChargeRateTickets" title="Charge Rate Tickets" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu">Charge Rate Change Tickets</a><br />
                    </asp:Panel>
                </td>
            </tr>

        </table>
    </div>

</asp:Content>