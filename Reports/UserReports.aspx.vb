Public Class UserReports
    Inherits System.Web.UI.Page

    Dim ReportName As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Auditor" Then
            hypLinkAuditor.Visible = True
        Else
            hypLinkUser.Visible = True
        End If

        If Session("IsESSplit") = "1" Then
            trESSplit.Visible = True
        Else
            trESSplit.Visible = False
        End If

        If Page.IsPostBack = False Then
            lbError.Text = ""

            'Get report name passed from menu
            If Request.QueryString("ReportName") <> Nothing Then
                ReportName = Request.QueryString("ReportName").ToString
                'Add to viewstate to retain through postback
                ViewState("ReportName") = ReportName
            End If

        Else
            ReportName = ViewState("ReportName").ToString
        End If

        'Set report name label
        If ReportName = "ChargesByDateOfService" Then
            lbReportTitle.Text = "Charges by Date of Service Report"
        ElseIf ReportName = "ChargesByDateOfEntry" Then
            lbReportTitle.Text = "Charges by Date of Entry Report"

        ElseIf ReportName = "PaymentsByDateOfService" Then
            lbReportTitle.Text = "Payments by Date of Service Report"
        ElseIf ReportName = "PaymentSummaryByDateOfEntry" Then
            lbReportTitle.Text = "Payment Summary by Date of Entry Report (Deposit Date)"
        ElseIf ReportName = "PaymentsByDateOfEntry" Then
            lbReportTitle.Text = "Payments by Date of Entry Report (Deposit Date)"

        ElseIf ReportName = "RefundsByDateOfService" Then
            lbReportTitle.Text = "Refunds by Date of Service Report"
        ElseIf ReportName = "RefundSummaryByDateOfEntry" Then
            lbReportTitle.Text = "Refund Summary by Date of Entry Report"
        ElseIf ReportName = "RefundsByDateOfEntry" Then
            lbReportTitle.Text = "Refunds by Date of Entry Report"

            'ElseIf ReportName = "AdjustmentsByDateOfService" Then
            '    lbReportTitle.Text = "Adjustments by Date of Service Report"
            'ElseIf ReportName = "AdjustmentsByDateOfEntry" Then
            '    lbReportTitle.Text = "Adjustments by Date of Entry Report (Deposit Date)"

        ElseIf ReportName = "BalanceReport" Then
            lbReportTitle.Text = "Balance Report"
        End If

    End Sub

    Protected Sub btnRunReport_Click(sender As Object, e As EventArgs) Handles btnRunReport.Click

        Dim BeginDate As DateTime
        Dim EndDate As DateTime
        Dim ESSplit As Int16
        Dim ReportServer As String = SharedFunctions.GetReportServer()
        Dim ReportURL As String, Parameters As String

        Try
            imgLoading.Attributes.CssStyle.Add("display", "block")
            BeginDate = Convert.ToDateTime(tbBeginDate.Text)
            EndDate = Convert.ToDateTime(tbEndDate.Text).AddDays(1).AddSeconds(-1)
            ESSplit = rdbtnESSplit.SelectedItem.Value

            If ddlFormat.SelectedItem.Text = "PDF" Then
                ReportURL = "%2f" & ReportName & "&rs:Command=Render&CompanyID=" & Session("CurrentCompanyID").ToString & "&StartDate=" & BeginDate.ToString("d") & "&EndDate=" & EndDate.ToString("d") & "&MVA=" & RadioButton2.Checked & "&rs:Format=" & ddlFormat.SelectedItem.Text & "&ReportToRun=" & ReportName & "&ESSplit=" & ESSplit
            Else  'Excel
                ReportURL = "%2f" & ReportName + "_Excel" & "&rs:Command=Render&CompanyID=" & Session("CurrentCompanyID").ToString & "&StartDate=" & BeginDate.ToString("d") & "&EndDate=" & EndDate.ToString("d") & "&MVA=" & RadioButton2.Checked & "&rs:Format=" & ddlFormat.SelectedItem.Text & "&ReportToRun=" & ReportName & "&ESSplit=" & ESSplit
            End If

            SharedFunctions.BuildReportURL(ReportName, ReportURL, ddlFormat.SelectedItem.Text)

            Parameters = "BeginDate:" & BeginDate.ToString("d") & "  EndDate:" & EndDate.ToString("d")
            If RadioButton2.Checked - True Then
                SharedFunctions.LogReportExecution(ReportName, Parameters, ddlFormat.SelectedItem.Text, 0)
            Else
                SharedFunctions.LogReportExecution(ReportName, Parameters, ddlFormat.SelectedItem.Text, 1)
            End If

        Catch ex As Exception
            LogPageError("btnRunReport", ex.Message)
        Finally
            imgLoading.Attributes.CssStyle.Add("display", "none")
        End Try

    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("UserReports.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class