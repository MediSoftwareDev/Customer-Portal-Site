
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class MaintainCompanyStaffNotification
    Inherits System.Web.UI.Page

    Dim dsFileType As New DataSet
    Dim dsEditList As New DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = "false" Then
            LoadCompanyList()
            'GetFileTypeList()
            'SetGridviewList()
            btnAdd.Visible = False
            btnSave.Visible = False
            pMsg.Visible = False

        End If
        lbSaveError.Text = ""
        lbSaveSuccess.Text = ""

    End Sub

    Protected Sub LoadCompanyList()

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
            LogPageError("LoadComanyList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Private Sub GetFileTypeList()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()


        Sql = "select 0 As FileTypeId, 'Select File Type' as FileTypeName, 0 as SortOrder  " & _
                "UNION ALL " & _
                "select FileTypeID, FileTypeName, ASCII(LEFT(FileTypeName,1)) as SortOrder from tblUploadFileTypes order by SortOrder"

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dsFileType)
        Catch ex As Exception
            LogPageError("GetFileTypeList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Private Sub GetEditList()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Sql = "select N.Company_ID,N.FileTypeID as OrigFileType,N.FileTypeID,N.NotificationEmail as OrigEmail,N.NotificationEmail " & _
                "from tblCompanyStaffNotification N inner join tblUploadFileTypes F ON N.FileTypeID = F.FileTypeID " & _
                "where Company_ID =" & ddlCompany.SelectedValue.ToString & " order by F.FileTypeName"

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dsEditList)
        Catch ex As Exception
            LogPageError("GetEditList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Private Sub SetGridviewList()
        gvUsers.DataSource = dsEditList
        gvUsers.DataBind()
    End Sub

    Protected Sub ddlCompany_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCompany.SelectedIndexChanged
        GetFileTypeList()
        GetEditList()
        SetGridviewList()
        btnAdd.Visible = True
        btnSave.Visible = True
        pMsg.Visible = True
    End Sub

    Private Sub gvUsers_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs) Handles gvUsers.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim ddl As DropDownList = e.Row.FindControl("ddlFileType")
            Dim dtFileType As DataTable = dsFileType.Tables(0)
            ddl.DataSource = dtFileType
            ddl.DataTextField = "FileTypeName"
            ddl.DataValueField = "FileTypeID"
            ddl.DataBind()

            Dim dr As DataRowView = e.Row.DataItem
            ddl.SelectedValue = dr("FileTypeID").ToString()
        End If

    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As System.EventArgs) Handles btnAdd.Click
        Save_GridView()
        GetFileTypeList()
        GetEditList()

        'Create new row
        Dim dr As DataRow = dsEditList.Tables(0).NewRow()
        dr("Company_ID") = ddlCompany.SelectedValue.ToString()
        dr("OrigFileType") = 0
        dr("FileTypeID") = 0
        dr("OrigEmail") = ""
        dr("NotificationEmail") = ""

        'Add row to dataset
        dsEditList.Tables(0).Rows.Add(dr)

        SetGridviewList()

    End Sub

    Protected Sub btnSave_Click(sender As Object, e As System.EventArgs) Handles btnSave.Click

        Save_GridView()
        GetFileTypeList()
        GetEditList()
        SetGridviewList()

    End Sub

    Protected Sub Save_GridView()

        Dim Sql As String = ""
        Dim cmd As New SqlCommand()
        Dim CompanyID As String, OrigEmailValue As String, NewEmailValue As String
        Dim OrigFileTypeID As String, NewFileTypeID As String
        Dim ddl As DropDownList
        Dim txt As TextBox
        Dim cbDelete As CheckBox

        'Loop through row and save changes
        For Each row As GridViewRow In gvUsers.Rows

            CompanyID = row.Cells(0).Text
            OrigFileTypeID = row.Cells(1).Text
            ddl = row.FindControl("ddlFileType")
            NewFileTypeID = ddl.SelectedValue
            OrigEmailValue = row.Cells(3).Text
            txt = row.FindControl("txtEmail")
            NewEmailValue = txt.Text
            cbDelete = row.FindControl("cbDelete")

            Try
                'Check if file type has changed OR email address has changed then update record OR record marked for deletion
                If cbDelete.Checked = True Then
                    Sql = "DELETE FROM tblCompanyStaffNotification WHERE Company_ID=" & ddlCompany.SelectedValue.ToString & " AND FileTypeID=" & OrigFileTypeID

                ElseIf NewFileTypeID <> "0" Then
                    If OrigFileTypeID <> NewFileTypeID Or OrigEmailValue <> NewEmailValue Then

                        If OrigFileTypeID = "0" Then 'New record
                            Sql = "INSERT INTO tblCompanyStaffNotification(Company_ID,FileTypeID,NotificationEmail) VALUES(" & ddlCompany.SelectedValue.ToString & "," & NewFileTypeID & ",'" & NewEmailValue & "') "
                        ElseIf OrigFileTypeID = NewFileTypeID And OrigEmailValue <> NewEmailValue Then  'Email Address changed
                            Sql = "UPDATE tblCompanyStaffNotification SET NotificationEmail='" & NewEmailValue & "' WHERE Company_ID=" & ddlCompany.SelectedValue.ToString & " AND FileTypeID=" & NewFileTypeID
                        ElseIf OrigFileTypeID <> NewFileTypeID Then
                            Sql = "DELETE FROM tblCompanyStaffNotification WHERE Company_ID=" & ddlCompany.SelectedValue.ToString & " AND FileTypeID=" & OrigFileTypeID & "; " & _
                                    "INSERT INTO tblCompanyStaffNotification(Company_ID,FileTypeID,NotificationEmail) VALUES(" & ddlCompany.SelectedValue.ToString & "," & NewFileTypeID & ",'" & NewEmailValue & "') "
                        End If

                        'Set OrigValue to NewValue
                        row.Cells(3).Text = NewEmailValue

                    End If
                End If

                'If Sql not blank then execute it.
                If Sql <> "" Then
                    cmd.CommandType = CommandType.Text
                    cmd.Connection = SharedFunctions.GetDbConnection()
                    cmd.CommandText = Sql
                    cmd.Connection.Open()
                    cmd.ExecuteNonQuery()
                    cmd.Connection.Close()
                End If
            Catch ex As SqlException
                LogPageError("Save_GridView", ex.Message)
            End Try

            lbSaveSuccess.Text = "Staff Notifications Updated"
        Next

    End Sub



    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("MaintainCustomerStaffnotification.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub


End Class