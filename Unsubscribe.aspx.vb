Public Class Unsubscribe
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Or Session("SecRole") = "User" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Not IsPostBack Then

            ConfirmationPanel.Visible = False
            LoginPanel.Visible = True


        End If
    End Sub

    Protected Sub Unsubscribe(sender As Object, e As EventArgs)
        Page.Validate()

        If (Page.IsValid) Then

            If SharedFunctions.Unsubscribe(tbEmail.Text) Then
                ConfirmationPanel.Visible = True
                LoginPanel.Visible = False
            End If
        Else
            Response.Write("An error has occurred while attempting to process your request.")
        End If

    End Sub


End Class