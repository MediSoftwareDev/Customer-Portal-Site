
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Net
Imports System.Web.UI.WebControls

Public Class Home
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Page.IsPostBack = False Then
            lbFormDownloadError.Text = ""
        End If

        LoadAlerts()
        LoadNews()
        LoadCertification()
        LoadFormsLibrary()
        LoadWebinarsLibrary()
        LoadReferenceLibrary()
        LoadSignatureLibrary()


    End Sub

    Protected Sub LoadAlerts()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtAlerts As New DataTable

        Sql = "Select NewsFeedID, Category, Title, Summary, Case When PicturePath = '' then '~/images/Bulletin_small.png' else PicturePath end As PicturePath, " &
            "DocumentPath, PowerPointPath, BeginDate, EndDate from tblNewsFeed " &
            "where category='Alert' and " &
            "BeginDate <= DATEADD(DAY, 0, DATEDIFF(DAY, 0, CURRENT_TIMESTAMP)) and EndDate >= DATEADD(DAY, 1, DATEDIFF(DAY, 0, CURRENT_TIMESTAMP)) " &
            "Order by begindate desc"

        ' The following only works in SQL 2012 because of the 2012-specific Format function.
        ' "begindate <= Format(GetDate(),'MM/dd/yyyy') and endDate >= Format(GetDate(),'MM/dd/yyyy 11:59:59')"

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtAlerts)

            rptrAlerts.DataSource = dtAlerts
            rptrAlerts.DataBind()
        Catch ex As Exception
            LogPageError("LoadAlerts", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Protected Sub LoadNews()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtNews As New DataTable

        Sql = "Select NewsFeedID, Category, Title, Summary, Case When PicturePath = '' then '~/images/Bulletin_small.png' else PicturePath end As PicturePath, " &
            "DocumentPath, PowerPointPath, BeginDate, EndDate from tblNewsFeed " &
            "where category='News' and " &
            "BeginDate <= DATEADD(DAY, 0, DATEDIFF(DAY, 0, CURRENT_TIMESTAMP)) and EndDate >= DATEADD(DAY, 1, DATEDIFF(DAY, 0, CURRENT_TIMESTAMP))" &
            "Order by begindate desc"

        ' The following only works in SQL 2012 because of the 2012-specific Format function.
        ' "begindate <= Format(GetDate(),'MM/dd/yyyy') and endDate >= Format(GetDate(),'MM/dd/yyyy 11:59:59')"

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtNews)

            rptrNews.DataSource = dtNews
            rptrNews.DataBind()
        Catch ex As Exception
            LogPageError("LoadNews", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Protected Sub LoadCertification()

        Dim FolderPath As String = ConfigurationManager.AppSettings.Item("upload.content.path") & "ZZ-MedicountFiles\"
        Dim dtFile As New Data.DataTable()
        Dim di As DirectoryInfo
        Dim dr As DataRow
        Dim fi As FileInfo()
        Dim Folder As String

        dtFile.Columns.Add("FileName")
        dtFile.Columns.Add("FileLoc")

        Try
            ' Get run files in upload folder
            Folder = "Certification\"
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

            grdCertification.DataSource = dtFile
            grdCertification.DataBind()

            dtFile.Dispose()
        Catch ex As Exception
            LogPageError("LoadCertificationLibrary", ex.Message)
        End Try

    End Sub

    Protected Sub LoadFormsLibrary()

        Dim FolderPath As String = ConfigurationManager.AppSettings.Item("upload.content.path") & "ZZ-MedicountFiles\"
        Dim dtFile As New Data.DataTable()
        Dim di As DirectoryInfo
        Dim dr As DataRow
        Dim fi As FileInfo()
        Dim Folder As String

        dtFile.Columns.Add("FileName")
        dtFile.Columns.Add("FileLoc")

        Try
            ' Get run files in upload folder
            Folder = "FormsLibrary\"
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

            grdFormsLibrary.DataSource = dtFile
            grdFormsLibrary.DataBind()

            dtFile.Dispose()
        Catch ex As Exception
            LogPageError("LoadFormsLibrary", ex.Message)
        End Try

    End Sub


    Protected Sub LoadWebinarsLibrary()

        Dim FolderPath As String = ConfigurationManager.AppSettings.Item("upload.content.path") & "ZZ-MedicountFiles\"
        Dim dtFile As New Data.DataTable()
        Dim di As DirectoryInfo
        Dim dr As DataRow
        Dim fi As FileInfo()
        Dim Folder As String

        dtFile.Columns.Add("FileName")
        dtFile.Columns.Add("FileLoc")

        Try
            ' Get run files in upload folder
            Folder = "WebinarsLibrary\"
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

            grdWebinarsLibrary.DataSource = dtFile
            grdWebinarsLibrary.DataBind()

            dtFile.Dispose()
        Catch ex As Exception
            LogPageError("LoadWebinarsLibrary", ex.Message)
        End Try

    End Sub

    Protected Sub LoadReferenceLibrary()

        Dim FolderPath As String = ConfigurationManager.AppSettings.Item("upload.content.path") & "ZZ-MedicountFiles\"
        Dim dtFile As New Data.DataTable()
        Dim di As DirectoryInfo
        Dim dr As DataRow
        Dim fi As FileInfo()
        Dim Folder As String

        dtFile.Columns.Add("FileName")
        dtFile.Columns.Add("FileLoc")

        Try
            ' Get run files in upload folder
            Folder = "ReferenceLibrary\"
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

            grdReferenceLibrary.DataSource = dtFile
            grdReferenceLibrary.DataBind()

            dtFile.Dispose()
        Catch ex As Exception
            LogPageError("LoadReferenceLibrary", ex.Message)
        End Try

    End Sub

    Protected Sub LoadSignatureLibrary()

        Dim FolderPath As String = ConfigurationManager.AppSettings.Item("upload.content.path") & "ZZ-MedicountFiles\"
        Dim dtFile As New Data.DataTable()
        Dim di As DirectoryInfo
        Dim dr As DataRow
        Dim fi As FileInfo()
        Dim Folder As String

        dtFile.Columns.Add("FileName")
        dtFile.Columns.Add("FileLoc")

        Try
            ' Get run files in upload folder
            Folder = "SignatureLibrary\"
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

            grdSignatureLibrary.DataSource = dtFile
            grdSignatureLibrary.DataBind()

            dtFile.Dispose()
        Catch ex As Exception
            LogPageError("LoadSignatureLibrary", ex.Message)
        End Try

    End Sub

    Protected Sub rptrAlerts_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs)

        If (e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem) Then

            'Set default picture link of picture path is not set
            Dim imglnk As System.Web.UI.WebControls.Image = CType(e.Item.FindControl("imgPicture"), Image)
            If DirectCast(e.Item.DataItem, DataRowView)("PicturePath").ToString() = String.Empty Then
                imglnk.ImageUrl = "~/images/Bulletin_small.png.png"
            Else
                imglnk.ImageUrl = DirectCast(e.Item.DataItem, DataRowView)("PicturePath").ToString() '.Replace("\\EMSINTEL01\UploadedFiles\ZZ-MedicountFiles\NewsFeedPictures\", "~/NewsPictures/").Replace("\\MEDI-WEB01\content\ZZ-MedicountFiles\NewsFeedPictures\", "~/NewsPictures/")

                If (imglnk.ImageUrl.Contains("EMSINTEL01")) Then
                    imglnk.ImageUrl = imglnk.ImageUrl.Replace("\\EMSINTEL01\UploadedFiles\ZZ-MedicountFiles\NewsFeedPictures\", "~/NewsPictures/")
                ElseIf (imglnk.ImageUrl.Contains("\\MEDI-WEB01\UploadedFiles\Sandbox\")) Then
                    imglnk.ImageUrl = imglnk.ImageUrl.Replace("\\MEDI-WEB01\UploadedFiles\Sandbox\ZZ-MedicountFiles\NewsFeedPictures\", "~/NewsPictures/")
                ElseIf (imglnk.ImageUrl.Contains("\\MEDI-WEB01\UploadedFiles\")) Then
                    imglnk.ImageUrl = imglnk.ImageUrl.Replace("\\MEDI-WEB01\UploadedFiles\ZZ-MedicountFiles\NewsFeedPictures\", "~/NewsPictures/")
                End If

                'imglnk.ImageUrl = DirectCast(e.Item.DataItem, DataRowView)("PicturePath").ToString.Replace("\\EMSINTEL01\UploadedFiles\ZZ-MedicountFiles\NewsFeedPictures\", "\\MEDI-WEB01\Content\ZZ-MedicountFiles\NewsFeedPictures\")
                'imglnk.ImageUrl = DirectCast(e.Item.DataItem, DataRowView)("PicturePath").ToString.Replace("\\EMSINTEL01\UploadedFiles\ZZ-MedicountFiles\NewsFeedPictures\", "~/content/ZZ-MedicountFiles/NewsFeedPictures/")
            End If


            'Change the server name if it has EMSINTEL01 url
            Dim docPath As System.Web.UI.WebControls.LinkButton = CType(e.Item.FindControl("btnDocument"), LinkButton)
            docPath.CommandArgument = DirectCast(e.Item.DataItem, DataRowView)("DocumentPath").ToString.Replace("\\EMSINTEL01\UploadedFiles\ZZ-MedicountFiles\NewsFeedDocuments\", "\\MEDI-WEB01\UploadedFiles\ZZ-MedicountFiles\NewsFeedDocuments\")
            'docPath.CommandArgument = DirectCast(e.Item.DataItem, DataRowView)("DocumentPath").ToString.Replace("\\EMSINTEL01\UploadedFiles\ZZ-MedicountFiles\NewsFeedDocuments\", "C:\inetpub\web\CustomerPortal\content\ZZ-MedicountFiles\NewsFeedDocuments\")

            'docPath.CommandArgument = DirectCast(e.Item.DataItem, DataRowView)("DocumentPath").ToString.Replace("EMSINTEL01", "10.39.0.11")
            'Response.Write(docPath.CommandArgument + " -- ")
            'Response.Write("docPath=" + DirectCast(e.Item.DataItem, DataRowView)("DocumentPath").ToString.Replace("EMSINTEL01", "10.39.0.11"))


            'Hide Read More >> link if no document set
            Dim lnkBtn As LinkButton = CType(e.Item.FindControl("btnDocument"), LinkButton)

            If DirectCast(e.Item.DataItem, DataRowView)("DocumentPath").ToString() = String.Empty Then
                lnkBtn.Visible = False
            Else
                lnkBtn.Visible = True
            End If

            Dim pptPath As System.Web.UI.WebControls.LinkButton = CType(e.Item.FindControl("btnppt"), LinkButton)
            pptPath.CommandArgument = DirectCast(e.Item.DataItem, DataRowView)("PowerPointPath")

            'Hide Read More >> link if no document set
            Dim lnkpptBtn As LinkButton = CType(e.Item.FindControl("btnppt"), LinkButton)

            If DirectCast(e.Item.DataItem, DataRowView)("PowerPointPath").ToString() = String.Empty Then
                lnkpptBtn.Visible = False
            Else
                lnkpptBtn.Visible = True
            End If

        End If
    End Sub

    Protected Sub rptrNews_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs)

        If (e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem) Then

            'Set default picture link of picture path is not set
            Dim imglnk As System.Web.UI.WebControls.Image = CType(e.Item.FindControl("imgPicture"), Image)
            If DirectCast(e.Item.DataItem, DataRowView)("PicturePath").ToString() = String.Empty Then
                imglnk.ImageUrl = "~/images/Bulletin_small.png.png"
            Else
                imglnk.ImageUrl = DirectCast(e.Item.DataItem, DataRowView)("PicturePath").ToString() '.Replace("\\EMSINTEL01\UploadedFiles\ZZ-MedicountFiles\NewsFeedPictures\", "~/NewsPictures/").Replace("\\MEDI-WEB01\content\ZZ-MedicountFiles\NewsFeedPictures\", "~/NewsPictures/")

                If (imglnk.ImageUrl.Contains("EMSINTEL01")) Then
                    imglnk.ImageUrl = imglnk.ImageUrl.Replace("\\EMSINTEL01\UploadedFiles\ZZ-MedicountFiles\NewsFeedPictures\", "~/NewsPictures/")
                ElseIf (imglnk.ImageUrl.Contains("\\MEDI-WEB01\UploadedFiles\Sandbox\")) Then
                    imglnk.ImageUrl = imglnk.ImageUrl.Replace("\\MEDI-WEB01\UploadedFiles\Sandbox\ZZ-MedicountFiles\NewsFeedPictures\", "~/NewsPictures/")
                ElseIf (imglnk.ImageUrl.Contains("\\MEDI-WEB01\UploadedFiles\")) Then
                    imglnk.ImageUrl = imglnk.ImageUrl.Replace("\\MEDI-WEB01\UploadedFiles\ZZ-MedicountFiles\NewsFeedPictures\", "~/NewsPictures/")

                End If

                'imglnk.ImageUrl = DirectCast(e.Item.DataItem, DataRowView)("PicturePath").ToString.Replace("\\EMSINTEL01\UploadedFiles\ZZ-MedicountFiles\NewsFeedPictures\", "~/images/NewsFeedPictures/")
                'imglnk.ImageUrl = DirectCast(e.Item.DataItem, DataRowView)("PicturePath").ToString.Replace("\\EMSINTEL01\UploadedFiles\ZZ-MedicountFiles\NewsFeedPictures\", "~/content/ZZ-MedicountFiles/NewsFeedPictures/")
                End If


                'Change the server name if it has EMSINTEL01 url
                Dim docPath As System.Web.UI.WebControls.LinkButton = CType(e.Item.FindControl("btnDocument"), LinkButton)
                docPath.CommandArgument = DirectCast(e.Item.DataItem, DataRowView)("DocumentPath").ToString.Replace("\\EMSINTEL01\UploadedFiles\ZZ-MedicountFiles\NewsFeedDocuments\", "\\MEDI-WEB01\Content\ZZ-MedicountFiles\NewsFeedDocuments\")

                'Response.Write(docPath.CommandArgument)


                'Hide Read More >> link if no document set
                Dim lnkBtn As LinkButton = CType(e.Item.FindControl("btnDocument"), LinkButton)
            If DirectCast(e.Item.DataItem, DataRowView)("DocumentPath").ToString() = String.Empty Then
                lnkBtn.Visible = False
            Else
                lnkBtn.Visible = True
            End If

            Dim pptPath As System.Web.UI.WebControls.LinkButton = CType(e.Item.FindControl("btnppt"), LinkButton)
            pptPath.CommandArgument = DirectCast(e.Item.DataItem, DataRowView)("PowerPointPath")

            'Hide Read More >> link if no document set
            Dim lnkpptBtn As LinkButton = CType(e.Item.FindControl("btnppt"), LinkButton)

            If DirectCast(e.Item.DataItem, DataRowView)("PowerPointPath").ToString() = String.Empty Then
                lnkpptBtn.Visible = False
            Else
                lnkpptBtn.Visible = True
            End If
        End If
    End Sub

    Protected Sub Download_Command(sender As Object, e As CommandEventArgs)

        Try
            Dim file As System.IO.FileInfo = New System.IO.FileInfo(e.CommandArgument.ToString())

            If file.Exists Then
                Response.Clear()
                Context.Response.ContentType = "application/octet-stream"
                Response.AddHeader("content-length", file.Length.ToString())
                Response.AddHeader("content-disposition", "attachment;filename=" & file.Name.Replace(",", ""))
                'Response.WriteFile(file.FullName)
                'HttpContext.Current.Response.Flush()                        'Sends all currently buffered output to the client.
                'HttpContext.Current.Response.SuppressContent = True         'Gets or sets a value indicating whether to send HTTP content to the client.
                'HttpContext.Current.ApplicationInstance.CompleteRequest()   'Causes ASP.NET to bypass all 

                Const bufferSize As Integer = 1024 * 16
                Dim buffer(bufferSize - 1) As Byte

                Using fs As New FileStream(file.FullName, FileMode.Open, FileAccess.Read)
                    Dim bytesRead As Integer
                    Do
                        bytesRead = fs.Read(buffer, 0, buffer.Length)
                        If bytesRead <= 0 Then Exit Do

                        Response.OutputStream.Write(buffer, 0, bytesRead)
                        Response.Flush()
                    Loop
                End Using

                Response.End()

            Else
                lbFormDownloadError.Text = "File not available for download."
            End If

        Catch ex As Exception
            LogPageError("Download Command", ex.Message)
        End Try

    End Sub



    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("Home.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class