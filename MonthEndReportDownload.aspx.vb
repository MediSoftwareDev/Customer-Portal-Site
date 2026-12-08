
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Net
Imports System.Web.UI.WebControls
Imports System.Net.Mail

Public Class MonthEndReportDownload
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Page.IsPostBack = False Then
            lbDownloadError.Text = ""
            tbMailMsg.Text = ""
            lbMailError.Text = ""
            lbMailSuccess.Text = ""
        End If

        LoadgrdFileLog()

    End Sub

    Protected Sub LoadgrdFileLog()

        Dim FolderPath As String = ConfigurationManager.AppSettings.Item("upload.file.path") & SharedFunctions.OnlyAlphaNumericChars((Session("CurrentCompanyNumber"))) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\Download\MonthEndReports\"
        Dim ds As New DataSet
        Dim dtFile As New Data.DataTable()
        Dim di As DirectoryInfo
        Dim dr As DataRow
        Dim fi As FileInfo()
        Dim FileTypeID As Integer = 0


        'Create datatable of files to display to user
        dtFile.Columns.Add("OriginalFileName")
        dtFile.Columns.Add("FileLoc")
        dtFile.Columns.Add("DateUploaded")
        dtFile.Columns.Add("SortDate")

        Try
            ' Get run files in upload folder
            di = New DirectoryInfo(FolderPath)
            fi = di.GetFiles()
            For Each f As FileInfo In fi
                If (f.Name.Contains("~") = False And f.Extension.Contains("db") = False) Then

                    'Create new datatable row for reports
                    dr = dtFile.NewRow()
                    dr("OriginalFileName") = f.Name
                    dr("FileLoc") = f.FullName
                    dr("DateUploaded") = f.LastWriteTime.ToString("d")
                    dr("SortDate") = f.LastWriteTime.ToString("yyyyMMdd")

                    'Add row to datatable
                    dtFile.Rows.Add(dr)
                End If
            Next

            Dim dataView As New DataView(dtFile)
            dataView.Sort = "SortDate DESC, OriginalFileName"
            gvReports.DataSource = dataView
            gvReports.DataBind()
        Catch ex As Exception
            LogPageError("LoadgrdFileLog", ex.Message)
        Finally
            dtFile.Dispose()
        End Try

    End Sub

    Protected Sub gvReports_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvReports.PageIndexChanging
        gvReports.PageIndex = e.NewPageIndex
        gvReports.DataBind()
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
                lbDownloadError.Text = "File not available for download."
            End If

        Catch ex As Exception
            LogPageError("Download Command", ex.Message)
        End Try

    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Dim SaveToPath As String = ConfigurationManager.AppSettings.Item("upload.file.path") & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyNumber")) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\MonthEndReportIssues\"
        Dim UploadedFiles As String = "", FileName As String = ""
        Dim AttachFiles(5) As System.Net.Mail.Attachment
        Dim counter As Int16 = 0


        'Process each file uploaded and save files
        For Each PostedFile In btnFileSelect.PostedFiles

            'Make sure there is a file selected
            If PostedFile.FileName <> String.Empty Then

                'Verify that directory is created
                Directory.CreateDirectory(SaveToPath)

                Try
                    FileName = Path.GetFileName(PostedFile.FileName)
                    UploadedFiles = FileName & " " & UploadedFiles
                    PostedFile.SaveAs(SaveToPath & FileName)
                    AttachFiles(counter) = New System.Net.Mail.Attachment(SaveToPath & FileName)
                Catch ex As Exception
                    Dim ErrMsg As New StringBuilder
                    ErrMsg.Append("An error occurred during a report question file upload")
                    ErrMsg.Append("<BR>Company Name: " & Session("CurrentCompanyName"))
                    ErrMsg.Append("<BR>Company Number: " & Session("CurrentCompanyNumber"))
                    ErrMsg.Append("<BR>Uploaded By: " & Session("UserName"))
                    ErrMsg.Append("<BR>File Name: " & FileName)
                    ErrMsg.Append("<BR>Upload Date: " & Now().ToShortDateString)
                    ErrMsg.Append("<BR>Browser: " & Request.Browser.Type.ToString() & "-" & Request.Browser.Version.ToString())
                    ErrMsg.Append("<BR>Platform: " & Request.Browser.Platform.ToString())

                    SharedFunctions.SendEMail(System.Configuration.ConfigurationManager.AppSettings("exception.report.email.list"), "File Upload Error", ErrMsg.ToString + "<BR>Error: " + ex.Message)
                    LogPageError("Save Upload File", ex.Message)
                End Try
                counter = counter + 1
                If counter > 4 Then
                    Exit For  'Exit For loop if more files than array can hold
                End If

            End If
        Next


        'Send email with question to Medicount
        Dim SB As New StringBuilder
        SB.Append("A question regarding month end reports has been submitted by:<br>")
        SB.Append("<br>User Name: " & Session("UserName"))
        SB.Append("<br>Email Address: " & Session("Email"))
        SB.Append("<br>Company: " & Session("CurrentCompanyName"))
        SB.Append("<br>Request Date: " & Now().ToShortDateString)
        SB.Append("<br>Message: " & tbMailMsg.Text)
        SB.Append("<br>File Upload Location: " & SaveToPath)
        SB.Append("<br>Sent Files: " & UploadedFiles)
        SB.Append("<br>Please delete files from file upload location when request completed.")

        Try
            SharedFunctions.SendEMail(System.Configuration.ConfigurationManager.AppSettings("monthend.question.email"), "Customer Portal Month End Report Question", SB.ToString, AttachFiles)
        Catch ex As Exception
            LogPageError("Month end report question mail", ex.Message)
            SharedFunctions.SendEMail(System.Configuration.ConfigurationManager.AppSettings("exception.report.email.list"), "Error File Upload", ex.Message)
        End Try

        lbMailSuccess.Text = "Your question has been sent to Medicount."
        tbMailMsg.Text = ""
        LoadgrdFileLog()

    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("MonthEndReportDownload.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class