
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class ScheduleMonthEndReports
    Inherits System.Web.UI.Page

    Private Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If


        If Page.IsPostBack = "false" Then
            Call GetData()
        End If
        lbError.Text = ""
        lbNotify.Text = ""

    End Sub

    Private Sub GetData()

        Dim Sql As String = ""
        Dim cmd As New SqlCommand()

        lbPrevRunDate.Text = ""

        ' Coded this way incase more than one record gets into table
        Sql = "Select Top 1 'Run Date: ' + Convert(varchar(10),RunDate,101) + '  Report Start Date: ' + Convert(varchar(10), StartDate, 101) + '  Report End Date: ' + Convert(varchar(10), EndDate, 101) as Prior From tblMonthlyReportCreation Order By RunDate DESC"

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            lbPrevRunDate.Text = Convert.ToString(cmd.ExecuteScalar())
        Catch ex As Exception
            LogPageError("GetData", ex.Message)
        Finally
            cmd.Connection.Close()
        End Try

    End Sub

    Protected Sub btnSave_Click(sender As Object, e As System.EventArgs) Handles btnSave.Click

        Dim Sql As String = ""
        Dim cmd As New SqlCommand()

        lbError.Text = ""
        lbNotify.Text = ""

        Try
            Sql = "DELETE FROM tblMonthlyReportCreation; INSERT INTO tblMonthlyReportCreation(RunDate, StartDate, EndDate, MVA) VALUES('" & txtRunDate.Text & "','" & txtStartDate.Text & "','" & txtEndDate.Text & "', 0) "

            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()

            lbNotify.Text = "Monthly report creation scheduled for overnight on " & txtRunDate.Text & "."
        Catch ex As Exception
            LogPageError("Save", ex.Message)
        Finally
            cmd.Connection.Close()
        End Try

    End Sub



    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("ScheduleMonthEndReports.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class