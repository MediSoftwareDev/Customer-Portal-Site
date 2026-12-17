Imports System.Data.SqlClient
Imports System.IO


Public Class SiteMaster
    Inherits MasterPage

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        'If user not logged in then redirect to login page
        If Session("UserName") Is Nothing Then
            Response.Redirect("~/Login.aspx")
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim userRole As String = Convert.ToString(Session("SecRole")).Trim()

        If userRole = "Admin" Then
            lnkResetPassword.Visible = True
        Else
            lnkResetPassword.Visible = False
        End If
        If Page.IsPostBack = False Then

            'If user is manager or admin then show company list dropdown
            If Session("SecRole") = "Manager" Or Session("SecRole") = "Admin" Then
                lbCompanyName.Visible = False
                lbCompanyList.Visible = True
                lbCompanyList.Text = "SELECT COMPANY OR CODE"
                ddlCompanyList.Visible = True
                ddlCompanyCode.Visible = True
                tdSiteAdmin.Visible = True

                tdAuditReports.Visible = False

                Call LoadCompanyList()
                Call LoadCompanyListCode()
                ddlCompanyList.SelectedValue = Session("CurrentCompanyID")
                ddlCompanyCode.SelectedValue = Session("CurrentCompanyID")

            ElseIf Session("SecRole") = "User" Then
                'If user then show company name
                lbCompanyList.Visible = False
                ddlCompanyList.Visible = False
                ddlCompanyCode.Visible = False
                tdSiteAdmin.Visible = False
                lbCompanyName.Visible = True
                tdAuditReports.Visible = False
                lbCompanyName.Text = "COMPANY: " & Session("CompanyName").ToString()
            Else
                'If audiot then show company name
                lbCompanyList.Visible = False
                ddlCompanyList.Visible = False
                ddlCompanyCode.Visible = False
                lbCompanyName.Visible = True

                tdDashboard.Visible = False
                tdRunsUpload.Visible = False
                tdFileUpload.Visible = False
                tdFileDownload.Visible = False
                tdReports.Visible = False

                tdContactUs.Visible = False
                tdSiteAdmin.Visible = False
                tdAuditReports.Visible = True

                lbCompanyName.Text = "COMPANY: " & Session("CompanyName").ToString()
            End If

            lblAEName.Text = "Account Executive : " + Session("AcctExecName").ToString() + ", " + Session("AcctExecEmailID").ToString() + ", " + Session("AcctExecPhoneNo").ToString()

        End If

    End Sub

    Protected Sub LoadCompanyList()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtCompanyList As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spGetCompanyList"
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtCompanyList)

            ddlCompanyList.DataSource = dtCompanyList
            ddlCompanyList.DataValueField = "CompanyID"
            ddlCompanyList.DataTextField = "CompanyName"
            ddlCompanyList.DataBind()

        Catch ex As Exception
            LogPageError("LoadCompanyList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub
    Protected Sub LoadCompanyListCode()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtCompanyList As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spGetCompanyListCode"
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtCompanyList)

            ddlCompanyCode.DataSource = dtCompanyList
            ddlCompanyCode.DataValueField = "CompanyID"
            ddlCompanyCode.DataTextField = "CompanyCode"
            ddlCompanyCode.DataBind()

        Catch ex As Exception
            LogPageError("LoadCompanyListCode", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub
    Protected Sub ddlCompanyCode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCompanyCode.SelectedIndexChanged
        Dim PageName As String
        Session("CurrentCompanyID") = ddlCompanyCode.SelectedValue
        ddlCompanyList.AutoPostBack = False
        ddlCompanyList.SelectedValue = Session("CurrentCompanyID")
        ddlCompanyList.AutoPostBack = True

        Try
            'Store current company in user record
            Call SharedFunctions.UpdateCurrentCompany()
            lblAEName.Text = "AcctExecutive : " + Session("AcctExecName").ToString() + ", " + Session("AcctExecEmailID").ToString() + ", " + Session("AcctExecPhoneNo").ToString()
        Catch ex As Exception
            LogPageError("ddlCompanyCode_SelectedItemChanged", ex.Message)
        End Try

        'Redirect to same page to reload
        PageName = Path.GetFileName(Request.PhysicalPath).ToString
        If PageName = "Dashboard.aspx" Or PageName = "RunsUpload.aspx" Or PageName = "FileUpload.aspx" Then
            Response.Redirect(Page.AppRelativeVirtualPath)
        End If

    End Sub

    Protected Sub ddlCompanyList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCompanyList.SelectedIndexChanged

        Dim PageName As String

        'Set current company to selected value
        Session("CurrentCompanyID") = ddlCompanyList.SelectedValue
        ddlCompanyCode.AutoPostBack = False
        ddlCompanyCode.SelectedValue = Session("CurrentCompanyID")
        ddlCompanyCode.AutoPostBack = True

        Try
            'Store current company in user record
            Call SharedFunctions.UpdateCurrentCompany()
            lblAEName.Text = "AcctExecutive : " + Session("AcctExecName").ToString() + ", " + Session("AcctExecEmailID").ToString() + ", " + Session("AcctExecPhoneNo").ToString()
        Catch ex As Exception
            LogPageError("ddlCompanyList_SelectedItemChanged", ex.Message)
        End Try

        'Redirect to same page to reload
        PageName = Path.GetFileName(Request.PhysicalPath).ToString
        If PageName = "Dashboard.aspx" Or PageName = "RunsUpload.aspx" Or PageName = "FileUpload.aspx" Then
            Response.Redirect(Page.AppRelativeVirtualPath)
        End If

    End Sub


    Protected Sub lbLogout_Click(sender As Object, e As EventArgs) Handles lbLogout.Click

        If HttpContext.Current.Session("IsSurvey") = "1" Then
            Response.Redirect("~/MedicountSurvey.aspx")
        Else
            Session.Abandon()
            Response.Redirect("~/Login.aspx")
        End If

    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("Site.Master - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class