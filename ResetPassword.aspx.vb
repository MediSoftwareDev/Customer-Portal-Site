Public Class ResetPassword
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then

            ConfirmationPanel.Visible = False
            LoginPanel.Visible = True


        End If


    End Sub

    Protected Sub CancelReset(sender As Object, e As EventArgs)
        If Session("UserName") IsNot Nothing Then
            Response.Redirect("~/Home.aspx")
        Else
            Response.Redirect("~/Login.aspx")
        End If
    End Sub

    Protected Sub ResetPassword(sender As Object, e As EventArgs)
        Page.Validate()

        lbResetError.Text = ""
        If (Page.IsValid) Then

            If SharedFunctions.ResetSelfServicePassword(tbUsername.Text, tbPassword.Text, tbEmail.Text) Then
                ConfirmationPanel.Visible = True
                LoginPanel.Visible = False
            Else
                lbResetError.Text = "Unable to reset the password. Verify the username and email address, then try again."
            End If
        Else
            Response.Write("An error has occurred while attempting to process your request.")
        End If

    End Sub

    Protected Sub cvCurrentPassword_ServerValidate(source As Object, args As ServerValidateEventArgs)
        Dim PasswordMatch As Boolean = False

        PasswordMatch = SharedFunctions.ConfirmCurrentPassword(tbUsername.Text, tbCurrentPassword.Text, tbEmail.Text)

        If PasswordMatch Then
            args.IsValid = True
        Else
            args.IsValid = False
        End If

    End Sub

End Class