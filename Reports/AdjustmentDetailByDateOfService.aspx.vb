Public Class AdjustmentDetailByDateOfService
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("SecRole") = "Auditor" Then
            hypLinkAuditReport.Visible = True
        Else
            hypLinkReport.Visible = True
        End If

        If Session("IsESSplit") = "1" Then
            trESSplit.Visible = True
        Else
            trESSplit.Visible = False
        End If

        If Page.IsPostBack = False Then
            lbError.Text = ""
        End If
    End Sub

    Protected Sub btnRunReport_Click(sender As Object, e As EventArgs) Handles btnRunReport.Click

        Dim BeginDate As DateTime
        Dim EndDate As DateTime
        Dim ReportServer As String = SharedFunctions.GetReportServer()
        Dim ReportName As String, ReportURL As String
        Dim ESSplit As Int16

        Try
            BeginDate = Convert.ToDateTime(tbBeginDate.Text)
            EndDate = Convert.ToDateTime(tbEndDate.Text).AddDays(1).AddSeconds(-1)
            ESSplit = rdbtnESSplit.SelectedItem.Value

            ReportName = "AdjustmentDetailByDateOfService"
            BeginDate = Convert.ToDateTime(tbBeginDate.Text)
            EndDate = Convert.ToDateTime(tbEndDate.Text).AddDays(1).AddSeconds(-1)

            ReportURL = "%2f" & ReportName & "&rs:Command=Render&CompanyID=" & Session("CurrentCompanyID").ToString & "&StartDate=" & BeginDate.ToString("d") & "&EndDate=" & EndDate.ToString("d") & "&MVA=" & RadioButton2.Checked & "&rs:Format=" & ddlFormat.SelectedItem.Text & "&ESSplit=" & ESSplit
            SharedFunctions.BuildReportURL(ReportName, ReportURL, ddlFormat.SelectedItem.Text)


        Catch ex As Exception
            LogPageError("btnRunReport", ex.Message)
        End Try

    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("AdjustmentDetailByDateOfService.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class