Public Class ForgetPassword
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Set focus to username control
        tbPwUserName.Focus()

        If Page.IsPostBack = False Then
            tbPwUserName.Text = ""
            lbPwError.Text = ""
        End If
    End Sub

    Protected Sub btnLoginBack_Click(sender As Object, e As EventArgs) Handles btnLoginBack.Click
        Response.Redirect("Login.aspx")
    End Sub


    Protected Sub btnPWSubmit_Click(sender As Object, e As EventArgs) Handles btnPWSubmit.Click
        'Forgot password
        Dim Result As Int16
        Result = SharedFunctions.SendTemporaryPassword(tbPwUserName.Text)

        If Result = 0 Then
            lbPwError.Text = "An error occurred while generating a temporary password. Verify the username is correct and try again.  If this message persists, please contact Medicount for further assistance."
        ElseIf Result = 1 Then
            lbPwError.Text = "Please check your inbox for an email from Medicount."
        ElseIf Result = 2 Then
            lbPwError.Text = "No email address found for User Name. Please contact Medicount for further assistance with issue."
        ElseIf Result = 3 Then
            lbPwError.Text = "User is unlocked. Please check your inbox for an email from Medicount."
        End If

        tbPwUserName.Text = ""

    End Sub

End Class