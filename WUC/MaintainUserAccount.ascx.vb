
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class WUC_MaintainUserAccount
    Inherits System.Web.UI.UserControl

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Page.IsPostBack = False Then
            lbUpdateError.Text = ""
            lbUpdateSuccess.Text = ""

            tbFirstName.Focus()
            LoadUser()
        End If
    End Sub

    Protected Sub LoadUser()

        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUser As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spAuth_GetUser"
            cmd.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = Session("UserName").ToString
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtUser)

            If dtUser.Rows.Count > 0 Then
                lbUserID.Text = dtUser.Rows(0).Item("UserID").ToString
                lbUserName.Text = dtUser.Rows(0).Item("UserName").ToString
                tbFirstName.Text = dtUser.Rows(0).Item("FirstName").ToString
                tbLastName.Text = dtUser.Rows(0).Item("LastName").ToString
                tbTitle.Text = dtUser.Rows(0).Item("Title").ToString
                If IsNothing(dtUser.Rows(0).Item("Email")) Then
                    tbEmail.Text = String.Empty
                Else
                    tbEmail.Text = dtUser.Rows(0).Item("Email").ToString
                End If
                If IsNothing(dtUser.Rows(0).Item("Phone")) Then
                    tbPhone.Text = String.Empty
                Else
                    tbPhone.Text = dtUser.Rows(0).Item("Phone").ToString
                End If
                If dtUser.Rows(0).Item("EmailAlertSubscription") Then
                    cbEmailAlert.Checked = True
                Else
                    cbEmailAlert.Checked = False
                End If
            Else
                lbUpdateError.Text = "User account not found. Please contact Medicount for assistance with this issue."
            End If

        Catch ex As Exception
            LogPageError("LoadUsersGrid", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Protected Sub btnUpdateUser_Click(sender As Object, e As EventArgs) Handles btnUpdateUser.Click

        Page.Validate("UpdateUser")

        Dim cmd As New SqlCommand()

        If tbPassword.Text <> tbConfirmPassword.Text Then
            lbUpdateError.Text = "Password and Confirm Password do not match"
            tbPassword.Text = String.Empty
            tbConfirmPassword.Text = String.Empty
            Return
        End If

        If (Page.IsValid) Then
            'Create Update statement
            Try
                'Build Insert SQL Statement
                Dim SB As New StringBuilder
                Dim EmailAlerts As Integer = 0

                If cbEmailAlert.Checked Then
                    EmailAlerts = 1
                End If

                Dim password As String = Trim(tbPassword.Text)
                SB.Append("Update tblUsers SET FirstName='" & Trim(tbFirstName.Text) & "' ")
                SB.Append(", LastName='" & Trim(tbLastName.Text) & "' ")
                SB.Append(", Title='" & Trim(tbTitle.Text) & "' ")
                'Change password if applicable
                If tbPassword.Text <> String.Empty Then
                    SB.Append(", Password='" & CGCipher.Encrypt(password, SharedFunctions.GetCompany()) & "' ")
                    SB.Append(", PasswordLastUpdated='" & Now.ToString() & "' ")
                End If
                SB.Append(", Email='" & Trim(tbEmail.Text) & "' ")
                SB.Append(", Phone='" & Trim(tbPhone.Text) & "' ")
                SB.Append(", LastUpdatedDate='" & Now.ToString() & "' ")
                SB.Append(", EmailAlertSubscription='" & EmailAlerts & "' ")
                SB.Append("  Where UserID=" & lbUserID.Text)

                cmd.CommandType = CommandType.Text
                cmd.CommandText = SB.ToString()
                cmd.Connection = SharedFunctions.GetDbConnection()
                cmd.Connection.Open()
                cmd.ExecuteNonQuery()
                cmd.Connection.Close()
                cmd.Dispose()

            Catch ex As Exception
                LogPageError("UpdateUser", ex.Message)
            Finally
                cmd.Connection.Close()
                cmd.Dispose()
            End Try

            lbUpdateSuccess.Text = "User account updated."
        End If

    End Sub



    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("WUC_MaintainUserAccount.ascx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class