Imports System.Data.SqlClient
Imports System.IO
Imports System.Net

Public Class PatientSafetyPadFiles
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
            ViewState("SortDirection") = "FirstName ASC"
        End If

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

        If txtPatientSearch.Text.ToString().Trim() = "" Then
            lbError.Text = "Please enter text get patient details"
            txtPatientSearch.Focus()
            Return
        End If
        LoadPatientSafetyPadFiles()

    End Sub

    Protected Sub LoadPatientSafetyPadFiles()
        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtgvPatientSearch As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "USP_SafetyPatientData_Select"
            cmd.Parameters.AddWithValue("@CompanyID", Session("CurrentCompanyID"))
            cmd.Parameters.AddWithValue("@SearchText", txtPatientSearch.Text.ToString())
            cmd.Parameters.AddWithValue("@UserName", Session("UserName"))
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtgvPatientSearch)

            If dtgvPatientSearch.Rows.Count > 0 Then

                Dim dataView As New DataView(dtgvPatientSearch)
                If IsNothing(ViewState("SortDirection")) = False Then
                    dataView.Sort = ViewState("SortDirection").ToString()
                End If

                gvPatientSafetyPad.DataSource = dataView
                gvPatientSafetyPad.DataBind()
            Else
                lbError.Text = "No Patient Details found for the given search."
            End If

        Catch ex As Exception
            LogPageError("LoadPatientSafetyPadSearchGrid", ex.Message)
        Finally
            adapter.Dispose()
        End Try
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As System.EventArgs) Handles btnClear.Click
        txtPatientSearch.Text = ""
        Dim dtgvPatientSearch As New DataTable
        gvPatientSafetyPad.DataSource = dtgvPatientSearch
        gvPatientSafetyPad.DataBind()

    End Sub



    Protected Sub gvPatientSafetyPad_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvPatientSafetyPad.RowCommand
        Try
            If e.CommandName = "cmdDownload" Then
                Dim strFilePath As String
                Dim strFileName As String
                Dim strPatientDataID As String

                strPatientDataID = e.CommandArgument.ToString().Split(";")(0).ToString()
                strFileName = e.CommandArgument.ToString().Split(";")(1).ToString()

                strFilePath = ConfigurationManager.AppSettings.Item("SafetyPad.file.path") & SharedFunctions.OnlyAlphaNumericChars((Session("CurrentCompanyNumber"))) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\Download\SafetyPad\"

                If Not Directory.Exists(strFilePath) Then
                    Directory.CreateDirectory(strFilePath)
                End If

                strFilePath = strFilePath & strFileName

                If File.Exists(strFilePath) Then

                    Dim Sql As String = ""
                    Dim cmd As New SqlCommand()

                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.CommandText = "USP_SafetyPatientDataHistory_Insert"
                    cmd.Parameters.AddWithValue("@CompanyID", Session("CurrentCompanyID"))
                    cmd.Parameters.AddWithValue("@PatientDataID", strPatientDataID)
                    cmd.Parameters.AddWithValue("@Search", txtPatientSearch.Text.ToString())
                    cmd.Parameters.AddWithValue("@UserName", Session("UserName"))
                    cmd.Connection = SharedFunctions.GetDbConnection()
                    cmd.Connection.Open()
                    cmd.ExecuteNonQuery()

                    Dim User As WebClient = New WebClient()
                    Dim FileBuffer As Byte() = User.DownloadData(strFilePath)

                    If FileBuffer IsNot Nothing Then
                        Response.ContentType = "application/pdf"
                        Response.AddHeader("content-length", FileBuffer.Length.ToString())
                        Response.BinaryWrite(FileBuffer)
                    End If

                End If
            End If

        Catch ex As Exception
            LogPageError("RowCommand", ex.Message)
        Finally

        End Try

    End Sub

    Protected Sub gvPatientSafetyPad_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvPatientSafetyPad.PageIndexChanging
        gvPatientSafetyPad.PageIndex = e.NewPageIndex
        LoadPatientSafetyPadFiles()
    End Sub
    Protected Sub gvPatientSafetyPad_Sorting(sender As Object, e As GridViewSortEventArgs) Handles gvPatientSafetyPad.Sorting
        Dim direction As String

        If ViewState("SortDirection").ToString.Contains("ASC") Then
            direction = "DESC"
        Else
            direction = "ASC"
        End If

        ViewState("SortDirection") = e.SortExpression & " " & direction
        LoadPatientSafetyPadFiles()
    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("PatientSafetyPadFiles.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub
End Class