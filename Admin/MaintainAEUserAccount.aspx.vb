
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class MaintainAEUserAccount
    Inherits System.Web.UI.Page

    Dim dtgvCompanyList As New DataTable

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If


        If Page.IsPostBack = False Then
            lbError.Text = ""
            lbSuccess.Text = ""
            LoadCompanyList()
            ddlCompany.Focus()
            ddlCompany.SelectedValue = "282" 'Default to Medicount on load
            ViewState("SortDirection") = "UserName ASC"

            LoadgrdUserAccounts()
        End If

        LoadGridViewCompanyList()

    End Sub

    Protected Sub LoadCompanyList()

        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtCompanyList As New DataTable
        Dim ae_emailId As String = Convert.ToString(HttpContext.Current.Session("Email"))
        Try
            cmd.CommandType = CommandType.StoredProcedure
            'cmd.CommandText = "spMaint_GetCompanyList"
            cmd.CommandText = "spMaint_GetCompanyListForAE"
            cmd.Parameters.Add("@AE_EmailID", SqlDbType.NChar).Value = ae_emailId
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtCompanyList)

            ddlCompany.DataSource = dtCompanyList
            ddlCompany.DataValueField = "CompanyID"
            ddlCompany.DataTextField = "CompanyName"
            ddlCompany.DataBind()
        Catch ex As Exception
            LogPageError("LoadComanyList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Protected Sub LoadGridViewCompanyList()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim ae_emailId As String = Convert.ToString(HttpContext.Current.Session("Email"))
        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spMaint_GetCompanyListForAE"
            cmd.Parameters.Add("@AE_EmailID", SqlDbType.NChar).Value = ae_emailId
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtgvCompanyList)
        Catch ex As Exception
            LogPageError("LoadGridViewCompanyList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Protected Sub LoadgrdUserAccounts()

        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUsers As New DataTable
        Dim User_Email As String = Convert.ToString(HttpContext.Current.Session("Email"))
        Try
            Dim selectedValue As String = ddlCompany.SelectedValue.Trim()
            Dim companyIdValue As Object = DBNull.Value

            If selectedValue <> "" AndAlso selectedValue <> "0" Then
                Dim companyId As Integer

                If Not Integer.TryParse(selectedValue, companyId) OrElse companyId <= 0 Then
                    gvUsers.DataSource = Nothing
                    gvUsers.DataBind()
                    LogPageError("LoadUsersGrid", "The selected company value is not a valid CompanyID.")
                    Return
                End If

                companyIdValue = companyId
            End If

            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spMaint_GetAEUsers"
            cmd.Parameters.Add("@CompanyID", SqlDbType.Int).Value = companyIdValue
            cmd.Parameters.Add("@UserEmail", SqlDbType.NChar).Value = User_Email
            cmd.Connection = SharedFunctions.GetDbConnection()

            adapter.SelectCommand = cmd
            adapter.Fill(dtUsers)

            If dtUsers.Rows.Count > 0 Then
                Dim dataView As New DataView(dtUsers)

                If ViewState("SortDirection") IsNot Nothing Then
                    dataView.Sort = ViewState("SortDirection").ToString()
                End If

                gvUsers.DataSource = dataView
            Else
                gvUsers.DataSource = Nothing
            End If

            gvUsers.DataBind()

        Catch ex As Exception
            LogPageError("LoadUsersGrid", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Protected Sub ddlCompany_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCompany.SelectedIndexChanged

        LoadgrdUserAccounts()
    End Sub

    Protected Sub gvUsers_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs)

        'Checking whether the Row is Data Row
        If (e.Row.RowType = DataControlRowType.DataRow) Then

            'Check if gridview row in edit mode
            If (e.Row.RowState And DataControlRowState.Edit) <> 0 Then

                'Bind the company list to each row of data
                Dim ddlCompany As DropDownList = CType(e.Row.FindControl("ddlCompany"), DropDownList)
                ddlCompany.DataSource = dtgvCompanyList
                ddlCompany.DataValueField = "CompanyID"
                ddlCompany.DataTextField = "CompanyName"
                ddlCompany.DataBind()

                ddlCompany.SelectedValue = DirectCast(e.Row.DataItem, DataRowView)("CompanyID").ToString()


                'Get security list
                Dim ddlSecurity As DropDownList = CType(e.Row.FindControl("ddlSecurity"), DropDownList)
                If ddlCompany.SelectedValue = "282" Then 'Medicount
                    ddlSecurity.Items(2).Enabled = True
                    ddlSecurity.Items(3).Enabled = True
                Else
                    ddlSecurity.Items(2).Enabled = False
                    ddlSecurity.Items(3).Enabled = False
                End If

            End If

            'If command is delete then add javascript confirmation
            Dim item As String = e.Row.Cells(2).Text
            For Each button As LinkButton In e.Row.Cells(0).Controls.OfType(Of LinkButton)()
                If button.CommandName = "Delete" Then
                    button.Attributes("onclick") = "if(!confirm('Do you want to delete user?')){ return false; };"
                End If
            Next

        End If

    End Sub

    Protected Sub gvUsers_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvUsers.PageIndexChanging
        gvUsers.PageIndex = e.NewPageIndex
        'gvUsers.DataBind()
        LoadgrdUserAccounts()
    End Sub

    Protected Sub gvUsers_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvUsers.Sorting

        Dim direction As String

        If ViewState("SortDirection").ToString.Contains("ASC") Then
            direction = "DESC"
        Else
            direction = "ASC"
        End If

        ViewState("SortDirection") = e.SortExpression & " " & direction

        LoadgrdUserAccounts()

    End Sub

    Protected Sub gvUsers_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        'Set the edit index.
        gvUsers.EditIndex = e.NewEditIndex
        LoadgrdUserAccounts()
    End Sub

    Protected Sub gvUsers_RowCancelEdit(ByVal sender As Object, ByVal e As EventArgs)
        'Set the edit index.
        gvUsers.EditIndex = -1
        LoadgrdUserAccounts()
    End Sub

    Protected Sub gvUsers_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs)

        Dim cmd As New SqlCommand()

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Delete From tblUsers Where UserName='" & e.Values("UserName").ToString() & "' "
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()

            gvUsers.EditIndex = -1
            LoadgrdUserAccounts()
        Catch ex As Exception
            LogPageError("Row Deleting", ex.Message)
        Finally
            cmd.Connection.Close()
            cmd.Dispose()
        End Try

    End Sub

    Protected Sub gvUsers_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)

        Dim cmd As New SqlCommand()
        Dim UserID As String, UserName As String, FirstName As String, Title As String, LastName As String, CompanyID As String, ProfileCompanyID As String
        Dim Email As String, Phone As String, UserTypeID As String
        Dim Locked As Int16, Active As Int16, EmailAlerts As Int16
        Dim Row As GridViewRow
        Dim ddlCompany As DropDownList, ddlSecurity As DropDownList
        Dim cbLocked As CheckBox, cbActive As CheckBox, cbEmailAlerts As CheckBox


        Row = gvUsers.Rows(e.RowIndex)

        Try
            UserID = e.NewValues("UserID").ToString
            UserName = e.NewValues("UserName").ToString
            If IsNothing(e.NewValues("FirstName")) Then
                FirstName = ""
            Else
                FirstName = e.NewValues("FirstName").ToString
            End If
            If IsNothing(e.NewValues("LastName")) Then
                LastName = ""
            Else
                LastName = e.NewValues("LastName").ToString
            End If
            If IsNothing(e.NewValues("Title")) Then
                Title = ""
            Else
                Title = e.NewValues("Title").ToString
            End If
            ddlCompany = Row.Cells(7).Controls(1)
            CompanyID = ddlCompany.Text

            'If company is changed to Medicount then keep profile company.
            If CompanyID = "282" Then   'Medicount
                ProfileCompanyID = e.NewValues("ProfileCompanyID").ToString
            Else
                ProfileCompanyID = CompanyID
            End If

            ddlSecurity = Row.Cells(8).Controls(1)
            'If company not Medicount then can only be security level of User
            If CompanyID <> "282" Then
                UserTypeID = "1"
            Else
                UserTypeID = ddlSecurity.SelectedValue
            End If

            If IsNothing(e.NewValues("Email")) Then
                Email = ""
            Else
                Email = e.NewValues("Email").ToString
            End If
            If IsNothing(e.NewValues("Phone")) Then
                Phone = ""
            Else
                Phone = e.NewValues("Phone").ToString
            End If

            cbLocked = Row.Cells(13).Controls(0)
            If cbLocked.Checked = True Then
                Locked = 1
            Else
                Locked = 0
            End If

            cbActive = Row.Cells(14).Controls(0)
            If cbActive.Checked = True Then
                Active = 1
            Else
                Active = 0
            End If

            cbEmailAlerts = Row.Cells(15).Controls(0)
            If cbEmailAlerts.Checked = True Then
                EmailAlerts = 1
            Else
                EmailAlerts = 0
            End If

            'Build SQL query
            Dim SB As New StringBuilder
            SB.Append("Update tblUsers SET UserName ='" & UserName)
            SB.Append("', CompanyID=" & CompanyID)
            SB.Append(", ProfileCompanyID=" & ProfileCompanyID)
            SB.Append(", UserTypeID=" & UserTypeID)
            SB.Append(", FirstName='" & FirstName)
            SB.Append("', LastName='" & LastName)
            SB.Append("', Title='" & Title)
            SB.Append("', Email='" & Email)
            SB.Append("', Phone='" & Phone)
            SB.Append("', IsLockedOut=" & Locked)
            SB.Append(", Active=" & Active)
            SB.Append(", EmailAlertSubscription=" & EmailAlerts)
            SB.Append(", LastUpdatedDate='" & Now.ToString & "' ")
            SB.Append("  Where UserID=" & UserID)

            cmd.CommandType = CommandType.Text
            cmd.CommandText = SB.ToString
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()

            gvUsers.EditIndex = -1
            LoadgrdUserAccounts()

        Catch ex As Exception
            LogPageError("Row Updating", ex.Message)
        Finally
            cmd.Connection.Close()
            cmd.Dispose()
        End Try
    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("MaintainAEUserAccount.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class