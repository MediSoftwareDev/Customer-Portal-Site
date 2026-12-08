Imports System.Data.SqlClient
Public Class PatientSearch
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
        End If
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

        If txtpatientName.Text.ToString() = "" And txtPatientID.Text.ToString() = "" And txtCallNumber.Text.ToString() = "" Then
            lbError.Text = "Please use atleast one filter to get patient details"
            Return
        End If

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtgvPatientSearch As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandTimeout = 600
            cmd.CommandText = "spRpt_PatientSearch"
            cmd.Parameters.AddWithValue("@CompanyID", Session("CurrentCompanyID"))
            cmd.Parameters.AddWithValue("@PatientName", txtpatientName.Text.ToString())
            cmd.Parameters.AddWithValue("@PatientID", txtPatientID.Text.ToString())
            cmd.Parameters.AddWithValue("@CallNumber", txtCallNumber.Text.ToString())
            cmd.Parameters.AddWithValue("@Software", ddlSoftware.SelectedValue.ToString())
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtgvPatientSearch)

            If dtgvPatientSearch.Rows.Count > 0 Then

                gvPatientSearch.DataSource = dtgvPatientSearch
                gvPatientSearch.DataBind()
            Else
                lbError.Text = "No Patient found for the given filter."

            End If


        Catch ex As Exception
            LogPageError("LoadPatientSearchGrid", ex.Message)
        Finally
            adapter.Dispose()
        End Try
    End Sub

    Protected Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click

        If txtpatientName.Text.ToString() = "" And txtPatientID.Text.ToString() = "" And txtCallNumber.Text.ToString() = "" Then
            lbError.Text = "Please use atleast one filter to get patient details"
            Return
        End If

        Dim CompanyID As String 'Build list below
        Dim ReportServer As String = SharedFunctions.GetReportServer()
        Dim ReportName As String, ReportURL As String, Parameters As String

        Try
            'Populate CompanyID
            CompanyID = Session("CurrentCompanyID")
            ReportName = "PatientSearch"

            ReportURL = "%2f" & ReportName & "&rs:Command=Render&CompanyID=" & CompanyID & "&PatientName=" & txtpatientName.Text.ToString & "&PatientID=" & txtPatientID.Text.ToString & "&CallNumber=" & txtCallNumber.Text.ToString & "&Software=" & ddlSoftware.SelectedValue.ToString & "&rs:Format=Excel"

            SharedFunctions.BuildReportURL(ReportName, ReportURL, "Excel")
            Parameters = ""
            SharedFunctions.LogReportExecution(ReportName, Parameters, "Excel", 0)

        Catch ex As Exception
            LogPageError("btnExport", ex.Message)
        End Try

    End Sub

    Protected Sub btnClearFilter_Click(sender As Object, e As System.EventArgs) Handles btnClearFilter.Click
        txtpatientName.Text = ""
        txtPatientID.Text = ""
        ddlSoftware.SelectedIndex = 0
        txtCallNumber.Text = ""
        Dim dtgvPatientSearch As New DataTable
        gvPatientSearch.DataSource = dtgvPatientSearch
        gvPatientSearch.DataBind()

    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("PatientSearch.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class