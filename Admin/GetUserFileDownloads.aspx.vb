Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class GetUserFileDownloads
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ''select DownloadDate, (select top 1 CompanyName + ' - ' + AccessCode from tblCompany where ID = a.CompanyID) as Company, 
        ''UserName, [FileName], DisplayName, Filelocation,
        ''DownloadPage, Browser from tblFileDownloadLog a  left outer join tblCompany b on b.ID = a.CompanyID
        ''where b.AccessCode = '91'

        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = False Then

            ddlCompany.SelectedIndex = 0
            LoadCompanyList()
        End If
    End Sub

    Protected Sub btnGetHistory_Click(sender As Object, e As EventArgs) Handles btnGetHistory.Click
        gvDownloads.Visible = True
        LoadDownloadHistory()
    End Sub

    Protected Sub LoadDownloadHistory()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtFileDownloads As New DataTable

        Dim strBeginDate As String = tbBeginDate.Text
        Dim strEndDate As String = tbEndDate.Text
        Dim strCompany As String = ddlCompany.SelectedValue
        Dim strUserName As String = tbUserName.Text
        Dim strQueryAppend As String = ""

        Try


            If (strCompany.Trim() <> "0") Then
                strQueryAppend = " and a.CompanyID = '" & strCompany & "' "
            End If

            If (strUserName.Trim() <> "") Then
                strQueryAppend += "and a.UserName = '" & strUserName.ToLower() & "'"
            End If

            Sql = "select DownloadID, DownloadDate, (select top 1 CompanyName + ' - ' + AccessCode from tblCompany where ID = a.CompanyID) as Company, UserName, [FileName], DisplayName, Filelocation, DownloadPage, Browser from tblFileDownloadLog a left outer join tblCompany b on b.ID = a.CompanyID where DownloadDate >= '" & strBeginDate & "'" & "and DownloadDate <='" & strEndDate & "'" & strQueryAppend

            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtFileDownloads)


            gvDownloads.DataSource = dtFileDownloads
            gvDownloads.DataBind()

        Catch ex As Exception
            LogPageError("GetUserFileDownloads.aspx", ex.Message)
        Finally
            adapter.Dispose()
        End Try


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

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("GetUserFileDownloads.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class