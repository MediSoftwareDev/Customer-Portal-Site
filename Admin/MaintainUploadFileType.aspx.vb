
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class MaintainUploadFileType
    Inherits System.Web.UI.Page

    Dim dtList As New DataTable

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If


        If Page.IsPostBack = False Then
            lbError.Text = ""
            lbSuccess.Text = ""
            GetFileTypeList()
            SetFileTypeList()
        End If

    End Sub

    Protected Sub GetFileTypeList()

        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Select FileTypeID, FileTypeName, NotificationEmail, IsAdminFileType, Active, IsEmailWithAttachment From tblUploadFileTypes Order by Active desc, FileTypeName"
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtList)

        Catch ex As Exception
            LogPageError("GetFileTypeList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Protected Sub SetFileTypeList()
        gvUploadType.DataSource = dtList
        gvUploadType.DataBind()
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As System.EventArgs) Handles btnAdd.Click

        Save_GridView()
        GetFileTypeList()

        lbSuccess.Text = ""

        'Create new row
        Dim dr As DataRow = dtList.NewRow()
        dr("FileTypeID") = 0
        dr("FileTypeName") = ""
        dr("NotificationEmail") = ""
        dr("IsAdminFileType") = 0
        dr("Active") = 1
        dr("IsEmailWithAttachment") = 0

        'Add row to dataset
        dtList.Rows.InsertAt(dr, 0)

        gvUploadType.DataSource = dtList
        gvUploadType.DataBind()

    End Sub

    Protected Sub btnSave_Click(sender As Object, e As System.EventArgs) Handles btnSave.Click

        lbError.Text = ""

        Save_GridView()
        GetFileTypeList()
        SetFileTypeList()
    End Sub

    Protected Sub gvUploadType_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs)

        'Checking whether the Row is Data Row
        If (e.Row.RowType = DataControlRowType.DataRow) Then

            'If row is not active then gray out
            Dim cbActive As CheckBox = CType(e.Row.FindControl("cbActive"), CheckBox)
            Dim tbFileTypeName As TextBox = CType(e.Row.FindControl("tbFileTypeName"), TextBox)
            Dim tbNotificationEmail As TextBox = CType(e.Row.FindControl("tbNotificationEmail"), TextBox)
            Dim cbIsEmailWithAttachment As CheckBox = CType(e.Row.FindControl("cbIsEmailWithAttachment"), CheckBox)

            If cbActive.Checked = False Then
                e.Row.BackColor = Drawing.Color.LightGray
                tbFileTypeName.BackColor = Drawing.Color.LightGray
                tbNotificationEmail.BackColor = Drawing.Color.LightGray
                cbActive.BackColor = Drawing.Color.LightGray
                cbIsEmailWithAttachment.BackColor = Drawing.Color.LightGray
            End If
        End If

    End Sub

    Protected Sub Save_GridView()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Dim FileTypeID As String, FileTypeName As String, NotificationEmail As String
        Dim Active As Int16
        Dim IsAdminFileType As Int16
        Dim txt As TextBox
        Dim cbActive As CheckBox
        Dim cbIsAdminFileType As CheckBox
        Dim cbIsEmailWithAttachment As CheckBox
        Dim IsAttachment As Int16

        'Loop through row and save changes
        For Each row As GridViewRow In gvUploadType.Rows

            FileTypeID = row.Cells(0).Text
            txt = row.FindControl("tbFileTypeName")
            FileTypeName = txt.Text.Trim
            txt = row.FindControl("tbNotificationEmail")
            NotificationEmail = txt.Text.Trim
            cbIsAdminFileType = row.FindControl("cbIsAdminFileType")
            If cbIsAdminFileType.Checked = True Then
                IsAdminFileType = 1
            Else
                IsAdminFileType = 0
            End If

            cbActive = row.FindControl("cbActive")
            If cbActive.Checked = True Then
                Active = 1
            Else
                Active = 0
            End If

            cbIsEmailWithAttachment = row.FindControl("cbIsEmailWithAttachment")
            If cbIsEmailWithAttachment.Checked = True Then
                IsAttachment = 1
            Else
                IsAttachment = 0
            End If

            'Create SQL Statements
            Try
                'Build SQL query
                Dim SB As New StringBuilder

                If FileTypeID = "0" Then   'Insert record
                    SB.Append("Insert into tblUploadFileTypes(FileTypeName, NotificationEmail, IsAdminFileType, Active, IsEmailWithAttachment) ")
                    SB.Append(" Values('" & FileTypeName & "', '" & NotificationEmail & "', " & IsAdminFileType & ",1," & IsAttachment & ")")
                Else 'Update record
                    SB.Append("Update tblUploadFileTypes Set FileTypeName ='" & FileTypeName)
                    SB.Append("', NotificationEmail='" & NotificationEmail)
                    SB.Append("', IsAdminFileType=" & IsAdminFileType)
                    SB.Append(", Active=" & Active)
                    SB.Append(", IsEmailWithAttachment=" & IsAttachment)
                    SB.Append("  Where FileTypeID=" & FileTypeID)
                End If

                cmd.CommandType = CommandType.Text
                cmd.CommandText = SB.ToString
                cmd.Connection = SharedFunctions.GetDbConnection()
                cmd.Connection.Open()
                cmd.ExecuteNonQuery()
                cmd.Connection.Close()
                lbSuccess.Text = "Save Complete"

            Catch ex As Exception
                LogPageError("Save_GridView", ex.Message)
            Finally
                adapter.Dispose()
            End Try
        Next

    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("MaintainUploadFileType.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub


End Class