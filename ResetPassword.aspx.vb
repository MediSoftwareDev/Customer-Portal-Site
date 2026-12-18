Public Class ResetPassword
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("UserName") Is Nothing Then
            Response.Redirect("~/Login.aspx")
            Return
        End If

        Dim isAdmin As Boolean = String.Equals(Convert.ToString(Session("SecRole")).Trim(), "Admin", StringComparison.OrdinalIgnoreCase)
        If isAdmin Then
            lblUsername.Text = "Username or email:"
            tbUsername.ReadOnly = False
        Else
            lblUsername.Text = "Username:"
            tbUsername.ReadOnly = True
            tbUsername.Text = Session("UserName").ToString()
        End If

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

    Protected Sub GoToLogin(sender As Object, e As EventArgs)
        Response.Redirect("~/Login.aspx")
    End Sub

    Protected Sub ResetPassword(sender As Object, e As EventArgs)
        If Session("UserName") Is Nothing Then
            Response.Redirect("~/Login.aspx")
            Return
        End If

        Page.Validate()
        lbResetError.Text = ""

        If Page.IsValid Then
            Dim isAdmin As Boolean = String.Equals(Convert.ToString(Session("SecRole")).Trim(), "Admin", StringComparison.OrdinalIgnoreCase)
            Dim resetSucceeded As Boolean

            If isAdmin Then
                resetSucceeded = SharedFunctions.ResetUserPassword(tbUsername.Text.Trim(), tbPassword.Text)
            Else
                resetSucceeded = SharedFunctions.ResetSelfServicePassword(Session("UserName").ToString(), tbPassword.Text)
            End If

            If resetSucceeded Then
                lbConfirmationMessage.Text = If(isAdmin, "The user's password has been reset successfully.", "Your password has been reset. Please log in.")
                ConfirmationPanel.Visible = True
                LoginPanel.Visible = False
            Else
                lbResetError.Text = "Unable to reset the password. Please verify the account and try again or contact support."
            End If
        End If
    End Sub

End Class