
Imports System.IO
Imports System.Data.SqlClient
Imports System.Data

Public Class PatientSearchByCall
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
            Dim CallNumber As String = ""
            Try
                CallNumber = Request.QueryString("CallNumber")
            Catch

            End Try

            If CallNumber <> "" Then
                BindPatientSearch(CallNumber)
            End If

        End If

    End Sub

    Protected Sub BindPatientSearch(ByVal CallNumber As String)

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dsPatientDetail As New DataSet

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_PatientSearchByCall"
            cmd.Parameters.AddWithValue("@CompanyID", Session("CurrentCompanyID"))
            cmd.Parameters.AddWithValue("@CallNumber", CallNumber)
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dsPatientDetail)

            If dsPatientDetail.Tables.Count = 3 Then

                gvPatientSearch.DataSource = dsPatientDetail.Tables(0)
                gvPatientSearch.DataBind()

                gvPatientSearchCharges.DataSource = dsPatientDetail.Tables(1)
                gvPatientSearchCharges.DataBind()

                gvPatientSearchAR.DataSource = dsPatientDetail.Tables(2)
                gvPatientSearchAR.DataBind()
            Else
                lbError.Text = "No Patient Detail found for the selected Call Number."

            End If

        Catch ex As Exception
            LogPageError("BindPatientSearch", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("PatientSearchByCall.aspx - " & Location, ErrorMessage)
    End Sub
End Class