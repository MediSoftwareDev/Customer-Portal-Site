
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Net
Imports System.Web.UI.WebControls

Public Class Reports
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Or Session("SecRole") = "User" Then

            'Allow Access
            If Session("CurrentCompanyNumber") = "48" Then
                lnkPatientSafetyPadSearch.Visible = True
            Else
                lnkPatientSafetyPadSearch.Visible = False
            End If

        Else
                Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = False Then
            lbDownloadError.Text = ""
        End If

        If Session("SecRole") <> "User" Then
            'Set titles for file location
            lbAudit.ToolTip = "Files from \\EMSIntel01\Uploads\UploadFiles\ZZ-MedicountFiles\Audit_Compliance folder."
        End If

        LoadGridAudit()
        LoadGridService()
        LoadGridW9Form()

    End Sub

    Protected Sub LoadGridAudit()

        Dim FolderPath As String = ConfigurationManager.AppSettings.Item("upload.content.path") & "ZZ-MedicountFiles\"
        Dim dtFile As New Data.DataTable()
        Dim di As DirectoryInfo
        Dim dr As DataRow
        ''Dim fdr() As DataRow
        Dim fi As FileInfo()
        Dim Folder As String

        dtFile.Columns.Add("FileName")
        dtFile.Columns.Add("FileLoc")

        ' Get run files in upload folder
        Folder = "Client_Insurance\"
        di = New DirectoryInfo(FolderPath + Folder)
        fi = di.GetFiles()

        For Each f As FileInfo In fi
            If (f.Name.Contains("~") = False And f.Extension.Contains("db") = False) Then

                'Create new datatable row for run file
                dr = dtFile.NewRow()
                dr("FileName") = f.Name
                dr("FileLoc") = f.FullName
                dtFile.Rows.Add(dr)
            End If
        Next

        grdAudit.DataSource = dtFile
        grdAudit.DataBind()

        dtFile.Dispose()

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

    Protected Sub LoadGridService()

        Dim FolderPath As String = ConfigurationManager.AppSettings.Item("upload.content.path") & "ZZ-MedicountFiles\"
        Dim dtFile As New Data.DataTable()
        Dim di As DirectoryInfo
        Dim dr As DataRow
        ''Dim fdr() As DataRow
        Dim fi As FileInfo()
        Dim Folder As String

        dtFile.Columns.Add("FileName")
        dtFile.Columns.Add("FileLoc")

        ' Get run files in upload folder
        Folder = "Service_Organization\"
        di = New DirectoryInfo(FolderPath + Folder)
        fi = di.GetFiles()

        For Each f As FileInfo In fi
            If (f.Name.Contains("~") = False And f.Extension.Contains("db") = False) Then

                'Create new datatable row for run file
                dr = dtFile.NewRow()
                dr("FileName") = f.Name
                dr("FileLoc") = f.FullName
                dtFile.Rows.Add(dr)
            End If
        Next

        grdService.DataSource = dtFile
        grdService.DataBind()

        dtFile.Dispose()

    End Sub

    Protected Sub LoadGridW9Form()

        Dim FolderPath As String = ConfigurationManager.AppSettings.Item("upload.content.path") & "ZZ-MedicountFiles\"
        Dim dtFile As New Data.DataTable()
        Dim di As DirectoryInfo
        Dim dr As DataRow
        ''Dim fdr() As DataRow
        Dim fi As FileInfo()
        Dim Folder As String

        dtFile.Columns.Add("FileName")
        dtFile.Columns.Add("FileLoc")

        ' Get run files in upload folder
        Folder = "W9Form\"
        di = New DirectoryInfo(FolderPath + Folder)
        fi = di.GetFiles()

        For Each f As FileInfo In fi
            If (f.Name.Contains("~") = False And f.Extension.Contains("db") = False) Then

                'Create new datatable row for run file
                dr = dtFile.NewRow()
                dr("FileName") = f.Name
                dr("FileLoc") = f.FullName
                dtFile.Rows.Add(dr)
            End If
        Next

        grdW9Form.DataSource = dtFile
        grdW9Form.DataBind()

        dtFile.Dispose()

    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("Reports.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class