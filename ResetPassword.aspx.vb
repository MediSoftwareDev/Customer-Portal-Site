Public Class ResetPassword
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("UserName") Is Nothing Then
            Response.Redirect("~/Login.aspx")
            Return
        End If

        tbUsername.Text = Session("UserName").ToString()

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
        If Session("UserName") Is Nothing Then
            Response.Redirect("~/Login.aspx")
            Return
        End If

        Page.Validate()
        lbResetError.Text = ""

        If Page.IsValid Then
            If SharedFunctions.ResetSelfServicePassword(Session("UserName").ToString(), tbPassword.Text) Then
                ConfirmationPanel.Visible = True
                LoginPanel.Visible = False
            Else
                lbResetError.Text = "Unable to reset the password. Please try again or contact support."
            End If
        End If

    End Sub

End Class