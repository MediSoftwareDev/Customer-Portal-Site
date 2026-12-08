Imports System.Data.SqlClient
Public Class PatientSafetyDataHistory
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("SecRole") Is Nothing Then
            lbError.Text = "Session Expired. Please close this Popup and Login again."
        End If
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Or Session("SecRole") = "User" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Not IsPostBack Then
            Dim ID As String = ""
            Try
                ID = Request.QueryString("ID")
            Catch

            End Try

            If ID <> "" Then
                BindSafetyPadPatientSearchHistory(ID)
            End If

        End If

    End Sub

    Protected Sub BindSafetyPadPatientSearchHistory(ByVal ID As String)

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dsPatientDetail As New DataSet

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "USP_SafetyPatientDataHistory_Select"
            cmd.Parameters.AddWithValue("@CompanyCode", Session("CurrentCompanyNumber"))
            cmd.Parameters.AddWithValue("@PatientDataID", ID)
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dsPatientDetail)

            If dsPatientDetail.Tables.Count > 0 Then

                gvPatientSearchHistory.DataSource = dsPatientDetail.Tables(0)
                gvPatientSearchHistory.DataBind()

            Else
                lbError.Text = "No Patient History found"

            End If

        Catch ex As Exception
            LogPageError("BindSafetyPadPatientSearchHistory", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("PatientSearchByCall.aspx - " & Location, ErrorMessage)
    End Sub

End Class