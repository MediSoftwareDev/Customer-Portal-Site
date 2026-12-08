Public Class NetRevenueComparison
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Or Session("SecRole") = "User" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = False Then
            lbError.Text = ""

        End If
    End Sub

    Protected Sub btnRunReport_Click(sender As Object, e As EventArgs) Handles btnRunReport.Click

        Dim BeginDate As DateTime
        Dim ReportServer As String = SharedFunctions.GetReportServer()
        Dim ReportURL As String, ReportName As String, Parameters As String

        Try
            ReportName = "NetRevenueComparison"
            BeginDate = Convert.ToDateTime(tbBeginDate.Text)

            If ddlFormat.SelectedItem.Text = "PDF" Then
                ReportURL = "%2f" & ReportName & "&rs:Command=Render&CompanyID=" & Session("CurrentCompanyID").ToString & "&BeginDate=" & BeginDate.ToString("d") & "&rs:Format=" & ddlFormat.SelectedItem.Text
            Else
                ReportURL = "%2f" & ReportName + "_Excel" & "&rs:Command=Render&CompanyID=" & Session("CurrentCompanyID").ToString & "&BeginDate=" & BeginDate.ToString("d") & "&rs:Format=" & ddlFormat.SelectedItem.Text
            End If
            SharedFunctions.BuildReportURL(ReportName, ReportURL, ddlFormat.SelectedItem.Text)

            Parameters = "BeginDate:" & BeginDate.ToString("d")
            SharedFunctions.LogReportExecution(ReportName, Parameters, ddlFormat.SelectedItem.Text, 0)

        Catch ex As Exception
            LogPageError("btnRunReport", ex.Message)
        End Try
    End Sub



    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("NetRevenueComparison.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class