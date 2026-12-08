
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Net
Imports System.Web.UI.WebControls

Public Class RunsUpload
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Or Session("SecRole") = "User" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = False Then
            ViewState("SortDirection") = "DESC"
            lbRunsError.Text = ""
            lbRunsSuccess.Text = ""
            tbTotalRuns.Text = ""
            tbComments.Text = ""
            lbDownloadError.Text = ""

            LoadEPCRType()

        End If

        LoadgrdFileUploadLog()
        LoadgrdFileProcessLog()

    End Sub

    Protected Sub LoadEPCRType()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtList As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spGetEPCRList"
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtList)

            ddlEPCRType.DataSource = dtList
            ddlEPCRType.DataValueField = "ID"
            ddlEPCRType.DataTextField = "Desc"
            ddlEPCRType.DataBind()
        Catch ex As Exception
            LogPageError("LoadEPCRList", ex.Message, 0)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click

        Dim FileList As HttpFileCollection = Request.Files
        Dim PostedFile As HttpPostedFile
        Dim SaveToPath As String = ConfigurationManager.AppSettings.Item("upload.file.path") & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyNumber")) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\RunFiles\"
        Dim ProcessedPath As String = ConfigurationManager.AppSettings.Item("upload.file.path") & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyNumber")) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\RunFiles\Processed\"

        'added 1/14/20 - internal data server path
        Dim StoragePath As String = ConfigurationManager.AppSettings.Item("data.file.path") & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyNumber")) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\RunFiles\"
        Dim ProcessedStoragePath As String = ConfigurationManager.AppSettings.Item("data.file.path") & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyNumber")) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\RunFiles\Processed\"


        Dim FileName As String = "", SaveFileName As String = "", UserEmail As String
        Dim FileTypeID As Integer = 24 

        'Clear messages
        lbRunsError.Text = ""
        lbRunsSuccess.Text = ""
        lbDownloadError.Text = ""

        'Process each file uploaded
        For Each PostedFile In btnFileSelect.PostedFiles

            'Make sure there is a file selected
            If PostedFile.FileName <> String.Empty Then

                'Verify that directory is created
                Directory.CreateDirectory(SaveToPath)


                'Get file and save file
                Try
                    FileName = Path.GetFileName(PostedFile.FileName)
                    SaveFileName = Replace(FileName, " ", "_") & "_" & Date.Now.Year.ToString & "_" & IIf(Len(Date.Now.Month.ToString) = 1, "0" & Date.Now.Month.ToString, Date.Now.Month.ToString) & "_" & IIf(Len(Date.Now.Day.ToString) = 1, "0" & Date.Now.Day.ToString, Date.Now.Day.ToString) & "_" & IIf(Len(Date.Now.Hour.ToString) = 1, "0" & Date.Now.Hour.ToString, Date.Now.Hour.ToString) & "_" & IIf(Len(Date.Now.Minute.ToString) = 1, "0" & Date.Now.Minute.ToString, Date.Now.Minute.ToString) & "_" & IIf(Len(Date.Now.Second.ToString) = 1, "0" & Date.Now.Second.ToString, Date.Now.Second.ToString) & "." & SharedFunctions.GetExtension(FileName)
                    PostedFile.SaveAs(SaveToPath & SaveFileName)
                Catch ex As Exception
                    Dim ErrMsg As New StringBuilder
                    ErrMsg.Append("An error occurred during a runs file upload")
                    ErrMsg.Append("<BR>Company Name: " & Session("CurrentCompanyName"))
                    ErrMsg.Append("<BR>Company Number: " & Session("CurrentCompanyNumber"))
                    ErrMsg.Append("<BR>Uploaded By: " & Session("UserName"))
                    ErrMsg.Append("<BR>File Name: " & FileName)
                    ErrMsg.Append("<BR>File Type: " & ddlTypeList.SelectedValue)
                    ErrMsg.Append("<BR>EPCR Type: " & ddlEPCRType.SelectedValue)
                    ErrMsg.Append("<BR>Upload Date: " & Now().ToShortDateString)
                    ErrMsg.Append("<BR>Browser: " & Request.Browser.Type.ToString() & "-" & Request.Browser.Version.ToString())
                    ErrMsg.Append("<BR>Platform: " & Request.Browser.Platform.ToString())
                    LogPageError("Save Runs File", ex.Message, 1)
                    SharedFunctions.SendEMail(System.Configuration.ConfigurationManager.AppSettings("exception.report.email.list"), "Run File Upload Error", ErrMsg.ToString + "<BR>Error: " + ex.Message)
                End Try

                'Record file upload information to databasse FileLoad table
                Dim cmd As New SqlCommand()
                Dim sql As New StringBuilder

                Try
                    sql.Append("Insert into tblFileUpload(CompanyID,UploadedFileName,OriginalFileName,UploadedFilePath,ProcessedFilePath,MimeType,FileSize,")
                    sql.Append("UploadedBy,DateAdded,CompanyName,CompanyNumber,FileTypeID,TotalRuns,Comment,EPCRType,IsSync,SyncDate,SyncFolderPath,IsWebRemoval,WebRemovedDate)  ")
                    sql.Append("Values(" & Session("CurrentCompanyID"))         'CompanyID
                    sql.Append(",'" & SaveFileName.Replace("'", "''"))          'UploadedFileName
                    sql.Append("','" & FileName.Replace("'", "''"))             'OriginalFileName
                    sql.Append("','" & SaveToPath & SaveFileName.Replace("'", "''"))    'UploadedFilePath
                    sql.Append("','" & ProcessedPath & SaveFileName.Replace("'", "''")) 'ProcessedFilePath
                    sql.Append("','" & PostedFile.ContentType)                  'MimeType
                    sql.Append("','" & CStr(PostedFile.ContentLength))          'FileSize
                    sql.Append("','" & Session("UserName"))                     'UploadedBy
                    sql.Append("','" & Now())                                   'DateAdded
                    sql.Append("','" & Session("CurrentCompanyName"))           'CompanyName
                    sql.Append("','" & Session("CurrentCompanyNumber"))         'CompanyNumber
                    sql.Append("',24")                                          'FileTypeID - Runs Upload
                    sql.Append("," & tbTotalRuns.Text.Trim)                     'TotalRuns
                    If String.IsNullOrEmpty(tbComments.Text.Trim) = True Then   'Comment
                        sql.Append(",NULL")
                    Else
                        sql.Append(",'" & tbComments.Text.Replace("'", "''") & "'")     'Replace quote for SQL query
                    End If
                    sql.Append(",'" & ddlEPCRType.SelectedValue & "' ")       'EPCR Type

                    sql.Append(",'0' ")                                       'IsSync
                    sql.Append(",NULL ")                                      'SyncDate
                    sql.Append(",'" & StoragePath & SaveFileName.Replace("'", "''") & "' ")                     'SyncFolderPath
                    sql.Append(",'0' ")                                       'IsWebRemoval
                    sql.Append(",NULL ")                                      'WebRemovedDate
                    sql.Append(")")

                    cmd.CommandType = CommandType.Text
                    cmd.CommandText = sql.ToString()
                    cmd.Connection = SharedFunctions.GetDbConnection()
                    cmd.Connection.Open()
                    cmd.ExecuteNonQuery()
                    cmd.Connection.Close()
                    cmd.Dispose()
                Catch ex As Exception
                    LogPageError("tblFileUpload Insert", ex.Message, 2)
                End Try


                'Sent Medicount email notification
                Dim Notify As New StringBuilder
                Notify.Append("A runs file has been successfully uploaded to Medicount.")
                Notify.Append("<BR>File Type: " & ddlTypeList.SelectedValue)
                Notify.Append("<BR>EPCR Type: " & ddlEPCRType.SelectedValue)
                Notify.Append("<BR>Company Name: " & Session("CurrentCompanyName"))
                Notify.Append("<BR>Uploaded By: " & Session("UserName"))
                Notify.Append("<BR>File Name: " & FileName)
                Notify.Append("<BR>Upload Date: " & Now().ToShortDateString)
                'Notify.Append("<BR>Upload File Path: <a href='" & SaveToPath & SaveFileName & "'>" & SaveToPath & SaveFileName & "</a>")
                'Notify.Append("<BR>Processed File Path (not available until moved to Processed folder):<BR><a href='" & ProcessedPath & SaveFileName & "'>" & ProcessedPath & SaveFileName & "</a>")

                Notify.Append("<BR>Upload File Path: <a href='" & StoragePath & SaveFileName & "'>" & StoragePath & SaveFileName & "</a>")
                Notify.Append("<BR>Processed File Path (not available until moved to Processed folder):<BR><a href='" & ProcessedStoragePath & SaveFileName & "'>" & ProcessedStoragePath & SaveFileName & "</a>")

                Notify.Append("<BR>Total Runs: " & tbTotalRuns.Text)
                Notify.Append("<BR>Comments: " & tbComments.Text)
                Try
                    SharedFunctions.SendEMail(ConfigurationManager.AppSettings("fileupload.notification.email"), "A Runs File Has Been Uploaded to Medicount by " & Session("CurrentCompanyName").ToString, Notify.ToString)
                Catch ex As Exception
                    LogPageError("Send Notification Email", ex.Message, 3)
                    SharedFunctions.SendEMail(ConfigurationManager.AppSettings("exception.report.email.list"), "Run File Upload Notification Email Error", Notify.ToString + "<BR>Error: " + ex.Message)
                End Try


                'Send Conf Email to uploader and designated company user
                Dim CompanyNotificationEmail As String = SharedFunctions.GetCompanyNotificationEmail(FileTypeID)
                Dim SB As New StringBuilder
                If IsNothing(Session("Email")) Then
                    UserEmail = ""
                Else
                    UserEmail = Session("Email")
                End If

                SB.Append("A runs file has been successfully uploaded to Medicount.")
                SB.Append("<BR>Company Name: " & Session("CurrentCompanyName"))
                SB.Append("<BR>Uploaded By: " & Session("UserName"))
                SB.Append("<BR>File Name: " & FileName)
                SB.Append("<BR>Upload Date: " & Now().ToShortDateString)
                Try
                    If InStr(UserEmail, "@") Then 'If user has a valid email address then send confirmation
                        SharedFunctions.SendEMail(UserEmail, "Successful Medicount File Upload", SB.ToString)
                    End If
                    If (CompanyNotificationEmail <> "") Then 'If there is a company notification email address then send confirmation
                        SharedFunctions.SendEMail(CompanyNotificationEmail, "A File Has Been Successful Uploaded to Medicount by " & Session("LoginName").ToString, SB.ToString)
                    End If
                Catch ex As Exception
                    LogPageError("Send Uploader Notification", ex.Message, 4)
                    SharedFunctions.SendEMail(ConfigurationManager.AppSettings("exception.report.email.list"), "Run File Upload Client Notification Email Error", SB.ToString + "<BR>Error: " + ex.Message)
                End Try

            End If
        Next

        lbRunsSuccess.Text = "File upload completed"
        ddlTypeList.SelectedIndex = 0
        ddlEPCRType.SelectedIndex = 0
        tbTotalRuns.Text = ""
        tbComments.Text = ""

        LoadgrdFileUploadLog()

    End Sub

    Protected Sub LoadgrdFileUploadLog()

        Dim FolderPath As String = ConfigurationManager.AppSettings.Item("upload.file.path") & SharedFunctions.OnlyAlphaNumericChars((Session("CurrentCompanyNumber"))) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\"
        'Dim Folder As String
        Dim ds As New DataSet
        Dim dtFile As New Data.DataTable()
        'Dim di As DirectoryInfo
        Dim dr As DataRow
        'Dim fi As FileInfo()
        Dim TotalRuns As Integer = 0, FileTypeID As Integer = 0
        Dim Sql As String
        Dim adapter As New SqlDataAdapter
        Dim dateAddedParsed As DateTime


        'Create datatable of files to display to user
        dtFile.Columns.Add("OriginalFileName")
        dtFile.Columns.Add("FileLoc")
        dtFile.Columns.Add("DateAdded")
        dtFile.Columns.Add("SortDate")



        'Query to find file upload details from tblFileUpload
        Sql = "Select F.UploadedFileName, F.OriginalFileName, F.FileTypeID, F.DateAdded, FT.FileTypeName,F.UploadedFilePath " &
              "From tblFileUpload F Left Join tblUploadFileTypes FT on F.FileTypeID = FT.FileTypeID " &
              "Where FT.IsAdminFileType = 0 AND F.FileTypeID = 24 AND F.CompanyID=" & Session("CurrentCompanyID") &
              " and DateAdded > getdate()-60 Order By F.DateAdded desc"

        'AND F.DateAdded between CAST('" & BeginDate & "' As Datetime) AND CAST('" & EndDate & "' As Datetime) "

        adapter.SelectCommand = New SqlCommand(Sql, SharedFunctions.GetDbConnection)
        adapter.Fill(ds)

        'Check if there are log files
        If ds.Tables(0).Rows.Count > 0 Then

            'fetching data from dataset in disconnected mode
            For i = 0 To ds.Tables(0).Rows.Count - 1

                dr = dtFile.NewRow()
                dr("OriginalFileName") = ds.Tables(0).Rows(i).Item("OriginalFileName")
                dr("FileLoc") = ds.Tables(0).Rows(i).Item("UploadedFilePath")

                dateAddedParsed = DateTime.Parse(ds.Tables(0).Rows(i).Item(3).ToString())
                dr("DateAdded") = dateAddedParsed.ToString("MM/dd/yyyy") '.ToString("d")

                'dr("FileTypeName") = ds.Tables(0).Rows(i).Item(4)

                dtFile.Rows.Add(dr)

            Next


        End If



        'Get run files in upload folder
        'Folder = "RunFiles\"
        'di = New DirectoryInfo(FolderPath + Folder)
        'fi = di.GetFiles()
        'For Each f As FileInfo In fi
        '    If (f.Name.Contains("~") = False And f.Extension.Contains("db") = False) Then
        '        Create New DataTable row for run file
        'dr = dtFile.NewRow()
        '        dr("FileName") = f.Name
        '        dr("FileLoc") = f.FullName
        '        dr("DateAdded") = f.LastWriteTime.ToString("d")
        '        dr("SortDate") = f.LastWriteTime.ToString("yyyyMMdd")

        '        Add Row to datatable
        'dtFile.Rows.Add(dr)
        'End If
        '' Next

        gvSendHistory.DataSource = dtFile
        gvSendHistory.DataBind()

        adapter.Dispose()
        ds.Dispose()
        dtFile.Dispose()

    End Sub

    Protected Sub gvSendHistory_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvSendHistory.PageIndexChanging
        gvSendHistory.PageIndex = e.NewPageIndex
        gvSendHistory.DataBind()
    End Sub



    Protected Sub LoadgrdFileProcessLog()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtProcessedList As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spEPCRFileProcessHistory"
            cmd.Parameters.Add("@CompanyID", SqlDbType.Int).Value = CInt(Session("CurrentCompanyID"))
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtProcessedList)

            If dtProcessedList.Rows.Count > 0 Then
                If dtProcessedList.Rows(0).Item("SoftwareName").ToString() <> String.Empty Then
                    lbEPCRVendor.Text = dtProcessedList.Rows(0).Item("SoftwareName").ToString()
                Else
                    lbEPCRVendor.Text = "Unknown"
                End If
                If dtProcessedList.Rows(0).Item("FileDeliveryTimeDescription").ToString() <> String.Empty Then
                    lbFileFrequency.Text = dtProcessedList.Rows(0).Item("FileDeliveryTimeDescription").ToString()
                Else
                    lbFileFrequency.Text = "Unknown"
                End If
            End If

            gvProcessingHistory.DataSource = dtProcessedList
            gvProcessingHistory.DataBind()

        Catch ex As Exception
            LogPageError("LoadgrdFileProcessLog", ex.Message, 0)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Protected Sub Download_Command(sender As Object, e As CommandEventArgs)

        Try
            Dim file As System.IO.FileInfo = New System.IO.FileInfo(e.CommandArgument.ToString())

            If file.Exists Then
                Response.Clear()
                Context.Response.ContentType = "application/octet-stream"
                Response.AddHeader("content-length", file.Length.ToString())
                Response.AddHeader("content-disposition", "attachment;filename=" & file.Name.Replace(",", ""))
                Response.WriteFile(file.FullName)
                HttpContext.Current.Response.Flush()                        'Sends all currently buffered output to the client.
                HttpContext.Current.Response.SuppressContent = True         'Gets or sets a value indicating whether to send HTTP content to the client.
                HttpContext.Current.ApplicationInstance.CompleteRequest()   'Causes ASP.NET to bypass all 
            Else
                lbDownloadError.Text = file.Name.Replace(",", "") & " - File not available for download."
            End If

        Catch ex As Exception
            LogPageError("Download Command", ex.Message, 5)
        End Try

    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String, ErrorLine As Integer)
        SharedFunctions.LogError("RunsUpload.aspx - " & Location, ErrorMessage)
        If ErrorLine = 1 Then
            lbRunsError.Text = "An error occurred during the upload of file to Medicount. Please try again later. Medicount support personnel have been notified of the issue."
        ElseIf ErrorLine = 2 Then
            lbRunsError.Text = "An error occurred during the logging of the upload. The file was successfully uploaded to Medicount. Medicount support personnel have been notified of the issue."
        ElseIf ErrorLine = 3 Then
            lbRunsError.Text = "An error occurred during the notification of Medicount staff of the upload. The file was successfully uploaded to Medicount. Medicount support personnel have been notified of the issue."
        ElseIf ErrorLine = 4 Then
            lbRunsError.Text = "An error occurred during the notification of Client staff of the upload. The file was successfully uploaded to Medicount. Medicount support personnel have been notified of the issue."
        ElseIf ErrorLine = 5 Then
            lbDownloadError.Text = "An error occurred during the download of the file. Medicount support personnel have been notified of the issue."
        Else
            lbRunsError.Text = "An error occurred during page setup. Please try again later. Medicount support personnel have been notified of the issue."
        End If
        'Response.Redirect("~/Error.aspx")
    End Sub

End Class