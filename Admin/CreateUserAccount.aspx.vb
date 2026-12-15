
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class CreateUserAccount
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = False Then
            lbCreateError.Text = ""
            lbCreateSuccess.Text = ""
            ddlCompany.SelectedIndex = 0
            ddlSecurity.SelectedIndex = 0

            tbUserName.Focus()
            LoadCompanyList()
        End If

    End Sub

    Protected Sub LoadCompanyList()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtCompanyList As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spMaint_GetCompanyList"
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtCompanyList)

            ddlCompany.DataSource = dtCompanyList
            ddlCompany.DataValueField = "CompanyID"
            ddlCompany.DataTextField = "CompanyName"
            ddlCompany.DataBind()
        Catch ex As Exception
            LogPageError("LoadCompanyList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Protected Sub ddlCompany_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCompany.SelectedIndexChanged

        'If Medicount is selected as company then show Manager and Admin security levels
        If ddlCompany.SelectedValue = "282" Then
            ddlSecurity.Items(2).Enabled = True
            ddlSecurity.Items(3).Enabled = True
            ddlSecurity.Items(4).Enabled = True
            'ddlSecurity.Items(5).Enabled = True
            ddlSecurity.SelectedIndex = 2  'Manager
        Else
            ddlSecurity.Items(2).Enabled = False
            ddlSecurity.Items(3).Enabled = False
            ddlSecurity.Items(4).Enabled = True
            ddlSecurity.SelectedIndex = 1  'User
        End If
    End Sub

    Protected Sub btnCreateUser_Click(sender As Object, e As EventArgs) Handles btnCreateUser.Click

        Page.Validate("CreateUser")

        Dim cmd As New SqlCommand()
        Dim ProfileCompanyID As Integer
        Dim PhoneNumber As String = Nothing


        'Determine ProfileCompanyID. Can be 282 since not in company list of web site
        If ddlCompany.SelectedValue = 282 Then
            ProfileCompanyID = 1
        Else
            ProfileCompanyID = CInt(ddlCompany.SelectedValue)
        End If

        'Check if username already exists in system
        If SharedFunctions.ValidateUserName(tbUserName.Text) = True Then
            lbCreateError.Text = "Username already exists in system. Use a different username or modify user account to change settings."
            Return
        End If

        'Check if email address exists in system
        If SharedFunctions.ValidateEmailAddress(tbEmail.Text) = True Then
            lbCreateError.Text = "Email address already exists in system. Edit the existing account or try again."
            tbEmail.Focus()
            Return
        End If


        If (Page.IsValid) Then


            'Create Insert statement
            Try
                'Build Insert SQL Statement
                Dim SB As New StringBuilder
                SB.Append("Insert into tblUsers(CompanyID,ProfileCompanyID,FirstName,LastName,Title,UserName,Password, Email,Phone,UserTypeID,IsLockedOut,LastLoginDate,SignUpDate,LastLoginBrowserVersion,Active,EmailAlertSubscription) ")
                SB.Append("Values(" & ddlCompany.SelectedValue)
                SB.Append("," & ProfileCompanyID)
                SB.Append(",'" & tbFirstName.Text)
                SB.Append("','" & tbLastName.Text)
                SB.Append("','" & tbTitle.Text)
                SB.Append("','" & tbUserName.Text)
                SB.Append("','" & CGCipher.Encrypt(tbPassword.Text, SharedFunctions.GetCompany()))
                SB.Append("','" & tbEmail.Text)
                SB.Append("','" & tbPhone.Text)
                SB.Append("'," & ddlSecurity.SelectedValue)
                SB.Append(",0")
                SB.Append(",'" & Now.ToString())
                SB.Append("','" & Now.ToString())
                SB.Append("',NULL")
                SB.Append(",1")
                SB.Append("," & If(cbEmailAlert.Checked, "1", "0"))
                SB.Append(")")

                cmd.CommandType = CommandType.Text
                cmd.CommandText = SB.ToString()
                cmd.Connection = SharedFunctions.GetDbConnection()
                cmd.Connection.Open()
                cmd.ExecuteNonQuery()
                cmd.Connection.Close()
                cmd.Dispose()

            Catch ex As Exception
                LogPageError("CreateUser", ex.Message)
            Finally
                cmd.Connection.Close()
                cmd.Dispose()
            End Try

            lbCreateSuccess.Text = "User account created for " & tbUserName.Text

            'Clear form fields
            tbUserName.Text = ""
            tbFirstName.Text = ""
            tbLastName.Text = ""
            tbTitle.Text = ""
            tbPassword.Text = ""
            tbConfirmPassword.Text = ""
            tbEmail.Text = ""
            tbPhone.Text = ""
            ddlCompany.SelectedIndex = 0
            ddlSecurity.SelectedIndex = 0
        End If


    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("CreateUserAccount.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class