
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Net
Imports System.Web.UI.WebControls

Public Class MaintainNewsFeed
    Inherits System.Web.UI.Page

    Dim dtNews As New DataTable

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
            LoadgrdNewsFeed()
            SetGridviewList()
        End If
    End Sub

    Protected Sub LoadgrdNewsFeed()

        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Select NewsFeedID, Category, Title, Summary, PicturePath, DocumentPath, PowerPointPath, BeginDate, EndDate, EmailAlert, EmailAlertSent from tblNewsFeed order by Category, BeginDate desc"
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtNews)

        Catch ex As Exception
            LogPageError("LoadgrdNewsFeed", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Private Sub SetGridviewList()
        gvNewsFeed.DataSource = dtNews
        gvNewsFeed.DataBind()
    End Sub

    Protected Sub gvNewsFeed_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs)

        'Checking whether the Row is Data Row
        If (e.Row.RowType = DataControlRowType.DataRow) Then
            'If command is delete then add javascript confirmation
            Dim item As String = e.Row.Cells(0).Text
            For Each button As LinkButton In e.Row.Cells(0).Controls.OfType(Of LinkButton)()
                If button.CommandName = "Delete" Then
                    button.Attributes("onclick") = "if(!confirm('Do you want to delete " + item + "?')){ return false; };"
                End If
            Next
        End If

    End Sub

    Protected Sub gvNewsFeed_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvNewsFeed.PageIndexChanging
        gvNewsFeed.PageIndex = e.NewPageIndex
        LoadgrdNewsFeed()
        SetGridviewList()
    End Sub

    Protected Sub gvNewsFeed_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        'Set the edit index.
        gvNewsFeed.EditIndex = e.NewEditIndex
        LoadgrdNewsFeed()
        SetGridviewList()
    End Sub

    Protected Sub gvNewsFeed_RowCancelEdit(ByVal sender As Object, ByVal e As EventArgs)
        'Set the edit index.
        gvNewsFeed.EditIndex = -1
        LoadgrdNewsFeed()
        SetGridviewList()
    End Sub

    Protected Sub gvNewsFeed_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs)

        Dim cmd As New SqlCommand()

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Delete From tblNewsFeed Where NewsFeedID=" & e.Values("NewsFeedID").ToString()
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()

            gvNewsFeed.EditIndex = -1
            LoadgrdNewsFeed()
            SetGridviewList()
        Catch ex As Exception
            LogPageError("Row Deleting", ex.Message)
        Finally
            cmd.Connection.Close()
            cmd.Dispose()
        End Try

    End Sub

    Protected Sub gvNewsFeed_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)

        Dim PictureSaveToPath As String = ConfigurationManager.AppSettings.Item("upload.content.path") & "ZZ-MedicountFiles\NewsFeedPictures\"
        Dim DocumentSaveToPath As String = ConfigurationManager.AppSettings.Item("upload.content.path") & "ZZ-MedicountFiles\NewsFeedDocuments\"
        Dim PowerPointSaveToPath As String = ConfigurationManager.AppSettings.Item("upload.content.path") & "ZZ-MedicountFiles\NewsFeedDocuments\"
        Dim cmd As New SqlCommand()
        Dim Category As String, Title As String, Summary As String, BeginDate As String, EndDate As String, NewsFeedID As String
        Dim DocumentFileName As String, PictureFileName As String, PowerPointFileName As String
        ''Dim OrigPicturePath As String, OrigDocumentPath As String
        Dim Row As GridViewRow
        Dim txt As TextBox
        Dim ddl As DropDownList
        Dim ful As System.Web.UI.WebControls.FileUpload
        Dim PostedPictureFile As HttpPostedFile, PostedDocumentFile As HttpPostedFile, PostedPowerPointFile As HttpPostedFile
        Dim EmailAlert As Int16
        Dim EmailAlertSend As String
        Dim cbEmailAlerts As CheckBox
        Row = gvNewsFeed.Rows(e.RowIndex)

        Try
            NewsFeedID = e.NewValues("NewsFeedID").ToString
            ddl = Row.Cells(2).Controls(1)
            Category = ddl.Text
            Title = e.NewValues("Title").ToString.Replace("'", "''")
            Summary = e.NewValues("Summary").ToString.Replace("'", "''")
            BeginDate = e.NewValues("BeginDate").ToString
            EndDate = e.NewValues("EndDate").ToString

            'Save picture to network folder
            ful = Row.Cells(5).Controls(1) 'edit row file upload control
            PostedPictureFile = ful.PostedFiles(0)
            If PostedPictureFile.FileName <> String.Empty Then   'File selected to upload
                PictureFileName = Path.GetFileName(PostedPictureFile.FileName)
                PictureSaveToPath = PictureSaveToPath & PictureFileName
                PostedPictureFile.SaveAs(PictureSaveToPath)
            Else
                txt = Row.Cells(5).Controls(3)  'edit row text box
                If txt.Text.Trim = String.Empty Then
                    PictureSaveToPath = String.Empty
                Else
                    PictureSaveToPath = txt.Text.Trim
                End If
            End If


            'Save document to network folder
            ful = Row.Cells(6).Controls(1) 'edit row file upload control
            PostedDocumentFile = ful.PostedFiles(0)
            If PostedDocumentFile.FileName <> String.Empty Then   'File selected to upload
                DocumentFileName = Path.GetFileName(PostedDocumentFile.FileName)
                DocumentSaveToPath = DocumentSaveToPath & DocumentFileName
                PostedDocumentFile.SaveAs(DocumentSaveToPath)
            Else
                txt = Row.Cells(6).Controls(3)  'edit row text box
                If txt.Text.Trim = String.Empty Then
                    DocumentSaveToPath = String.Empty
                Else
                    DocumentSaveToPath = txt.Text.Trim
                End If
            End If

            'Save power point to network folder
            ful = Row.Cells(7).Controls(1) 'edit row file upload control
            PostedPowerPointFile = ful.PostedFiles(0)
            If PostedPowerPointFile.FileName <> String.Empty Then   'File selected to upload
                PowerPointFileName = Path.GetFileName(PostedPowerPointFile.FileName)
                PowerPointSaveToPath = PowerPointSaveToPath & PowerPointFileName
                PostedPowerPointFile.SaveAs(PowerPointSaveToPath)
            Else
                txt = Row.Cells(7).Controls(3)  'edit row text box
                If txt.Text.Trim = String.Empty Then
                    PowerPointSaveToPath = String.Empty
                Else
                    PowerPointSaveToPath = txt.Text.Trim
                End If
            End If

            cbEmailAlerts = Row.Cells(10).Controls(0)
            If cbEmailAlerts.Checked = True Then
                EmailAlert = 1
            Else
                EmailAlert = 0
            End If

            'Insert new row else update
            'Build SQL query
            Dim SB As New StringBuilder

            If NewsFeedID = "0" Then
                SB.Append("Insert tblNewsFeed(Category,Title,Summary,PicturePath,DocumentPath,PowerPointPath,BeginDate,EndDate,EmailAlert) ")
                SB.Append("Values('" & Category)
                SB.Append("', '" & Title)
                SB.Append("', '" & Summary)
                SB.Append("', '" & PictureSaveToPath)
                SB.Append("', '" & DocumentSaveToPath)
                SB.Append("', '" & PowerPointSaveToPath)
                SB.Append("', '" & BeginDate)
                SB.Append("', '" & EndDate)
                SB.Append("', '" & EmailAlert)
                SB.Append("')")
            Else
                SB.Append("Update tblNewsFeed SET Category ='" & Category)
                SB.Append("', Title='" & Title)
                SB.Append("', Summary='" & Summary)
                SB.Append("', PicturePath='" & PictureSaveToPath)
                SB.Append("', DocumentPath='" & DocumentSaveToPath)
                SB.Append("', PowerPointPath='" & PowerPointSaveToPath)
                SB.Append("', BeginDate='" & BeginDate)
                SB.Append("', EndDate='" & EndDate)
                SB.Append("', EmailAlert='" & EmailAlert)
                SB.Append("'  Where NewsFeedID=" & NewsFeedID)
            End If


            cmd.CommandType = CommandType.Text
            cmd.CommandText = SB.ToString
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()
            cmd.Connection.Close()
            cmd.Dispose()

            gvNewsFeed.EditIndex = -1
            LoadgrdNewsFeed()
            SetGridviewList()

            If EmailAlert = 1 Then
                EmailAlertSend = SharedFunctions.SendEmailAlert(Category, Title)
            End If

        Catch ex As Exception
            LogPageError("Row Updating", ex.Message)
        End Try
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        '     Save_GridView()
        LoadgrdNewsFeed()

        'Create new row
        Dim dr As DataRow = dtNews.NewRow()
        dr("NewsFeedID") = 0
        dr("Category") = "0"
        dr("Title") = String.Empty
        dr("Summary") = String.Empty
        dr("PicturePath") = String.Empty
        dr("DocumentPath") = String.Empty
        dr("PowerPointPath") = String.Empty
        dr("BeginDate") = Now().ToString("MM/dd/yyyy")
        dr("EndDate") = Now().AddMonths(6).ToString("MM/dd/yyyy")

        'Add row to dataset
        dtNews.Rows.Add(dr)

        gvNewsFeed.EditIndex = dtNews.Rows.Count - 1
        SetGridviewList()
    End Sub



    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("MaintainNewsFeed.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub


End Class