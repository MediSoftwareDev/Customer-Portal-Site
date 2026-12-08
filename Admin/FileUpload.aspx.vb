Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Net
Imports System.Web.UI.WebControls

Public Class FileUploadAdmin
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Or Session("SecRole") = "User" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        litCompany.Text = Session("CurrentCompanyName")

        If Page.IsPostBack = False Then
            ViewState("SortDirection") = "DESC"
            lbUploadError.Text = ""
            lbUploadSuccess.Text = ""
            tbComments.Text = ""
            lbDownloadError.Text = ""

            tbBeginDate.Text = DateAdd(DateInterval.Day, -60, Now()).ToString("MM/dd/yyyy")
            tbEndDate.Text = Now().ToString("MM/dd/yyyy")

            PopulateFileTypeDropdown()
        End If

        LoadgrdFileLog()

    End Sub

    Protected Sub PopulateFileTypeDropdown()

        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtList As New DataTable
        Dim counter As Integer

        Try
            ' Clear out any existing items
            ddlTypeList.Items.Clear()

            'Get list of file types
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "SELECT FileTypeID, FileTypeName FROM tblUploadFileTypes WHERE IsAdminFileType = 1 AND Active=1 ORDER BY CASE WHEN FileTypeID = '25' THEN '1' WHEN FileTypeID = '26' THEN '2' WHEN FileTypeID = '27' THEN '3' WHEN FileTypeID = '30' THEN '4' WHEN FileTypeID = '28' THEN '5' WHEN FileTypeID = '31' THEN '6' ELSE FileTypeName END ASC"


            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtList)

            'Add items to drop down list
            If dtList.Rows.Count > 0 Then
                ddlTypeList.Items.Add(New ListItem("Select File Type", "0"))

                ' Loop through all the records returned in the data set
                For counter = 0 To dtList.Rows.Count - 1
                    ddlTypeList.Items.Add(New ListItem(dtList.Rows(counter).Item(1), dtList.Rows(counter).Item(0)))
                Next
            End If

        Catch ex As Exception
            LogPageError("File Type List Create", ex.Message, 0)
            Throw ex
        Finally
            adapter.Dispose()
            dtList.Dispose()
        End Try

    End Sub

    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click

        If (Not Page.IsValid) Then

            Return

        Else

            Dim FileList As HttpFileCollection = Request.Files
            Dim PostedFile As HttpPostedFile

            Dim Folder As String = GetFolder(ddlTypeList.SelectedValue)

            Dim SaveToPath As String = ConfigurationManager.AppSettings.Item("upload.file.path") & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyNumber")) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\Download\" & Folder & "\"
            Dim ProcessedPath As String = SaveToPath

            ''Dim ProcessedPath As String = ConfigurationManager.AppSettings.Item("upload.file.path") & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyNumber")) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\Download\"

            'added 08/29/2021 - internal data server path
            Dim StoragePath As String = ConfigurationManager.AppSettings.Item("data.file.path") & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyNumber")) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\Download\" & Folder & "\"

            Dim FileTypeID As Integer = ddlTypeList.SelectedValue
            Dim FileName As String = ""
            Dim SaveFileName As String = "", UserEmail As String, UploadedFiles As String = ""

            'Clear messages
            lbUploadError.Text = ""
            lbUploadSuccess.Text = ""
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
                        UploadedFiles = FileName & " " & UploadedFiles
                        SaveFileName = Replace(FileName, " ", "_") & "_" & Date.Now.Year.ToString & "_" & IIf(Len(Date.Now.Month.ToString) = 1, "0" & Date.Now.Month.ToString, Date.Now.Month.ToString) & "_" & IIf(Len(Date.Now.Day.ToString) = 1, "0" & Date.Now.Day.ToString, Date.Now.Day.ToString) & "_" & IIf(Len(Date.Now.Hour.ToString) = 1, "0" & Date.Now.Hour.ToString, Date.Now.Hour.ToString) & "_" & IIf(Len(Date.Now.Minute.ToString) = 1, "0" & Date.Now.Minute.ToString, Date.Now.Minute.ToString) & "_" & IIf(Len(Date.Now.Second.ToString) = 1, "0" & Date.Now.Second.ToString, Date.Now.Second.ToString) & "." & SharedFunctions.GetExtension(FileName)
                        PostedFile.SaveAs(SaveToPath & SaveFileName)
                    Catch ex As Exception
                        Dim ErrMsg As New StringBuilder
                        ErrMsg.Append("An error occurred during a file upload")
                        ErrMsg.Append("<BR>Company Name: " & Session("CurrentCompanyName"))
                        ErrMsg.Append("<BR>Company Number: " & Session("CurrentCompanyNumber"))
                        ErrMsg.Append("<BR>Uploaded By: " & Session("UserName"))
                        ErrMsg.Append("<BR>File Name: " & FileName)
                        ErrMsg.Append("<BR>Upload Date: " & Now().ToShortDateString)
                        ErrMsg.Append("<BR>Browser: " & Request.Browser.Type.ToString() & "-" & Request.Browser.Version.ToString())
                        ErrMsg.Append("<BR>Platform: " & Request.Browser.Platform.ToString())
                        LogPageError("Save Upload File", ex.Message, 1)
                        SharedFunctions.SendEMail(System.Configuration.ConfigurationManager.AppSettings("exception.report.email.list"), "File Upload Error", ErrMsg.ToString + "<BR>Error: " + ex.Message)
                    End Try

                    'Record file upload information to databasse FileLoad table
                    Dim cmd As New SqlCommand()
                    Dim sql As New StringBuilder

                    Try
                        sql.Append("Insert into tblFileUploadAdmin(CompanyID,UploadedFileName,OriginalFileName,UploadedFilePath,ProcessedFilePath,MimeType,FileSize,")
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
                        sql.Append("'," & ddlTypeList.SelectedValue)                'FileTypeID
                        sql.Append(",NULL")                                         'TotalRuns
                        If String.IsNullOrEmpty(tbComments.Text.Trim) = True Then   'Comment
                            sql.Append(",NULL")
                        Else
                            sql.Append(",'" & tbComments.Text.Replace("'", "''") & "'")     'Replace quote for SQL query
                        End If
                        sql.Append(",NULL")                                         'EPCR Type

                        sql.Append(",'0' ")                                       'IsSync
                        sql.Append(",NULL ")                                      'SyncDate
                        sql.Append(",'" & StoragePath & SaveFileName.Replace("'", "''") & "' ")   'SyncFolderPath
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
                        LogPageError("tblFileUploadAdmin Insert", ex.Message, 2)
                    End Try
                End If
            Next


            'Sent Medicount email notification
            Dim NotificationEmail As String = SharedFunctions.GetMedicountNotificationEmail(FileTypeID)
            Dim Completed As New StringBuilder

            Completed.Append("A file or files have been successfully uploaded to Medicount.")
            Completed.Append("<BR>Company Name: " & Session("CurrentCompanyName"))
            Completed.Append("<BR>Uploaded By: " & Session("UserName"))
            Completed.Append("<BR>Uploaded Files: " & UploadedFiles)
            Completed.Append("<BR>Upload Date: " & Now().ToShortDateString)
            Completed.Append("<BR>Uploaded File Path: <a href='" & SaveToPath & "'>" & SaveToPath & "</a>")
            ''Completed.Append("<BR>Completed Folder (not available until moved to Completed folder): " & ProcessedPath)
            Completed.Append("<BR>Comments: " & tbComments.Text)
            Try
                ''SharedFunctions.SendEMail(NotificationEmail, "A File Has Been Uploaded to Medicount by " & Session("CurrentCompanyName").ToString, Completed.ToString)
            Catch ex As Exception
                LogPageError("Send Notification Email #2", ex.Message, 3)
                SharedFunctions.SendEMail(ConfigurationManager.AppSettings("exception.report.email.list"), "Run File Upload Completed Notification Email Error", Completed.ToString + "<BR>Error: " + ex.Message)
            End Try


            'Send Conf Email to uploader and designated company user
            Dim CompanyNotificationEmail As String = SharedFunctions.GetCompanyNotificationEmail(FileTypeID)
            Dim SB As New StringBuilder
            If IsNothing(Session("Email")) Then
                UserEmail = ""
            Else
                UserEmail = Session("Email")
            End If

            SB.Append("A file or files have been successfully uploaded to the 'Get Files' section of the Medicount Customer Portal for " & Session("CurrentCompanyName") & ".")
            SB.Append("<BR>Uploaded By: " & Session("UserName"))
            SB.Append("<BR>Uploaded Files: " & UploadedFiles)
            SB.Append("<BR>Upload Date: " & Now().ToShortDateString)
            SB.Append("<BR>Visit the Medicount Customer Portal to view the files at: <a href=""http://customerportal.medicount.com/FileDownload.aspx"">http://customerportal.medicount.com/FileDownload.aspx</a>")
            Try
                '''DO NOT SEND NOTIFICATION TO MEDICOUNTN ADMIN PER KATHY.  1/15/19
                'If InStr(UserEmail, "@") Then 'If user has a valid email address then send confirmation
                'SharedFunctions.SendEMail(UserEmail, "Successful Medicount File Upload", SB.ToString)
                'End If
                If (CompanyNotificationEmail <> "") Then 'If there is a company notification email address then send confirmation
                    SharedFunctions.SendEMail(CompanyNotificationEmail, "A File Has Been Successfully Uploaded to Medicount by " & Session("LoginName").ToString, SB.ToString)
                Else
                    lbUploadError.Text = "There is no designated company contact email on file to be notified of this file type. <b><a href=""/Admin/MaintainCompanyStaffNotificate.aspx"" target=""_blank"">Add a company contact</a></b>"
                End If
            Catch ex As Exception
                LogPageError("Send Uploader Notification", ex.Message, 4)
                SharedFunctions.SendEMail(ConfigurationManager.AppSettings("exception.report.email.list"), "Run File Upload Client Notification Email Error", SB.ToString + "<BR>Error: " + ex.Message)
            End Try

            lbUploadSuccess.Text = "File upload complete"
            ''ddlTypeList.SelectedIndex = 0
            tbComments.Text = ""

            LoadgrdFileLog()
        End If

    End Sub

    Protected Sub LoadgrdFileLog()

        Dim FolderPath As String = ConfigurationManager.AppSettings.Item("upload.file.path") & SharedFunctions.OnlyAlphaNumericChars((Session("CurrentCompanyNumber"))) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\"
        Dim ds As New DataSet
        Dim dtFile As New Data.DataTable()
        Dim di As DirectoryInfo
        Dim dr As DataRow
        Dim fdr() As DataRow
        Dim fi As FileInfo()
        Dim FileTypeID As Integer = Integer.Parse(ddlTypeList.SelectedValue)
        Dim adapter As New SqlDataAdapter
        Dim Sql As String, BeginDate As String, EndDate As String, Folder As String

        Try

            If tbBeginDate.Text = "" Then
                BeginDate = DateAdd(DateInterval.Day, -60, Now()).ToString("MM/dd/yyyy")
                EndDate = Now().ToString("MM/dd/yyyy")
            Else
                'Pull dates from text boxes
                BeginDate = tbBeginDate.Text
                EndDate = tbEndDate.Text & " 23:23:59"
            End If



            'Query to find file upload details from tblFileUploadAdmin
            Sql = "Select F.UploadedFileName, F.OriginalFileName, F.FileTypeID, FT.FileTypeName " &
                  "From tblFileUploadAdmin F Left Join tblUploadFileTypes FT on F.FileTypeID = FT.FileTypeID " &
                  "Where FT.IsAdminFileType = 1 AND F.FileTypeID = '" & FileTypeID & "' And F.CompanyID =" & Session("CurrentCompanyID") & " AND F.DateAdded between CAST('" & BeginDate & "' As Datetime) AND CAST('" & EndDate & "' As Datetime) "

            adapter.SelectCommand = New SqlCommand(Sql, SharedFunctions.GetDbConnection)
            adapter.Fill(ds)

            'Create datatable of files to display to user
            dtFile.Columns.Add("OriginalFileName")
            dtFile.Columns.Add("FileLoc")
            dtFile.Columns.Add("DateAdded")
            dtFile.Columns.Add("FileTypeName")
            dtFile.Columns.Add("SortDate")

            Folder = "Download\" & GetFolder(FileTypeID)


            ' Get files selected folder
            di = New DirectoryInfo(FolderPath + Folder)

            If Not Directory.Exists(FolderPath + Folder) Then
                Directory.CreateDirectory(FolderPath + Folder)
            End If

            fi = di.GetFiles()
            For Each f As FileInfo In fi
                If (f.Name.Contains("~") = False And f.Extension.Contains("db") = False) Then
                    If (DateTime.Compare(f.LastWriteTime, CDate(BeginDate)) >= 0 And DateTime.Compare(f.LastWriteTime, CDate(EndDate)) < 0) Then  'Filter for selected time period

                        'Create new datatable row for run file
                        dr = dtFile.NewRow()
                        dr("OriginalFileName") = f.Name
                        dr("FileLoc") = f.FullName
                        dr("DateAdded") = f.LastWriteTime.ToString("d")
                        dr("SortDate") = f.LastWriteTime.ToString("yyyyMMdd")

                        'Check if there are log files
                        If ds.Tables(0).Rows.Count > 0 Then

                            'Get record for file into a datarow
                            fdr = ds.Tables(0).Select("UploadedFileName='" & f.Name.Replace("'", "''") & "' ")

                            'Set file type from record and overwrite original files name
                            If fdr.Length > 0 Then
                                dr("FileTypeName") = fdr(0).Item("FileTypeName").ToString()
                                dr("OriginalFileName") = fdr(0).Item("OriginalFileName").ToString()
                                'Add row to datatable
                                dtFile.Rows.Add(dr)
                            Else
                                dr("FileTypeName") = ""
                            End If

                        End If

                    End If
                End If
            Next


            Dim dataView As New DataView(dtFile)
            dataView.Sort = "SortDate " & ViewState("SortDirection") & ", OriginalFileName"
            gvHistory.DataSource = dataView
            gvHistory.DataBind()
        Catch ex As Exception
            LogPageError("LoadgrdFileLog", ex.Message, 0)
        Finally
            adapter.Dispose()
            ds.Dispose()
            dtFile.Dispose()
        End Try

    End Sub

    Protected Sub gvHistory_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvHistory.PageIndexChanging
        gvHistory.PageIndex = e.NewPageIndex
        gvHistory.DataBind()
    End Sub

    Protected Sub gvHistory_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvHistory.Sorting
        Dim SortDirection As String
        SortDirection = ViewState("SortDirection")
        If SortDirection = "DESC" Then
            ViewState("SortDirection") = "ASC"
        Else
            ViewState("SortDirection") = "DESC"
        End If
        LoadgrdFileLog()
    End Sub

    Protected Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        If DateTime.Compare(CDate(tbBeginDate.Text), CDate(tbEndDate.Text)) > 0 Then
            lbUploadError.Text = "Start date must be before End date."
            Return
        End If
        Call LoadgrdFileLog()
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
        SharedFunctions.LogError("FileUpload.aspx - " & Location, ErrorMessage)

        If ErrorLine = 1 Then
            lbUploadError.Text = "An error occurred during the upload of file to Medicount. Please try again later. Medicount support personnel have been notified of the issue."
        ElseIf ErrorLine = 2 Then
            lbUploadError.Text = "An error occurred during the logging of the upload. The file was successfully uploaded to Medicount. Medicount support personnel have been notified of the issue."
        ElseIf ErrorLine = 3 Then
            lbUploadError.Text = "An error occurred during the notification of Medicount staff of the upload. The file was successfully uploaded to Medicount. Medicount support personnel have been notified of the issue."
        ElseIf ErrorLine = 4 Then
            lbUploadError.Text = "An error occurred during the notification of Client staff of the upload. The file was successfully uploaded to Medicount. Medicount support personnel have been notified of the issue."
        ElseIf ErrorLine = 5 Then
            lbDownloadError.Text = "An error occurred during the download of the file. Medicount support personnel have been notified of the issue."
        Else
            lbUploadError.Text = "An error occurred during page setup. Medicount support personnel have been notified of the issue."
        End If
        'Response.Redirect("~/Error.aspx")
    End Sub
    Protected Sub cvCustom_CompanyContactValidate(sender As Object, e As ServerValidateEventArgs)
        Try
            Dim CompanyNotificationEmail As String = SharedFunctions.GetCompanyNotificationEmail(ddlTypeList.SelectedValue)

            If (CompanyNotificationEmail = "") Then
                e.IsValid = False
            Else
                e.IsValid = True
            End If

        Catch ex As Exception

        End Try
    End Sub
    Protected Function GetFolder(ByVal FileTypeID As Integer) As String
        Dim strReturn As String = "OtherFiles"
        ' Handle first letter.
        Select Case FileTypeID
            Case 25
                strReturn = "CreditDetails"
            Case 26, 27, 28, 30, 31 ''Payment Reports ''Missing Information Requests EMS ''Requested Documents EMS ''Missing INformation Requests Finance ''Requested Documents Finance
                strReturn = "Reports"
            Case 29
                strReturn = "MonthEndReports"
            Case Else
                strReturn = "OtherFiles"
        End Select
        Return strReturn
    End Function

End Class