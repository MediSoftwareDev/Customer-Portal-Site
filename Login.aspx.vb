Public Class Login
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Set focus to username control
        tbUserName.Focus()

        If Page.IsPostBack = False Then
            tbUserName.Text = ""
            tbPassword.Text = ""
            lbError.Text = ""
            divLogin.Visible = True
            divOTP.Visible = False
        End If

        If divOTP.Visible = True Then
            tbOTPCode.Focus()
        End If
    End Sub

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        Dim Authflag As Int16
        Dim otpResult As String

        Authflag = SharedFunctions.AuthenticateUser(tbUserName.Text, tbPassword.Text.Trim(), Request.Browser.Type)

        If Authflag = 1 Then

            otpResult = SharedFunctions.SendOTPCode(tbUserName.Text.ToString().Trim(), "sent")
            If otpResult <> "Error in Sending Email.Please contact Medicount Inc." Then
                divLogin.Visible = False
                divOTP.Visible = True
                lblVerifyText.Text = otpResult
            Else
                lbError.Text = "Error in Sending Email.Please contact Medicount Inc."
            End If

        ElseIf Authflag = 5 Then ' bot user
            'Response.Redirect("~/Admin/SnapshotProcess.aspx")
            'Response.Redirect("~/Reports/AdjustmentReviewReport.aspx")
            Response.Redirect("~/Home.aspx")
            'Response.Redirect("~/Reports/ExecutivePerformanceReport.aspx")
        ElseIf Authflag = 2 Then
            lbError.Text = "User Account is locked or inactive. Please contact Medicount for assistance."
        ElseIf Authflag = 3 Then
            lbError.Text = "User Name not found."
        ElseIf Authflag = 4 Then
            lbError.Text = "Your User Password is older than 90 days and has expired.  Please <a href=""/ResetPassword.aspx"">Reset Your Password</a>."
        Else
            lbError.Text = "User Name or Password is not correct."
        End If
        tbPassword.Focus()

    End Sub

    Protected Sub btnVerifyOTP_Click(sender As Object, e As EventArgs) Handles btnVerifyOTP.Click

        Dim Result As String

        Result = SharedFunctions.VerifyOTP(tbOTPCode.Text, "Verify")
        If Result = "Success" Then
            Response.Redirect("Home.aspx")
        Else
            lblErrVerifyOTP.Text = Result
        End If

    End Sub

    Protected Sub btnResendOTP_Click(sender As Object, e As EventArgs) Handles btnResendOTP.Click

        Dim otpResult As String
        Dim UserName As String

        If IsDBNull(Session("UserName")) = True Then
            Response.Redirect("Login.aspx")
        End If

        UserName = Session("UserName")
        divLogin.Visible = False
        divOTP.Visible = True
        otpResult = SharedFunctions.SendOTPCode(UserName.ToString().Trim(), "re-sent")
        lblVerifyText.Text = otpResult

        tbOTPCode.Text = ""
        lblErrVerifyOTP.Text = ""
        btnResendOTP.Enabled = False

    End Sub

End Class

