
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class FindUser
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Then
            ' Allow Page Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = False Then
            gvUsers.Visible = False
            tbUserName.Focus()
        End If

        gvUsers.DataSource = Nothing
        gvUsers.DataBind()

    End Sub

    Protected Sub btnFindUser_Click(sender As Object, e As EventArgs) Handles btnFindUser.Click
        gvUsers.Visible = True
        LoadgrdUserAccounts()
    End Sub

    Protected Sub LoadgrdUserAccounts()

        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUsers As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spMaint_FindUser"
            If Trim(tbUserName.Text) <> String.Empty Then
                cmd.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = Trim(tbUserName.Text)
            ElseIf Trim(tbLastName.Text) <> String.Empty Then
                cmd.Parameters.Add("@LastName", SqlDbType.NVarChar).Value = Trim(tbLastName.Text)
            ElseIf Trim(tbEmail.Text) <> String.Empty Then
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = Trim(tbEmail.Text)
            End If
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtUsers)

            If dtUsers.Rows.Count > 0 Then
                gvUsers.DataSource = dtUsers
                gvUsers.DataBind()
            End If

        Catch ex As Exception
            LogPageError("LoadUserGrid", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("FindUser.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub


End Class