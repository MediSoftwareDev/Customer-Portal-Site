
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Net
Imports System.Web.UI.WebControls

Public Class FileDownload
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Or Session("SecRole") = "User" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = False Then
            ViewState("SortDirection") = "DESC"
            lbCreditDetailDownloadError.Text = ""
            lbOtherFilesDownloadError.Text = ""
        End If



        If Session("SecRole") <> "User" Then
            'Set titles for file location
            lbDailyCreditDetails.ToolTip = "Files from \\EMSIntel01\Uploads\UploadFiles\<company folder>\Download\CreditDetails folder."
            lblPaymentReports.ToolTip = "Files from \\EMSIntel01\Uploads\UploadFiles\<company folder>\Download\Reports folder."
            lbOtherFiles.ToolTip = "Files from \\EMSIntel01\Uploads\UploadFiles\<company folder>\Download\OtherFiles folder."
        End If

        Load_grdReports(25, grdCreditDetail)
        Load_grdReports(26, grdPaymentReports)
        Load_grdReports(27, grdMissingInfoEMS)
        Load_grdReports(28, grdRequestedDocsEMS)
        Load_grdReports(30, grdMissingInfoFinance)
        Load_grdReports(31, grdRequestedDocsFinance)
        Load_grdReports(29, grdMonthEndReports)
        Load_grdReports(32, grdPatientSignature)
        Load_grdReports(17, grdOther)
        Load_grdReportsLegacy()

    End Sub

    Protected Sub Load_grdReports(ByVal FileTypeID As Integer, ByVal GridViewName As GridView)

        Dim masterDropDown As DropDownList = CType(Master.FindControl("ddlCompanyList"), DropDownList)
        Dim FolderPath As String
        Dim CurrentCompanyNumber As String
        Dim CurrentCompanyName As String
        Dim CurrentCompanyID As String = Session("CurrentCompanyID")

        If (masterDropDown.SelectedItem IsNot Nothing) Then

            CurrentCompanyName = Trim(SplitArray(masterDropDown.SelectedItem.Text, "-")(0).ToString())
            CurrentCompanyNumber = Trim(SplitArray(masterDropDown.SelectedItem.Text, "-")(1).ToString())
            CurrentCompanyID = masterDropDown.SelectedValue.ToString()

            'FolderPath = ConfigurationManager.AppSettings.Item("upload.file.path") & SharedFunctions.OnlyAlphaNumericChars((CurrentCompanyNumber)) & "-" & SharedFunctions.OnlyAlphaNumericChars(CurrentCompanyName) & "\"
            FolderPath = ConfigurationManager.AppSettings.Item("upload.file.path") & SharedFunctions.OnlyAlphaNumericChars((Session("CurrentCompanyNumber"))) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\"

        Else

            FolderPath = ConfigurationManager.AppSettings.Item("upload.file.path") & SharedFunctions.OnlyAlphaNumericChars((Session("CurrentCompanyNumber"))) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\"
        End If

        Dim ds As New DataSet
        Dim dtFile As New Data.DataTable()
        Dim di As DirectoryInfo
        Dim dr As DataRow
        Dim fdr() As DataRow
        Dim fi As FileInfo()
        Dim adapter As New SqlDataAdapter
        Dim Sql As String, BeginDate As String, EndDate As String, Folder As String

        Dim dtStr As String, FileName As String
        Dim posStr As Integer
        Dim dpDate As Date

        Try


            BeginDate = DateAdd(DateInterval.Day, -60, Now()).ToString("MM/dd/yyyy")
            EndDate = Now().ToString("MM/dd/yyyy") & " 23:23:59"


            'Query to find file upload details from tblFileUploadAdmin
            Sql = "Select F.UploadedFileName, F.OriginalFileName, F.FileTypeID, FT.FileTypeName " &
                  "From tblFileUploadAdmin F Left Join tblUploadFileTypes FT on F.FileTypeID = FT.FileTypeID " &
                  "Where FT.IsAdminFileType = 1 AND F.FileTypeID = '" & FileTypeID & "' And F.CompanyID =" & CurrentCompanyID & " AND F.DateAdded between CAST('" & BeginDate & "' As Datetime) AND CAST('" & EndDate & "' As Datetime)"

            adapter.SelectCommand = New SqlCommand(Sql, SharedFunctions.GetDbConnection)
            adapter.Fill(ds)

            'Create datatable of files to display to user
            dtFile.Columns.Add("OriginalFileName")
            dtFile.Columns.Add("FileLoc")
            If (FileTypeID = 25) Then '' for Credit Reports only
                dtFile.Columns.Add("DepositDate")
            End If
            dtFile.Columns.Add("DateUploaded")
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

                        ''Special condition for Credit Reports --Require a Deposit Date display in results.
                        'Parse desposit date out of filename and provide for user sorting.
                        'Date may be 2 or 4 digits
                        FileName = Left(f.Name, 10)
                        FileName = Replace(FileName, ".", "-")  'Found cases where "." used in date
                        FileName = Replace(FileName, "--", "-")  'Found cases where "--" used in date
                        posStr = InStr(8, FileName, " ")  'Look for space after date
                        If posStr = 0 Then  'Not found
                            posStr = InStr(8, FileName, "-") 'Look for "-"
                        End If
                        If posStr = 0 Then  'Still not found
                            posStr = 11  'Assume date is 10 characters
                        End If
                        dtStr = Left(FileName, posStr - 1)
                        If IsDate(dtStr) = True Then 'Test if date is valid format for conversion
                            dpDate = CDate(dtStr)
                        Else
                            dpDate = Now()
                        End If



                        'Create new datatable row for run file
                        dr = dtFile.NewRow()
                        dr("OriginalFileName") = f.Name
                        dr("FileLoc") = f.FullName
                        If (FileTypeID = 25) Then ''for Credit Reports only
                            dr("DepositDate") = dpDate.ToString("MM/dd/yyyy")
                        End If
                        dr("DateUploaded") = f.LastWriteTime.ToString("d")
                        dr("SortDate") = f.LastWriteTime.ToString("yyyyMMdd")

                        'Check if there are log files
                        If ds.Tables(0).Rows.Count > 0 Then ''And FileTypeID <> 25 For now, bypass database for CreditReports and MonthEndReports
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

                        Else

                            Try
                                ''Need to account for already existing files prior to admin upload 2018 update.
                                ''Place them in the "Other" selection if not expressly a Credit Report or Month End Report
                                If (Folder <> "Download\Reports") Then

                                    'dr = dtFile.NewRow()
                                    ''Special condition for Credit Reports --Require a Deposit Date display in results.
                                    'Parse desposit date out of filename and provide for user sorting.
                                    'Date may be 2 or 4 digits
                                    FileName = Left(f.Name, 10)
                                    FileName = Replace(FileName, ".", "-")  'Found cases where "." used in date
                                    FileName = Replace(FileName, "--", "-")  'Found cases where "--" used in date
                                    posStr = InStr(8, FileName, " ")  'Look for space after date
                                    If posStr = 0 Then  'Not found
                                        posStr = InStr(8, FileName, "-") 'Look for "-"
                                    End If
                                    If posStr = 0 Then  'Still not found
                                        posStr = 11  'Assume date is 10 characters
                                    End If
                                    dtStr = Left(FileName, posStr - 1)
                                    If IsDate(dtStr) = True Then 'Test if date is valid format for conversion
                                        dpDate = CDate(dtStr)
                                    Else
                                        dpDate = Now()
                                    End If

                                    dr("OriginalFileName") = f.Name
                                    dr("FileLoc") = f.FullName
                                    If (FileTypeID = 25) Then ''for Credit Reports only
                                        dr("DepositDate") = dpDate.ToString("MM/dd/yyyy")
                                    End If
                                    dr("DateUploaded") = f.LastWriteTime.ToString("d")
                                    dr("SortDate") = dpDate.ToString("yyyyMMdd")
                                    dtFile.Rows.Add(dr)

                                End If

                            Catch ex As Exception
                                LogPageError("Load_grdReports - Transitioned Files", ex.Message)
                            End Try

                        End If
                    End If
                End If
            Next


            Dim dataView As New DataView(dtFile)
            If (FileTypeID = 25) Then ''for Credit Reports only
                dataView.Sort = "SortDate " & ViewState("SortDirection") & ", OriginalFileName"  ''dataView.Sort = "DepositDate " & ViewState("SortDirection") & ", OriginalFileName"  
            Else
                dataView.Sort = "DateUploaded " & ViewState("SortDirection") & ", OriginalFileName" ''dataView.Sort = "DateUploaded " & ViewState("SortDirection") & ", OriginalFileName"
            End If
            GridViewName.DataSource = dataView
            GridViewName.DataBind()
        Catch ex As Exception
            LogPageError("Load_grdReports", ex.Message)
        Finally
            adapter.Dispose()
            ds.Dispose()
            dtFile.Dispose()
        End Try

    End Sub

    Protected Sub grdCreditDetail_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles grdCreditDetail.PageIndexChanging
        grdCreditDetail.PageIndex = e.NewPageIndex
        grdCreditDetail.DataBind()
    End Sub

    Protected Sub grdCreditDetail_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles grdCreditDetail.Sorting
        Dim SortDirection As String
        SortDirection = ViewState("SortDirection")
        If SortDirection = "DESC" Then
            ViewState("SortDirection") = "ASC"
        Else
            ViewState("SortDirection") = "DESC"
        End If
        Load_grdReports(25, grdCreditDetail)
    End Sub

    Protected Sub grdPaymentReports_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles grdPaymentReports.PageIndexChanging
        grdPaymentReports.PageIndex = e.NewPageIndex
        grdPaymentReports.DataBind()
    End Sub

    Protected Sub grdPaymentReports_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles grdPaymentReports.Sorting
        Dim SortDirection As String
        SortDirection = ViewState("SortDirection")
        If SortDirection = "DESC" Then
            ViewState("SortDirection") = "ASC"
        Else
            ViewState("SortDirection") = "DESC"
        End If
        Load_grdReports(26, grdPaymentReports)
    End Sub

    Protected Sub grdMissingInfoEMS_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles grdMissingInfoEMS.PageIndexChanging
        grdMissingInfoEMS.PageIndex = e.NewPageIndex
        grdMissingInfoEMS.DataBind()
    End Sub

    Protected Sub grdMissingInfoEMS_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles grdMissingInfoEMS.Sorting
        Dim SortDirection As String
        SortDirection = ViewState("SortDirection")
        If SortDirection = "DESC" Then
            ViewState("SortDirection") = "ASC"
        Else
            ViewState("SortDirection") = "DESC"
        End If
        Load_grdReports(27, grdMissingInfoEMS)
    End Sub

    Protected Sub grdMissingInfoFinance_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles grdMissingInfoFinance.PageIndexChanging
        grdMissingInfoFinance.PageIndex = e.NewPageIndex
        grdMissingInfoFinance.DataBind()
    End Sub

    Protected Sub grdMissingInfoFinance_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles grdMissingInfoFinance.Sorting
        Dim SortDirection As String
        SortDirection = ViewState("SortDirection")
        If SortDirection = "DESC" Then
            ViewState("SortDirection") = "ASC"
        Else
            ViewState("SortDirection") = "DESC"
        End If
        Load_grdReports(30, grdMissingInfoFinance)
    End Sub

    Protected Sub grdRequestedDocsEMS_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles grdRequestedDocsEMS.PageIndexChanging
        grdRequestedDocsEMS.PageIndex = e.NewPageIndex
        grdRequestedDocsEMS.DataBind()
    End Sub

    Protected Sub grdRequestedDocsEMS_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles grdRequestedDocsEMS.Sorting
        Dim SortDirection As String
        SortDirection = ViewState("SortDirection")
        If SortDirection = "DESC" Then
            ViewState("SortDirection") = "ASC"
        Else
            ViewState("SortDirection") = "DESC"
        End If
        Load_grdReports(28, grdRequestedDocsEMS)
    End Sub

    Protected Sub grdRequestedDocsFinance_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles grdRequestedDocsFinance.PageIndexChanging
        grdRequestedDocsFinance.PageIndex = e.NewPageIndex
        grdRequestedDocsFinance.DataBind()
    End Sub

    Protected Sub grdRequestedDocsFinance_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles grdRequestedDocsFinance.Sorting
        Dim SortDirection As String
        SortDirection = ViewState("SortDirection")
        If SortDirection = "DESC" Then
            ViewState("SortDirection") = "ASC"
        Else
            ViewState("SortDirection") = "DESC"
        End If
        Load_grdReports(31, grdRequestedDocsFinance)
    End Sub
    Protected Sub grdMonthEndReports_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles grdMonthEndReports.PageIndexChanging
        grdMonthEndReports.PageIndex = e.NewPageIndex
        grdMonthEndReports.DataBind()
    End Sub

    Protected Sub grdMonthEndReports_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles grdMonthEndReports.Sorting
        Dim SortDirection As String
        SortDirection = ViewState("SortDirection")
        If SortDirection = "DESC" Then
            ViewState("SortDirection") = "ASC"
        Else
            ViewState("SortDirection") = "DESC"
        End If
        Load_grdReports(29, grdMonthEndReports)
    End Sub

    Protected Sub Load_grdOther()

        Dim FolderPath As String = ConfigurationManager.AppSettings.Item("upload.file.path") & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyNumber")) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\Download\OtherFiles\"
        Dim dtOther As New Data.DataTable()

        dtOther.Columns.Add("OriginalFileName")
        dtOther.Columns.Add("FileLoc")
        dtOther.Columns.Add("DateUploaded")
        dtOther.Columns.Add("SortDate")

        Try
            Dim di As New DirectoryInfo(FolderPath)
            Dim fi As FileInfo() = di.GetFiles()
            For Each f As FileInfo In fi
                If (f.Name.Contains("~") = False And f.Extension.Contains("db") = False) Then
                    Dim dr As DataRow = dtOther.NewRow()
                    dr("OriginalFileName") = f.Name
                    dr("FileLoc") = f.FullName
                    dr("DateUploaded") = f.LastWriteTime.ToString("d")
                    dr("SortDate") = f.LastWriteTime.ToString("yyyyMMdd")
                    dtOther.Rows.Add(dr)
                End If
            Next

            Dim dataView As New DataView(dtOther)
            dataView.Sort = "SortDate DESC, OriginalFileName"

            grdOther.DataSource = dataView
            grdOther.DataBind()
        Catch ex As Exception
            LogPageError("Load_grdOther", ex.Message)
        Finally
            dtOther.Dispose()
        End Try

    End Sub
    Protected Sub grdOther_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles grdOther.PageIndexChanging
        grdOther.PageIndex = e.NewPageIndex
        grdOther.DataBind()
    End Sub

    Protected Sub grdOther_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles grdOther.Sorting
        Dim SortDirection As String
        SortDirection = ViewState("SortDirection")
        If SortDirection = "DESC" Then
            ViewState("SortDirection") = "ASC"
        Else
            ViewState("SortDirection") = "DESC"
        End If
        Load_grdReports(17, grdOther)
    End Sub

    Protected Sub Load_grdReportsLegacy()

        lbReports.Visible = False
        grdReports.Visible = False

        Dim EndDate As String = "03/10/19"
        Dim oDate As DateTime = Convert.ToDateTime(EndDate)

        If (DateTime.Now <= oDate) Then

            Dim FolderPath As String = ConfigurationManager.AppSettings.Item("upload.file.path") & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyNumber")) & "-" & SharedFunctions.OnlyAlphaNumericChars(Session("CurrentCompanyName")) & "\Download\Reports\"
            Dim dtReports As New Data.DataTable()

            dtReports.Columns.Add("OriginalFileName")
            dtReports.Columns.Add("FileLoc")
            dtReports.Columns.Add("DateUploaded")
            dtReports.Columns.Add("SortDate")


            Try

                Dim di As New DirectoryInfo(FolderPath)
                Dim fi As FileInfo() = di.GetFiles()

                For Each f As FileInfo In fi
                    If (f.Name.Contains("~") = False And f.Extension.Contains("db") = False) Then
                        Dim dr As DataRow = dtReports.NewRow()
                        dr("OriginalFileName") = f.Name
                        dr("FileLoc") = f.FullName
                        dr("DateUploaded") = f.LastWriteTime.ToString("d")
                        dr("SortDate") = f.LastWriteTime.ToString("yyyyMMdd")
                        dtReports.Rows.Add(dr)
                    End If
                Next

                If dtReports.Rows.Count > 0 Then
                    lbReports.Visible = True
                    grdReports.Visible = True
                End If

                Dim dataView As New DataView(dtReports)
                dataView.Sort = "SortDate DESC, OriginalFileName"
                grdReports.DataSource = dataView
                grdReports.DataBind()
            Catch ex As Exception
                LogPageError("Load_grdReports", ex.Message)
            Finally
                dtReports.Dispose()
            End Try
        End If

    End Sub

    Protected Sub grdReports_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles grdReports.PageIndexChanging
        grdReports.PageIndex = e.NewPageIndex
        grdReports.DataBind()
    End Sub

    Protected Function GetReports(ByVal FileType As String, ByVal CompanyID As String) As DataTable
        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtReports As New DataTable
        Dim intCounter As Integer = 0

        Try
            ''Get NewsFeed content
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "select a.FileUploadID, a.CompanyID, a.UploadedFileName, a.DateAdded, b.FileTypeID, b.FileTypeName from tblFileUploadAdmin a inner join tblUploadFileTypes b on b.FileTypeID = a.FileTypeID where a.FileTypeID = '" & FileType & "' and a.CompanyID = '" & CompanyID & "' and a.DateAdded >= DATEADD(Month, -2, getdate()) order by a.dateadded desc"
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtReports)

            Return dtReports

        Catch ex As Exception
            SharedFunctions.LogError("File Download - GetReports ", ex.Message)
            Return dtReports
        Finally
            adapter.Dispose()
            dtReports.Dispose()
            cmd.Dispose()
        End Try

    End Function

    Private Sub Download_Command_TEST(ByVal sender As Object, ByVal e As CommandEventArgs)
        ''Dim strLocalFilePath As String = "~/doc/foo.pdf"
        ''Dim fileName As String = "foo.pdf"
        Response.Clear()
        Dim file As System.IO.FileInfo = New System.IO.FileInfo(e.CommandArgument.ToString())
        Dim iStream As Stream = Nothing
        Const bufferSize As Integer = 64 * 1024
        Dim buffer As Byte() = New Byte(65535) {}
        Dim length As Integer
        Dim dataToRead As Long

        Try
            iStream = New FileStream(file.Name, FileMode.Open, FileAccess.Read, FileShare.Read)
            dataToRead = iStream.Length
            Response.ContentType = "application/octet-stream"
            Response.AddHeader("Content-Disposition", "attachment; filename=" & file.Name)

            While dataToRead > 0

                If Response.IsClientConnected Then
                    length = iStream.Read(buffer, 0, bufferSize)
                    Response.OutputStream.Write(buffer, 0, length)
                    Response.Flush()
                    buffer = New Byte(65535) {}
                    dataToRead = dataToRead - length
                Else
                    dataToRead = -1
                End If
            End While

        Catch ex As Exception
        Finally

            If iStream IsNot Nothing Then
                iStream.Close()
            End If

            Response.Close()
        End Try
    End Sub
    Protected Sub Download_Command(sender As Object, e As CommandEventArgs)

        Try
            Dim file As System.IO.FileInfo = New System.IO.FileInfo(e.CommandArgument.ToString())
            Dim OriginalFileDisplayName = e.CommandName.ToString()

            If file.Exists Then
                Response.Clear()
                Context.Response.ContentType = "application/octet-stream"
                Response.AddHeader("content-length", file.Length.ToString())
                Response.AddHeader("content-disposition", "attachment;filename=" & file.Name.Replace(",", ""))
                Response.WriteFile(file.FullName)
                HttpContext.Current.Response.Flush()                        'Sends all currently buffered output to the client.
                HttpContext.Current.Response.SuppressContent = True         'Gets or sets a value indicating whether to send HTTP content to the client.
                HttpContext.Current.ApplicationInstance.CompleteRequest()   'Causes ASP.NET to bypass all

                ''log download
                SharedFunctions.LogDownload(OriginalFileDisplayName, file.Name, file.FullName, HttpContext.Current.Request.RawUrl)

            Else
                lbOtherFilesDownloadError.Text = "File not available for download."
                LogPageError("Download Command", "File not found: " & file.FullName)

            End If
        Catch ex As Exception
            LogPageError("Download Command", ex.Message)
        End Try

    End Sub

    ''Private Sub Button1_click(ByVal sender As Object, ByVal e As System.EventArgs)
    ''Response.ContentType = "Application/pdf"
    ''Response.AppendHeader("Content-Disposition", "attachment; filename=foo.pdf")
    ''Response.TransmitFile(Server.MapPath("~/doc/foo.pdf"))
    ''Response.[End]()
    ''End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("FileDownload.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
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
            Case 32
                strReturn = "PatientSignatureFiles"
            Case Else
                strReturn = "OtherFiles"
        End Select
        Return strReturn
    End Function

    Protected Function SplitArray(ByVal StringToSplit As String, ByVal SplitCharacter As String) As String()

        ' Split string based on spaces.
        Dim words As String() = StringToSplit.Split(SplitCharacter)

        Return words
    End Function


End Class