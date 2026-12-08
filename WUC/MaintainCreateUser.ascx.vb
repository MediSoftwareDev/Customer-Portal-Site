
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls
Imports System.Web.SessionState

Public Class WUC_MaintainCreateUser
    Inherits System.Web.UI.UserControl

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Page.IsPostBack = False Then
            lbCreateError.Text = ""
            lbCreateSuccess.Text = ""
        End If

    End Sub

    Protected Sub btnCreateUser_Click(sender As Object, e As EventArgs) Handles btnCreateUser.Click

        Page.Validate("CreateUser")

        Dim cmd As New SqlCommand()
        Dim SecurityLevel As Integer
        Dim CompanyID As String, Password As String
        'Dim WUC_UserAccountList As New UserAccountList

        CompanyID = HttpContext.Current.Session("CompanyID").ToString
        Password = "Medi" & CStr(Now.Year) & CStr(Now.Minute)
        SecurityLevel = 1  'User


        'Check if username already exists in system
        If SharedFunctions.ValidateUserName(tbUserName.Text) = True Then
            lbCreateError.Text = "Username already exists in system. Use a different username or modify user account to change settings."
            tbUserName.Focus()
            Return
        End If

        'Check if email address exists in system
        If SharedFunctions.ValidateEmailAddress(tbEmail.Text) = True Then
            lbCreateError.Text = "Email address already exists in system. Edit the existing account or try again."
            tbEmail.Focus()
            Return
        End If

        If Page.IsValid Then
            'Create Email Message
            Try
                Dim SB As New StringBuilder
                SB.Append("Insert into tblUsers(CompanyID,ProfileCompanyID,FirstName,LastName,Title,UserName,Password,Email,Phone,UserTypeID,IsLockedOut,LastLoginDate,SignUpDate,LastLoginBrowserVersion,Active,TFA) ")
                SB.Append("Values(" & CompanyID)
                SB.Append("," & CompanyID)
                SB.Append(",'" & tbFirstName.Text)
                SB.Append("','" & tbLastName.Text)
                SB.Append("','" & tbTitle.Text)
                SB.Append("','" & tbUserName.Text)
                SB.Append("','" & Password)
                SB.Append("','" & tbEmail.Text)
                SB.Append("','" & tbPhone.Text)
                SB.Append("'," & SecurityLevel)
                SB.Append(",0")
                SB.Append(",'" & Now.ToString())
                SB.Append("','" & Now.ToString())
                SB.Append("',NULL")
                SB.Append(",1,1)")

                cmd.CommandType = CommandType.Text
                cmd.CommandText = SB.ToString()
                cmd.Connection = SharedFunctions.GetDbConnection()
                cmd.Connection.Open()
                cmd.ExecuteNonQuery()
                cmd.Connection.Close()
                cmd.Dispose()

                'Send Email to created user
                Dim Message As New StringBuilder
                Message.Append(HttpContext.Current.Session("LoginName").ToString & " has created an account for you with Medicount's Customer Protal.")
                Message.Append("<BR>Web Site: CustomerPortal.medicount.com")
                Message.Append("<BR>User Name: " & tbUserName.Text)
                Message.Append("<BR>Password: " & Password)

                'Try
                '    SharedFunctions.SendEMail(tbEmail.Text, "A Message from Medicount Customer Portal", Message.ToString)
                'Catch ex As Exception
                '    LogPageError("Send Notification Email", ex.Message)
                '    SharedFunctions.SendEMail(ConfigurationManager.AppSettings("exception.report.email.list"), "Email to new user account failed", Message.ToString + "<BR>Error: " + ex.Message)
                'End Try

                'Refresh User Account List
                'WUC_UserAccountList.LoadgrdUserAccounts()

                lbCreateSuccess.Text = "User account created for " & tbUserName.Text & ".  An email has been sent to user with login and account information."

            Catch ex As Exception
                LogPageError("CreateUser", ex.Message)
            Finally
                cmd.Connection.Close()
                cmd.Dispose()
            End Try

            'Clear form fields
            tbUserName.Text = ""
            tbFirstName.Text = ""
            tbLastName.Text = ""
            tbEmail.Text = ""
            tbPhone.Text = ""
        End If

    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("WUC_MaintainCreateUser.ascx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class