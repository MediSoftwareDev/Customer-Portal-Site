
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class UserAccountList
    Inherits System.Web.UI.UserControl

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        LoadgrdUserAccounts()
    End Sub

    Public Sub LoadgrdUserAccounts()

        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUsers As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spMaint_GetUsers"
            cmd.Parameters.Add("@CompanyID", SqlDbType.Int).Value = Session("CurrentCompanyID").ToString
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtUsers)

            If dtUsers.Rows.Count > 0 Then
                gvUserList.DataSource = dtUsers
                gvUserList.DataBind()
            End If

        Catch ex As Exception
            LogPageError("LoadgrdUserAccounts", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub









    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("WUC_UserAccountList.ascx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class