Imports System.IO
Imports System.Data.SqlClient
Imports System.Data

Public Class SignatureHoldReport
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Or Session("SecRole") = "User" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Not IsPostBack Then
            lbError.Text = ""
            PopulateHoldReasonDdl()
        End If

    End Sub

    Protected Sub PopulateHoldReasonDdl()

        Try
            Dim cmd As New SqlCommand()
            Dim dtSource As New DataTable()
            Dim daReasons As New SqlDataAdapter
            Dim cbSQLCommands As New SqlCommandBuilder

            ' Connect to database
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_SignatureHoldReasons"
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            daReasons.SelectCommand = cmd
            daReasons.Fill(dtSource)

            ddlHoldReason.DataSource = dtSource
            ddlHoldReason.DataTextField = "Reason"
            ddlHoldReason.DataValueField = "Reason"
            ddlHoldReason.DataBind()
            cmd.Connection.Close()

        Catch ex As Exception
            Throw ex
        Finally

        End Try
    End Sub
    Protected Sub btnRunReport_Click(sender As Object, e As EventArgs) Handles btnRunReport.Click

        Dim CompanyID As String 'Build list below
        Dim BeginDate As DateTime
        Dim EndDate As DateTime
        Dim ReportServer As String = SharedFunctions.GetReportServer()
        Dim ReportName As String, ReportURL As String, Parameters As String

        Try
            'Populate CompanyID
            CompanyID = Session("CurrentCompanyID")
            BeginDate = Convert.ToDateTime(tbBeginDate.Text)
            EndDate = Convert.ToDateTime(tbEndDate.Text).AddDays(1).AddSeconds(-1)
            ReportName = "SignatureHoldReport"

            ReportURL = "%2f" & ReportName & "&rs:Command=Render&StartDate=" & BeginDate.ToString("d") & "&EndDate=" & EndDate.ToString("d") & "&CompanyID=" & CompanyID & "&ReportToRun=" & ddlReportType.SelectedValue.ToString & "&Reason=" & ddlHoldReason.SelectedValue.ToString & "&ReportBy=" & ddlReportBy.SelectedValue.ToString & "&rs:Format=" & ddlFormat.SelectedItem.Text

            SharedFunctions.BuildReportURL(ReportName, ReportURL, ddlFormat.SelectedItem.Text)
            Parameters = "BeginDate:" & BeginDate.ToString("d") & "  EndDate:" & EndDate.ToString("d")
            SharedFunctions.LogReportExecution(ReportName, Parameters, ddlFormat.SelectedItem.Text, 0)

        Catch ex As Exception
            LogPageError("btnRunReport", ex.Message)
        End Try

    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("SignatureHoldReport.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class