Public Class AdminReports
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        Dim ReportName As String, ReportURL As String, ReportFormat As String, Parameters As String

        Try
            'Get report name passed from menu
            ReportName = Request.QueryString("ReportName").ToString
            ReportFormat = "PDF"

            If ReportName = "AdminReportExecutionLog" Then
                ReportFormat = "Excel"
            ElseIf ReportName = "AdminUserAccounts" Then
                ReportFormat = "Excel"
            ElseIf ReportName = "AdminFindUnprocessedFiles_Excel" Then
                ReportFormat = "Excel"
            ElseIf ReportName = "AdminUserDownloadLog" Then
                ReportFormat = "Excel"
            ElseIf ReportName = "AutoDialerReport" Then
                ReportFormat = "Excel"
            ElseIf ReportName = "CustomerPortalSurvey" Then
                ReportFormat = "Excel"
            End If


            ReportURL = "%2f" + ReportName + "&rs:Command=Render&rs:Format=" + ReportFormat
            SharedFunctions.BuildReportURL(ReportName, ReportURL, ReportFormat)

            Parameters = "None"
            SharedFunctions.LogReportExecution(ReportName, Parameters, ReportFormat, 0)

        Catch ex As Exception
            LogPageError("PageLoad", ex.Message)
        End Try

    End Sub



    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("AdminReports.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class