Public Class ResetPassword
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then

            ConfirmationPanel.Visible = False
            LoginPanel.Visible = True


        End If


    End Sub

    Protected Sub ResetPassword(sender As Object, e As EventArgs)
        Page.Validate()

        If (Page.IsValid) Then

            If SharedFunctions.ResetPassword(tbUsername.Text, tbPassword.Text, tbEmail.Text) Then
                ConfirmationPanel.Visible = True
                LoginPanel.Visible = False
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