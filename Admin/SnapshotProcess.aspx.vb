Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports iTextSharp.text 'Core PDF Text Functionalities
Imports iTextSharp.text.pdf 'PDF Content
Public Class SnapshotProcess
    Inherits System.Web.UI.Page

    Dim dtCompany As New DataTable
    Dim dtExtraCharge As New DataTable
    Dim strCompCode As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = False Then
            AssignSnapshotMonths()
            SetButtonVisibility()
        End If

    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("Snapshot.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub


    Protected Sub AssignSnapshotMonths()
        Dim dtMonth As New DataTable
        Dim iMonth As Integer
        Dim iYear As Integer
        Dim strMonthName As String
        Dim StartDate As Date
        Dim EndDate As Date
        dtMonth.Columns.Add("Text", GetType(String))
        dtMonth.Columns.Add("Value", GetType(String))

        StartDate = DateTime.Now.AddMonths(-1)
        EndDate = DateTime.Now.AddMonths(-12)

        While StartDate >= EndDate
            iMonth = Month(StartDate)
            iYear = Year(StartDate)
            strMonthName = MonthName(iMonth)
            dtMonth.Rows.Add(strMonthName + "-" + iYear.ToString(), IIf(iMonth < 10, "0" + iMonth.ToString(), iMonth.ToString()) + ";" + iYear.ToString())
            StartDate = StartDate.AddMonths(-1)
        End While

        ddlSnapshotMonth.DataTextField = "Text"
        ddlSnapshotMonth.DataValueField = "Value"
        ddlSnapshotMonth.DataSource = dtMonth
        ddlSnapshotMonth.DataBind()

    End Sub

    Protected Sub ddlSnapshotMonth_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlSnapshotMonth.SelectedIndexChanged
        EnableDisableDiv("")
        SetButtonVisibility()
    End Sub

    Protected Sub SetButtonVisibility()
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtProcessLog As New DataTable

        btnGetPaymentDetails.Enabled = False
        btnExtraCharge.Enabled = False
        btnViewBillingFee.Enabled = False
        btnCompleteEOM.Enabled = False
        btnDownloadReport.Enabled = False
        btnGenerateSnapshotTop.Enabled = False
        btnBillingNotes.Enabled = False
        btnCreateSnapshotFiles.Enabled = False
        btnSyncSnapshot.Enabled = False

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_Snapshot_ProcessLog"
            cmd.Parameters.AddWithValue("@Mode", "GetProcessLog")
            cmd.Parameters.AddWithValue("@SnapshotMonth", ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString())
            cmd.Parameters.AddWithValue("@SnapshotYear", ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString())
            cmd.CommandTimeout = 300
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtProcessLog)


            ',ExtraChargeFlag,BillingNotesFlag,BillingFeeFlag,CompleteEOMFlag,GenerateSnapshotFlag,SyncSnapshotFlg 
            If Not dtProcessLog Is Nothing Then
                If dtProcessLog.Rows(0)("PreviousMonthSyncFlag").ToString() = "0" Then
                    ' Nothing do
                ElseIf dtProcessLog.Rows(0)("GetPaymentDetailsFlag").ToString() = "0" Then
                    btnGetPaymentDetails.Enabled = True

                ElseIf dtProcessLog.Rows(0)("BillingFeeFlag").ToString() = "0" Then
                    btnGetPaymentDetails.Enabled = True
                    btnExtraCharge.Enabled = True
                    btnBillingNotes.Enabled = True
                    btnViewBillingFee.Enabled = True
                ElseIf dtProcessLog.Rows(0)("CompleteEOMFlag").ToString() = "0" Then
                    If dtProcessLog.Rows(0)("ExtraChargeFlag").ToString() = "0" Or dtProcessLog.Rows(0)("BillingNotesFlag").ToString() = "0" Then

                        btnGetPaymentDetails.Enabled = True
                        btnExtraCharge.Enabled = True
                        btnBillingNotes.Enabled = True
                        btnViewBillingFee.Enabled = True
                    Else
                        btnGetPaymentDetails.Enabled = True
                        btnExtraCharge.Enabled = True
                        btnBillingNotes.Enabled = True
                        btnViewBillingFee.Enabled = True
                        btnCompleteEOM.Enabled = True
                    End If
                ElseIf dtProcessLog.Rows(0)("SyncSnapshotFlg").ToString() = "0" Then
                    btnGetPaymentDetails.Enabled = True
                    btnExtraCharge.Enabled = True
                    btnBillingNotes.Enabled = True
                    btnViewBillingFee.Enabled = True
                    btnCompleteEOM.Enabled = True
                    btnDownloadReport.Enabled = True
                    btnGenerateSnapshotTop.Enabled = True
                    btnCreateSnapshotFiles.Enabled = True
                    If dtProcessLog.Rows(0)("GenerateSnapshotFlag").ToString() = "1" Then
                        btnSyncSnapshot.Enabled = True
                    End If

                ElseIf dtProcessLog.Rows(0)("SyncSnapshotFlg").ToString() = "1" Then
                    btnDownloadReport.Enabled = True
                End If
            End If

        Catch ex As Exception
            LogPageError("SetButtonVisibility", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

#Region "payment details"

    Protected Sub btnGetPaymentDetails_Click(sender As Object, e As EventArgs)
        EnableDisableDiv("PaymentDetails")
        GetPaymentDetails()

    End Sub
    Protected Sub btnPaymentDetailsSync_Click(sender As Object, e As EventArgs)
        EnableDisableDiv("PaymentDetails")
        SyncPaymentDetails()
        UpdateProcessLog("UpdatePaymentDetailsFlag")
    End Sub
    Protected Sub SyncPaymentDetails()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtPaymentDetails As New DataTable

        Dim inputDate As String = ""
        inputDate = ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString() + "/01/" + ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString()

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_Snapshot_Generation"
            cmd.Parameters.AddWithValue("@InputEndDate", inputDate)
            cmd.CommandTimeout = 300
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtPaymentDetails)

            gvPaymentDetails.DataSource = dtPaymentDetails
            gvPaymentDetails.DataBind()

            If (dtPaymentDetails.Rows.Count > 0) Then
                btnPaymentDetailsExport.Attributes.Remove("display")
                btnPaymentDetailsExport.Attributes.Add("display", "block")
                ViewState("dtPaymentDetails") = dtPaymentDetails
            End If

            lbMsg.Text = "Software Sync Completed Successfully"

        Catch ex As Exception
            LogPageError("SyncPaymentDetails", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub
    Protected Sub btnPaymentDetailsExport_Click(sender As Object, e As EventArgs)
        ExportToCSV(ViewState("dtPaymentDetails"), "PaymentDetails_" & Now().ToString("yyyyMMdd") & ".csv")
    End Sub

    Protected Sub GetPaymentDetails()

        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtPaymentDetails As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_Snapshot_GetTables"
            cmd.Parameters.AddWithValue("@Mode", "GetPaymentDetails")
            cmd.Parameters.AddWithValue("@SnapshotMonth", ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString())
            cmd.Parameters.AddWithValue("@SnapshotYear", ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString())

            cmd.CommandTimeout = 300
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtPaymentDetails)

            gvPaymentDetails.DataSource = dtPaymentDetails
            gvPaymentDetails.DataBind()

        Catch ex As Exception
            LogPageError("gvPaymentDetails", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub
#End Region

#Region "Extra Charge"
    Protected Sub btnExtraCharge_Click(sender As Object, e As EventArgs)
        EnableDisableDiv("ExtraCharge")

        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtExtraCharge As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_Snapshot_GetTables"
            cmd.Parameters.AddWithValue("@Mode", "GetExtraCharges")
            cmd.Parameters.AddWithValue("@SnapshotMonth", ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString())
            cmd.Parameters.AddWithValue("@SnapshotYear", ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString())
            cmd.CommandTimeout = 300
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtExtraCharge)

            gvExtraCharge.DataSource = dtExtraCharge
            gvExtraCharge.DataBind()

        Catch ex As Exception
            LogPageError("GetExtraCharges", ex.Message)
        Finally
            adapter.Dispose()
        End Try

        btnExtraChargeUpload.Enabled = True
        btnSaveExtraCharge.Enabled = False

    End Sub
    Protected Sub btnExtraChargeUpload_Click(sender As Object, e As EventArgs)
        If fuExtraCharge.HasFile Then
            Dim dtInput As DataTable

            Dim FileName As String = Path.GetFileNameWithoutExtension(fuExtraCharge.PostedFile.FileName) & "_" & Date.Now.ToString("MMddyyyyHHmmmss") + Path.GetExtension(fuExtraCharge.PostedFile.FileName)
            Dim FolderPath As String = ConfigurationManager.AppSettings.Item("SnapshotPath") + "Files\"

            Dim FilePath = FolderPath & FileName
            fuExtraCharge.SaveAs(FilePath)

            dtInput = ImportCSV(FilePath)

            gvExtraCharge.DataSource = dtInput
            gvExtraCharge.DataBind()

            ViewState("dtExtraCharge") = dtInput
            btnSaveExtraCharge.Enabled = True
            lbMsg.Text = "Extra Charges Uploaded Successfully. Please click Save button."

        End If
    End Sub
    Protected Sub btnSaveExtraCharge_Click(sender As Object, e As EventArgs)

        Dim cmd As New SqlCommand()

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_Snapshot_GetTables"
            cmd.Parameters.AddWithValue("@Mode", "TruncateExtraCharges")
            cmd.Parameters.AddWithValue("@SnapshotMonth", ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString())
            cmd.Parameters.AddWithValue("@SnapshotYear", ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString())

            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()
            cmd.Connection.Close()
            cmd.Dispose()

            dtExtraCharge = DirectCast(ViewState("dtExtraCharge"), DataTable)

            For i = 0 To dtExtraCharge.Rows.Count - 1

                cmd = New SqlCommand()
                cmd.CommandType = CommandType.StoredProcedure
                cmd.CommandText = "spRpt_Snapshot_LoadExtraCharges"

                cmd.Parameters.AddWithValue("@SnapshotMonth", ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString())
                cmd.Parameters.AddWithValue("@SnapshotYear", ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString())
                cmd.Parameters.AddWithValue("@CompCode", dtExtraCharge.Rows(i)("CompanyCode"))
                cmd.Parameters.AddWithValue("@CompanyName", dtExtraCharge.Rows(i)("CompanyName"))
                cmd.Parameters.AddWithValue("@Software", dtExtraCharge.Rows(i)("Description"))
                cmd.Parameters.AddWithValue("@Type", dtExtraCharge.Rows(i)("Type"))
                cmd.Parameters.AddWithValue("@ExtraAmount", dtExtraCharge.Rows(i)("Amount"))

                cmd.Connection = SharedFunctions.GetDbConnection()
                cmd.Connection.Open()
                cmd.ExecuteNonQuery()
                cmd.Connection.Close()
                cmd.Dispose()

            Next

            UpdateProcessLog("UpdateExtraChargeFlag")
            lbMsg.Text = "Extra Charges Updated to Database successfully"
            btnExtraCharge_Click(sender, e)
            btnSaveExtraCharge.Enabled = False

        Catch ex As Exception
            LogPageError("SaveExtraCharge", ex.Message)
        Finally
            cmd.Connection.Close()
            cmd.Dispose()
        End Try

    End Sub
#End Region

#Region "Billing Notes"
    Protected Sub btnBillingNotes_Click(sender As Object, e As EventArgs)
        EnableDisableDiv("BillingNotes")

        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtBillingNotes As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_Snapshot_GetTables"
            cmd.Parameters.AddWithValue("@Mode", "GetBillingNotes")
            cmd.Parameters.AddWithValue("@SnapshotMonth", ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString())
            cmd.Parameters.AddWithValue("@SnapshotYear", ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString())
            cmd.CommandTimeout = 300
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtBillingNotes)

            gvBillingNotes.DataSource = dtBillingNotes
            gvBillingNotes.DataBind()

            btnSaveBillingNotes.Enabled = False

        Catch ex As Exception
            LogPageError("BillingNotes", ex.Message)
        Finally
            adapter.Dispose()
        End Try
    End Sub
    Protected Sub btnBillingNotesUpload_Click(sender As Object, e As EventArgs)
        If fuBillingNotes.HasFile Then
            Dim dtInput As DataTable

            Dim FileName As String = Path.GetFileNameWithoutExtension(fuBillingNotes.PostedFile.FileName) & "_" & Date.Now.ToString("MMddyyyyHHmmmss") + Path.GetExtension(fuBillingNotes.PostedFile.FileName)
            Dim FolderPath As String = ConfigurationManager.AppSettings.Item("SnapshotPath") + "Files\"

            Dim FilePath = FolderPath & FileName
            fuBillingNotes.SaveAs(FilePath)

            dtInput = ImportCSV(FilePath)

            gvBillingNotes.DataSource = dtInput
            gvBillingNotes.DataBind()

            ViewState("dtBillingNotes") = dtInput
            btnSaveBillingNotes.Enabled = True


        End If
    End Sub
    Protected Sub btnSaveBillingNotes_Click(sender As Object, e As EventArgs)

        Dim cmd As New SqlCommand()

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_Snapshot_GetTables"
            cmd.Parameters.AddWithValue("@Mode", "TruncateBillingNotes")
            cmd.Parameters.AddWithValue("@SnapshotMonth", ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString())
            cmd.Parameters.AddWithValue("@SnapshotYear", ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString())

            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()
            cmd.Connection.Close()
            cmd.Dispose()

            dtExtraCharge = DirectCast(ViewState("dtBillingNotes"), DataTable)

            For i = 0 To dtExtraCharge.Rows.Count - 1

                cmd = New SqlCommand()
                cmd.CommandType = CommandType.StoredProcedure
                cmd.CommandText = "spRpt_Snapshot_LoadBillingNotes"

                cmd.Parameters.AddWithValue("@SnapshotMonth", ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString())
                cmd.Parameters.AddWithValue("@SnapshotYear", ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString())
                cmd.Parameters.AddWithValue("@CompCode", dtExtraCharge.Rows(i)("CompanyCode"))
                cmd.Parameters.AddWithValue("@CompanyName", dtExtraCharge.Rows(i)("CompanyName").ToString.Replace(",", ""))
                cmd.Parameters.AddWithValue("@BillingNotes", dtExtraCharge.Rows(i)("BillingNotes").ToString.Replace(",", ""))

                cmd.Connection = SharedFunctions.GetDbConnection()
                cmd.Connection.Open()
                cmd.ExecuteNonQuery()
                cmd.Connection.Close()
                cmd.Dispose()

            Next

            UpdateProcessLog("UpdateBillingNotesFlag")
            lbMsg.Text = "Billing Notes Updated to Database successfully"
            btnBillingNotes_Click(sender, e)

        Catch ex As Exception
            LogPageError("SaveBillingNotes", ex.Message)
        Finally
            cmd.Connection.Close()
            cmd.Dispose()
        End Try

    End Sub

#End Region
#Region "Billing Fee"

    Protected Sub btnViewBillingFee_Click(sender As Object, e As EventArgs)
        EnableDisableDiv("BillingFee")
        GetBillingFee()
    End Sub
    Protected Function GetBillingFee()
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtBillingFee As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_Snapshot_GetTables"
            cmd.Parameters.AddWithValue("@Mode", "GetBillingFee")
            cmd.Parameters.AddWithValue("@SnapshotMonth", ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString())
            cmd.Parameters.AddWithValue("@SnapshotYear", ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString())
            cmd.CommandTimeout = 300
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtBillingFee)

            gvBillingFee.DataSource = dtBillingFee
            gvBillingFee.DataBind()

        Catch ex As Exception
            LogPageError("GetBillingFee", ex.Message)
        Finally
            adapter.Dispose()
        End Try
    End Function
    Protected Sub btnBillingFeeSync_Click(sender As Object, e As EventArgs)
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtBillingFee As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_Snapshot_GetTables"
            cmd.Parameters.AddWithValue("@Mode", "SyncBillingFee")
            cmd.Parameters.AddWithValue("@SnapshotMonth", ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString())
            cmd.Parameters.AddWithValue("@SnapshotYear", ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString())
            cmd.CommandTimeout = 300
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtBillingFee)

            gvBillingFee.DataSource = dtBillingFee
            gvBillingFee.DataBind()

            UpdateProcessLog("UpdateBillingFeeFlag")

        Catch ex As Exception
            LogPageError("SyncBillingFee", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

#End Region

#Region "Complete EOM"
    Protected Sub btnCompleteEOM_Click(sender As Object, e As EventArgs)
        EnableDisableDiv("CompleteEOM")

        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtLastInvoice As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_Snapshot_GetTables"
            cmd.Parameters.AddWithValue("@Mode", "GetLastInvoiceNo")
            cmd.Parameters.AddWithValue("@SnapshotMonth", ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString())
            cmd.Parameters.AddWithValue("@SnapshotYear", ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString())
            cmd.CommandTimeout = 300
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtLastInvoice)

            If Not dtLastInvoice Is Nothing Then
                txtInvoiceNumber.Text = dtLastInvoice.Rows(0)("InvoiceNumber").ToString
            End If

        Catch ex As Exception
            LogPageError("CompleteEOM", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub
    Protected Sub btnInvoiceNumber_Click(sender As Object, e As EventArgs)

        If Not Integer.TryParse(txtInvoiceNumber.Text.Trim, 0) Then
            lbMsg.Text = "Please enter numeric values in Invoice Number"
            Return
        End If

        Dim cmd As New SqlCommand()

        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "spRpt_SnapshotProcess"

        cmd.Parameters.AddWithValue("@Mode", "UpdateSnapshotDetails")
        cmd.Parameters.AddWithValue("@InvoiceNo", txtInvoiceNumber.Text.Trim)
        cmd.Parameters.AddWithValue("@SnapshotMonth", ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString())
        cmd.Parameters.AddWithValue("@SnapshotYear", ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString())

        cmd.Connection = SharedFunctions.GetDbConnection()
        cmd.Connection.Open()
        cmd.ExecuteNonQuery()
        cmd.Connection.Close()
        cmd.Dispose()

        UpdateProcessLog("UpdateEOMFlag")
        lbMsg.Text = "EOM Completed Successfully"

    End Sub

#End Region
#Region "Download Report"
    Protected Sub btnDownloadReport_Click(sender As Object, e As EventArgs) Handles btnDownloadReport.Click
        EnableDisableDiv("DownloadReport")
    End Sub
    Protected Sub btnDownload_Click(sender As Object, e As EventArgs)

        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtReport As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_SnapshotProcess"
            cmd.Parameters.AddWithValue("@Mode", ddlReport.SelectedValue.Trim)
            cmd.Parameters.AddWithValue("@SnapshotMonth", ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString())
            cmd.Parameters.AddWithValue("@SnapshotYear", ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString())
            cmd.CommandTimeout = 300
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtReport)

            ExportToCSV(dtReport, ddlReport.SelectedItem.Text.Replace(" ", "_") & Now().ToString("yyyyMMddhhmmss") & ".csv")

        Catch ex As Exception
            LogPageError("ReportDownload", ex.Message)
        Finally
            adapter.Dispose()
        End Try
    End Sub

#End Region
#Region "Generate Snapshot"
    Protected Sub btnGenerateSnapshotTop_Click(sender As Object, e As EventArgs)
        EnableDisableDiv("GenerateSnapshot")
    End Sub

#End Region

#Region "Snapshot Generation"
    Protected Sub btnGenerateSnapshot_Click(sender As Object, e As EventArgs) 'Handles btnGenerateSnapshot.Click
        GetSnapshotDetails(False)
    End Sub
    Protected Sub GetSnapshotDetails(ByVal blnSync As Boolean)

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dsSnapshotDetails As New DataSet

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_SnapshotProcess"
            cmd.Parameters.AddWithValue("@Mode", "GetSnapshotDetails")
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dsSnapshotDetails)

            If dsSnapshotDetails.Tables.Count > 0 Then
                dtCompany = dsSnapshotDetails.Tables(0)
                dtExtraCharge = dsSnapshotDetails.Tables(1)
                GenerateSnapshotPDF(blnSync)
                lbMsg.Text = "Snapsht PDF Generated Successfully to " + ConfigurationManager.AppSettings.Item("SnapshotPath") + "PDF\" + " folder"
            End If

        Catch ex As Exception
            LogPageError("GetSnapshotDetails", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub
    Protected Sub GenerateSnapshotPDF(ByVal blnSync As Boolean)

        Dim strCompanyUploadPath As String
        Dim strFilePath As String
        Dim strFileName As String
        Dim strCompanyName As String
        Dim strCompanyID As String
        Dim fs
        Dim pdfWrite As PdfWriter
        Dim strFileDownloadPath As String = ConfigurationManager.AppSettings.Item("SnapshotPath") + "PDF\" 'For Review 
        Dim SaveToPath As String = ConfigurationManager.AppSettings.Item("upload.file.path")
        Dim StoragePath As String = ConfigurationManager.AppSettings.Item("data.file.path")
        Dim StorageSyncPath As String
        Dim SnapshotFile

        Dim pdfDoc As New Document(PageSize.A4, 25, 25, 30, 30)
        Try
            For Each row As DataRow In dtCompany.Rows
                pdfDoc = New Document(PageSize.A4, 25, 25, 30, 30)
                strCompCode = row("CompCode")
                strCompanyName = row("CompanyName")
                strCompanyID = row("CompID")
                StorageSyncPath = ""

                If blnSync = True Then
                    strCompanyUploadPath = SaveToPath & SharedFunctions.OnlyAlphaNumericChars(strCompCode) & "-" & SharedFunctions.OnlyAlphaNumericChars(strCompanyName) & "\Download\MonthEndReports\"
                    StorageSyncPath = StoragePath & SharedFunctions.OnlyAlphaNumericChars(strCompCode) & "-" & SharedFunctions.OnlyAlphaNumericChars(strCompanyName) & "\Download\MonthEndReports\"
                Else
                    strCompanyUploadPath = strFileDownloadPath
                End If

                If Directory.Exists(strCompanyUploadPath) = False Then
                    Directory.CreateDirectory(strCompanyUploadPath)
                End If

                strFileName = ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString() + ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString() + "_Snapshot_" + strCompanyName + " (" + strCompCode + ")" & ".pdf"
                strFilePath = strCompanyUploadPath + strFileName

                fs = New FileStream(strFilePath, FileMode.Create, FileAccess.Write)
                pdfWrite = PdfWriter.GetInstance(pdfDoc, fs)
                pdfDoc.Open()
                GeneratePdf(pdfDoc, pdfWrite, row)
                pdfDoc.Close()

                If blnSync = True Then
                    'Record file upload information to databasse FileLoad table
                    Dim cmd As New SqlCommand()
                    Dim sql As New StringBuilder
                    SnapshotFile = New FileInfo(strFilePath)

                    Try
                        sql.Append("Insert into tblFileUploadAdmin(CompanyID,UploadedFileName,OriginalFileName,UploadedFilePath,ProcessedFilePath,MimeType,FileSize,")
                        sql.Append("UploadedBy,DateAdded,CompanyName,CompanyNumber,FileTypeID,TotalRuns,Comment,EPCRType,IsSync,SyncDate,SyncFolderPath,IsWebRemoval,WebRemovedDate)  ")
                        sql.Append("Values(" & strCompanyID)                       'CompanyID
                        sql.Append(",'" & strFileName.Replace("'", "''"))          'UploadedFileName
                        sql.Append("','" & strFileName.Replace("'", "''"))         'OriginalFileName
                        sql.Append("','" & strFilePath.Replace("'", "''"))         'UploadedFilePath
                        sql.Append("','" & strFilePath.Replace("'", "''"))         'ProcessedFilePath
                        sql.Append("','application/pdf")                           'MimeType
                        sql.Append("','" & CStr(SnapshotFile.Length))              'FileSize
                        sql.Append("','" & Session("UserName"))                    'UploadedBy
                        sql.Append("','" & Now())                                  'DateAdded
                        sql.Append("','" & strCompanyName)                         'CompanyName
                        sql.Append("','" & strCompCode)                            'CompanyNumber
                        sql.Append("',29")                                         'FileTypeID
                        sql.Append(",NULL,''")                                     'TotalRuns,Comments
                        sql.Append(",NULL")                                        'EPCR Type
                        sql.Append(",'0' ")                                       'IsSync
                        sql.Append(",NULL ")                                      'SyncDate
                        sql.Append(",'" & StorageSyncPath & strFileName.Replace("'", "''") & "' ")   'SyncFolderPath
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
                        LogPageError("GenerateSnapshotPDF tblFileUploadAdmin Insert", ex.Message)
                    End Try

                End If

            Next row
        Catch ex As Exception
            LogPageError("GenerateSnapshotPDF", ex.Message)
        Finally
            pdfDoc.Close()
        End Try

    End Sub
    Protected Sub GeneratePdf(ByRef pdfDoc As Document, ByRef pdfWrite As PdfWriter, ByRef row As DataRow)

        Dim strCompanyCode As String
        Dim strCompanyName As String
        Dim strMonthYear As String

        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell

        strCompanyCode = row("CompCode")
        strCompanyName = row("SnapshotCompanyName")
        strMonthYear = row("MonthYear")

        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 100.0F
        tableLayout.SetWidthPercentage(New Single() {530}, PageSize.A4)
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 3
        pdfContent.DefaultCell.Border = Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetLogo(strMonthYear))

        ' For Header
        Dim clientHdr As New PdfPCell()
        clientHdr.BorderWidth = 0
        Dim p As New Paragraph(row("CompanyName") + " - " + row("CompCode"), FontFactory.GetFont("Calibri", 13, iTextSharp.text.Font.BOLD Or iTextSharp.text.Font.UNDERLINE, New BaseColor(0, 144, 148)))
        p.Alignment = Element.ALIGN_CENTER
        clientHdr.AddElement(p)
        clientHdr.Colspan = 3
        pdfContent.AddCell(clientHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        'For Payment
        Dim pdfPaymentDetails As New PdfPTable(1)
        Dim pdfPayTable As New PdfPTable(1)
        Dim pdfPayCell As New PdfPCell()
        pdfPayCell.Border = Rectangle.NO_BORDER

        pdfPaymentDetails.DefaultCell.Border = Rectangle.NO_BORDER
        pdfPaymentDetails.HorizontalAlignment = Rectangle.ALIGN_CENTER

        Dim fntTitle As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 9, iTextSharp.text.Font.BOLD, BaseColor.BLACK)
        Dim fntContent As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK)

        'For MTD Payments 
        pdfContent.AddCell(GetMTDData(row, fntContent, fntTitle, fntContentBold))
        pdfContent.AddCell(GetEmptyRow(rHeight))

        'For Fees and Credits
        pdfContent.AddCell(GetCreditFeeData(row, fntContent, fntTitle, fntContentBold))
        pdfContent.AddCell(GetEmptyRow(rHeight))

        'For Total and MediClientOwes
        pdfContent.AddCell(GetMediClientOwesData(row, fntContent, fntTitle, fntContentBold))
        pdfContent.AddCell(GetEmptyRow(rHeight))

        'For Invoice Amount 
        pdfContent.AddCell(GetPdfTableForInvoice(row))
        pdfContent.AddCell(GetEmptyRow(rHeight))

        'For Billing Notes 
        pdfContent.AddCell(GetPdfTableForBillingNotes(row))
        pdfContent.AddCell(GetEmptyRow(rHeight))

        'For YTD Amounts
        pdfContent.AddCell(GetYTDData(row, fntContent, fntTitle, fntContentBold))
        pdfContent.AddCell(GetEmptyRow(rHeight))

        'For Contact 
        pdfContent.AddCell(GetPdfTableForContact(row))
        'pdfContent.AddCell(GetEmptyRow(rHeight))

        'For Disclaim 
        pdfContent.AddCell(GetPdfTableForDisclaim(row))
        pdfContent.AddCell(GetEmptyRow(rHeight))

        ' For Header
        Dim Footer As New PdfPCell()
        Footer.BorderWidth = 0
        Dim pFooter As New Paragraph("We encourage you to regularly reconcile your bank statement against our End of Month Reports.", FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD Or iTextSharp.text.Font.NORMAL, New BaseColor(237, 125, 49)))
        pFooter.Alignment = Element.ALIGN_CENTER
        Footer.AddElement(pFooter)
        Footer.Colspan = 3
        pdfContent.AddCell(Footer)

        tableLayout.AddCell(pdfContent)

        pdfDoc.Add(tableLayout)

    End Sub
    Protected Function GetLogo(strMonthYear As String) As PdfPTable

        Dim img As Image
        img = Image.GetInstance(Server.MapPath("\Images\Logo.jpg"))
        img.ScaleAbsolute(145.0F, 40.0F)
        img.Alignment = Image.ALIGN_LEFT


        Dim pdfTable As New PdfPTable(3)
        pdfTable.DefaultCell.Border = Rectangle.NO_BORDER

        'For Logo
        Dim Celllogo As New PdfPCell(img)
        Celllogo.Colspan = 2
        Celllogo.Border = Rectangle.NO_BORDER
        pdfTable.AddCell(Celllogo)

        'For Content
        Dim pdfHdrTable As New PdfPTable(1)
        pdfHdrTable.DefaultCell.VerticalAlignment = PdfPCell.ALIGN_BOTTOM
        pdfHdrTable.DefaultCell.HorizontalAlignment = PdfPCell.ALIGN_LEFT

        Dim Cell As New PdfPCell()
        Cell = New PdfPCell(New Phrase(strMonthYear, FontFactory.GetFont("Calibri", 13, iTextSharp.text.Font.BOLD, New BaseColor(0, 144, 148))))
        Cell.Border = Rectangle.NO_BORDER
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        pdfHdrTable.AddCell(Cell)
        Cell = New PdfPCell(New Phrase("Month End Snapshot", FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.BOLD, New BaseColor(0, 0, 0))))
        Cell.Border = Rectangle.NO_BORDER
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        pdfHdrTable.AddCell(Cell)

        pdfTable.AddCell(pdfHdrTable)
        pdfTable.DefaultCell.Colspan = 3
        Return pdfTable

    End Function

    Protected Function GetPdfTableForMTDPayments(ByRef row As DataRow) As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 10

        Dim fntTitle As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 9, iTextSharp.text.Font.BOLD, BaseColor.BLACK)
        Dim fntContent As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK)

        Dim MTDCell As New PdfPCell()
        MTDCell.BorderWidth = 0
        MTDCell.PaddingLeft = 4
        MTDCell.PaddingRight = 4
        MTDCell.AddElement(GetMTDData(row, fntContent, fntTitle, fntContentBold))
        pdfContent.AddCell(MTDCell)
        'pdfContent.AddCell(GetEmptyRow(rHeight))

        Return pdfContent

    End Function
    Protected Function GetMTDData(row As DataRow, fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(12)
        pdfTable.WidthPercentage = 100.0F
        'pdfTable.HorizontalAlignment = 1

        Dim Cell As New PdfPCell()

        Cell = New PdfPCell(New Phrase("PAYMENTS MONTH-TO-DATE", fntTitle))
        Cell.Colspan = 12
        Cell.HorizontalAlignment = Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New BaseColor(168, 208, 141)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Payments Received by Medicount (Owes to the Client)", fntContent))
        Cell.Colspan = 9
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("PaymentsReceivedByMedicount_MTD"))), fntContent))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Payments Received by Client", fntContent))
        Cell.Colspan = 9
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("PaymentsReceivedByClient_MTD"))), fntContent))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Billing Fee Calculated on Total Amount Received", fntTotalContent))
        Cell.Colspan = 9
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        Cell.BackgroundColor = New BaseColor(231, 230, 230)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("SubTotal")).ToString("0.00")), fntTotalContent))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        Cell.BackgroundColor = New BaseColor(231, 230, 230)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Payments Received by Medicount No Fee (Owes to the Client)  ", fntContent))
        Cell.Colspan = 9
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("PaymentsReceivedByMedicountNoFee_MTD"))), fntContent))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Cell = New PdfPCell()
        'Cell.Colspan = 3
        'Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        'SetCellFormat(Cell)
        'pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Payments Received by Client No Fee", fntContent))
        Cell.Colspan = 9
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("PaymentsReceivedByClientNoFee_MTD")).ToString("0.00")), fntContent))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Cell = New PdfPCell()
        'Cell.Colspan = 3
        'Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        'SetCellFormat(Cell)
        'pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("No Fee On The Total", fntTotalContent))
        Cell.Colspan = 7
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        Cell.BackgroundColor = New BaseColor(231, 230, 230)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Total", fntTotalContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        Cell.BackgroundColor = New BaseColor(231, 230, 230)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("NoFeeMTDTotal"))), fntTotalContent))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        Cell.BackgroundColor = New BaseColor(231, 230, 230)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Total Received Amount", fntTitle))
        Cell.Colspan = 9
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        Cell.BackgroundColor = New BaseColor(168, 208, 141)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("MTDTotal"))), fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        Cell.BackgroundColor = New BaseColor(168, 208, 141)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Return pdfTable
    End Function

    Protected Function GetPdfTableForFeesAndCredits(ByRef row As DataRow) As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 10

        Dim fntTitle As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 9, iTextSharp.text.Font.BOLD, BaseColor.BLACK)
        Dim fntContent As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK)

        Dim CreditFee As New PdfPCell()
        CreditFee.BorderWidth = 0
        CreditFee.PaddingLeft = 4
        CreditFee.PaddingRight = 4
        CreditFee.AddElement(GetCreditFeeData(row, fntContent, fntTitle, fntContentBold))
        pdfContent.AddCell(CreditFee)
        'pdfContent.AddCell(GetEmptyRow(rHeight))

        Return pdfContent

    End Function
    Protected Function GetCreditFeeData(row As DataRow, fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable
        Dim pdfTable As New PdfPTable(11)
        pdfTable.WidthPercentage = 100.0F
        'pdfTable.HorizontalAlignment = 1

        Dim Cell As New PdfPCell()

        'Row 1
        Cell = New PdfPCell(New Phrase("FEES AND CREDITS", fntTitle))
        Cell.Colspan = 11
        Cell.HorizontalAlignment = Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New BaseColor(255, 192, 0)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Row 2
        Cell = New PdfPCell(New Phrase("Billing Fee", fntContent))
        Cell.Colspan = 2
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(row("BillingFeePercent"), fntContent))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("SubTotal"))) + " * " + row("BillingFeePercent"), fntTotalContent))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Total Billing Fee", fntContent))
        Cell.Colspan = 2
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("BillingFee_MTD"))), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Row 3
        Cell = New PdfPCell(New Phrase("Credit for Refunds", fntTotalContent))
        Cell.Colspan = 3
        Cell.Rowspan = 2
        Cell.HorizontalAlignment = Rectangle.ALIGN_CENTER
        Cell.VerticalAlignment = Rectangle.ALIGN_MIDDLE
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(row("RefundOwes"), fntContent))
        Cell.Colspan = 6
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("Refunds_MTD"))), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Row 4
        Cell = New PdfPCell(New Phrase(row("RefundFeeOwes"), fntContent))
        Cell.Colspan = 6
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("ReturnRefundBillingFee"))), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        Cell.VerticalAlignment = Rectangle.ALIGN_MIDDLE
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Dim extrachargerows() As DataRow = dtExtraCharge.Select("CompCode = '" & strCompCode & "'")

        If extrachargerows.Count = 1 Then

            Cell = New PdfPCell(New Phrase("Misc. Fees/Credits", fntTotalContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New Phrase(extrachargerows(0)("Software"), fntContent))
            Cell.Colspan = 6
            Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(extrachargerows(0)("ExtraAmount"))), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

        ElseIf extrachargerows.Count > 1 Then

            Cell = New PdfPCell(New Phrase("Misc. Fees/Credits", fntTotalContent))
            Cell.Colspan = 3
            Cell.Rowspan = extrachargerows.Count + 1
            Cell.HorizontalAlignment = Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Dim i As Integer
            Dim dclExtraChargeTotal As Decimal
            For i = 0 To extrachargerows.Count - 1
                Cell = New PdfPCell(New Phrase(extrachargerows(i)("Software"), fntContent))
                Cell.Colspan = 6
                Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                SetCellFormat(Cell)
                pdfTable.AddCell(Cell)

                Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(extrachargerows(i)("ExtraAmount"))), fntContent))
                Cell.Colspan = 2
                Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
                SetCellFormat(Cell)
                pdfTable.AddCell(Cell)

                dclExtraChargeTotal = dclExtraChargeTotal + Convert.ToDecimal(extrachargerows(i)("ExtraAmount"))
            Next

            Cell = New PdfPCell(New Phrase("Total Misc Fee:", fntTotalContent))
            Cell.Colspan = 6
            Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
            Cell.BackgroundColor = New BaseColor(231, 230, 230)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New Phrase(CurrencyFormat(dclExtraChargeTotal.ToString("0.00")), fntTotalContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
            Cell.BackgroundColor = New BaseColor(231, 230, 230)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

        Else
            Cell = New PdfPCell(New Phrase("Misc. Fees/Credits", fntTotalContent))
            Cell.Colspan = 9
            Cell.HorizontalAlignment = Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal("0")), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

        End If

        Return pdfTable
    End Function

    Protected Function GetMediClientOwesData(row As DataRow, fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable
        Dim pdfTable As New PdfPTable(11)
        pdfTable.WidthPercentage = 100.0F
        'pdfTable.HorizontalAlignment = 1

        Dim Cell As New PdfPCell()

        'Total Posted Amount
        Cell = New PdfPCell(New Phrase("Total Posted Amount", fntTotalContent))
        Cell.Colspan = 9
        Cell.HorizontalAlignment = Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = Rectangle.ALIGN_MIDDLE
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("MTDTotal"))), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Less Payments Received By Client
        Cell = New PdfPCell(New Phrase("Less Payments Received By Clients", fntTotalContent))
        Cell.Colspan = 9
        Cell.HorizontalAlignment = Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = Rectangle.ALIGN_MIDDLE
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("LessPaymentsByClient"))), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Less Total Billing Fee
        Cell = New PdfPCell(New Phrase("Less Total Billing Fee", fntTotalContent))
        Cell.Colspan = 9
        Cell.HorizontalAlignment = Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = Rectangle.ALIGN_MIDDLE
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("LessBillingFee"))), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Misc Total
        Cell = New PdfPCell(New Phrase("Misc/Fees/Credits", fntTotalContent))
        Cell.Colspan = 9
        Cell.HorizontalAlignment = Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = Rectangle.ALIGN_MIDDLE
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("MiscTotal"))), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Refund Net
        Cell = New PdfPCell(New Phrase("Refund Net Amount (Refund – Billing Fees Return for the Refunds)", fntTotalContent))
        Cell.Colspan = 9
        Cell.HorizontalAlignment = Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = Rectangle.ALIGN_MIDDLE
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("RefundNet"))), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Aper Akil instruction, email received from Arnold on July 16 2025, skip below entries.
        'Cell = New PdfPCell(New Phrase("Medicount/Client Owes", fntTotalContent))
        'Cell.Colspan = 9
        'Cell.HorizontalAlignment = Rectangle.ALIGN_CENTER
        'Cell.VerticalAlignment = Rectangle.ALIGN_MIDDLE
        'SetCellFormat(Cell)
        'pdfTable.AddCell(Cell)

        'Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("MediClientOwes"))), fntTotalContent))
        'Cell.Colspan = 2
        'Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        'SetCellFormat(Cell)
        'pdfTable.AddCell(Cell)

        Return pdfTable
    End Function

    Protected Function GetPdfTableForInvoice(ByRef row As DataRow) As PdfPTable
        Dim fntContentHdr As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, New BaseColor(0, 144, 148))
        Dim fntContentAmt As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK)
        Dim fntTitleWhite As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 9, iTextSharp.text.Font.BOLD, BaseColor.WHITE)

        Dim pdfTable As New PdfPTable(4)

        Dim Cell As New PdfPCell()

        'Cell = New PdfPCell(New Phrase("AMOUNT DUE CLIENT OR MEDICOUNT", fntTitleWhite))
        'Cell.Colspan = 4
        'Cell.HorizontalAlignment = Rectangle.ALIGN_CENTER
        'Cell.BackgroundColor = New BaseColor(34, 139, 34)  '168, 208, 141
        'SetCellFormat(Cell)
        'pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("INVOICE - CLIENT OWES MEDICOUNT", fntContentHdr))
        Cell.Colspan = 3
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("InvoiceAmount"))), fntContentAmt))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(row("BillingType").ToString() + " - MEDICOUNT OWES CLIENT", fntContentHdr))
        Cell.Colspan = 3
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("ACHAmount"))), fntContentAmt))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Return pdfTable
    End Function
    Protected Function GetPdfTableForBillingNotes(ByRef row As DataRow) As PdfPTable

        Dim pdfTable As New PdfPTable(1)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        Cell = New PdfPCell(New Phrase("BILLING NOTES   ", FontFactory.GetFont("Calibri", 9, iTextSharp.text.Font.BOLD, BaseColor.WHITE)))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        Cell.BackgroundColor = New BaseColor(0, 144, 148)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(row("BillingNotes"), FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_LEFT
        SetCellFormat(Cell)
        Cell.FixedHeight = 40.0F
        pdfTable.AddCell(Cell)

        Return pdfTable
    End Function

    Protected Function GetPdfTableForYTDPayments(ByRef row As DataRow) As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 10

        Dim fntTitle As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 9, iTextSharp.text.Font.BOLD, BaseColor.BLACK)
        Dim fntContent As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK)

        Dim YTDCell As New PdfPCell()
        YTDCell.BorderWidth = 0
        YTDCell.PaddingLeft = 4
        YTDCell.PaddingRight = 4
        YTDCell.AddElement(GetYTDData(row, fntContent, fntTitle, fntContentBold))
        pdfContent.AddCell(YTDCell)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        Return pdfContent

    End Function
    Protected Function GetYTDData(row As DataRow, fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(6)
        pdfTable.WidthPercentage = 100.0F
        'pdfTable.HorizontalAlignment = 1

        Dim Cell As New PdfPCell()

        Cell = New PdfPCell(New Phrase("YEAR TO DATE AMOUNTS", fntTitle))
        Cell.Colspan = 6
        Cell.HorizontalAlignment = Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New BaseColor(180, 198, 231)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Payments Received by Medicount", fntContent))
        Cell.Colspan = 4
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(FormatCurrency(Convert.ToDecimal(row("PaymentsReceivedByMedicount_YTD")).ToString("0.00")), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Payments Received by Medicount No Fee", fntContent))
        Cell.Colspan = 4
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("PaymentsReceivedByMedicountNoFee_YTD"))), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Payments Received by Client", fntContent))
        Cell.Colspan = 4
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("PaymentsReceivedByClient_YTD"))), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Payments Received by Client No Fee", fntContent))
        Cell.Colspan = 4
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("PaymentsReceivedByClientNoFee_YTD"))), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Year To Date Posted Total:", fntTotalContent))
        Cell.Colspan = 4
        Cell.BackgroundColor = New BaseColor(231, 230, 230)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("YTDTotal"))), fntTotalContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        Cell.BackgroundColor = New BaseColor(231, 230, 230)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)


        Cell = New PdfPCell(New Phrase("Year To Date Refunds:", fntContent))
        Cell.Colspan = 4
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("Refunds_YTD"))), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Year To Date Billing Fee:", fntContent))
        Cell.Colspan = 4
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(CurrencyFormat(Convert.ToDecimal(row("BillingFee_YTD"))), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Return pdfTable
    End Function


    Protected Function GetPdfTableForContact(ByRef row As DataRow) As PdfPTable
        Dim fntContentHdr As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 9, iTextSharp.text.Font.BOLD, BaseColor.WHITE)
        Dim fntContent As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK)
        Dim fntContentBlueBold As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, BaseColor.BLUE)

        Dim pdfTable As New PdfPTable(2)
        pdfTable.WidthPercentage = 100.0F
        pdfTable.DefaultCell.BorderColor = New BaseColor(169, 169, 169)
        pdfTable.DefaultCell.BorderWidth = 1

        Dim Cell As New PdfPCell()

        Cell = New PdfPCell(New Phrase("ACCOUNT REPRESENTATIVE", fntContentHdr))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        Cell.BackgroundColor = New BaseColor(237, 125, 49)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("EOM CONTACT", fntContentHdr))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        Cell.BackgroundColor = New BaseColor(237, 125, 49)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'For Account Executive
        Dim pdfTable_AE As New PdfPTable(1)
        pdfTable_AE.WidthPercentage = 100.0F
        pdfTable_AE.DefaultCell.Border = Rectangle.NO_BORDER

        Cell = New PdfPCell(New Phrase(row("RepresentativeName"), fntContentBold))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        Cell.Border = Rectangle.NO_BORDER
        SetCellFormat_Contact(Cell)
        pdfTable_AE.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(row("Representative#1"), fntContent))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        Cell.Border = Rectangle.NO_BORDER
        SetCellFormat_Contact(Cell)
        pdfTable_AE.AddCell(Cell)


        Cell = New PdfPCell(New Phrase(row("RepresentativeEmail"), fntContent))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        SetCellFormat_Contact(Cell)
        Cell.Border = Rectangle.NO_BORDER
        pdfTable_AE.AddCell(Cell)

        pdfTable_AE.DefaultCell.VerticalAlignment = Rectangle.ALIGN_MIDDLE
        pdfTable.AddCell(pdfTable_AE)

        'For EOM Contact Executive
        Dim pdfTable_EOM As New PdfPTable(1)
        pdfTable_EOM.WidthPercentage = 100.0F
        pdfTable_AE.DefaultCell.Border = Rectangle.NO_BORDER

        Cell = New PdfPCell(New Phrase("Please Contact Us If You Have Any Questions", fntContentBold))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        SetCellFormat_Contact(Cell)
        Cell.Border = Rectangle.NO_BORDER
        pdfTable_EOM.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(row("EOMContactName"), fntContentBold))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        SetCellFormat_Contact(Cell)
        Cell.Border = Rectangle.NO_BORDER
        pdfTable_EOM.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(row("EOMContactNumber"), fntContent))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        SetCellFormat_Contact(Cell)
        Cell.Border = Rectangle.NO_BORDER
        pdfTable_EOM.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(row("EOMContactEmail"), fntContent))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        SetCellFormat_Contact(Cell)
        Cell.Border = Rectangle.NO_BORDER
        pdfTable_EOM.AddCell(Cell)

        pdfTable_EOM.DefaultCell.VerticalAlignment = Rectangle.ALIGN_MIDDLE
        pdfTable.AddCell(pdfTable_EOM)




        Return pdfTable
    End Function
    Protected Function GetPdfTableForDisclaim(ByRef row As DataRow) As PdfPTable
        Dim fntContent As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK)

        Dim pdfTable As New PdfPTable(1)
        pdfTable.DefaultCell.BorderColor = New BaseColor(169, 169, 169)
        pdfTable.DefaultCell.BorderWidth = 1
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        'For No Fee
        Dim pdfTable_NoFee As New PdfPTable(9)
        pdfTable_NoFee.WidthPercentage = 100.0F
        pdfTable_NoFee.DefaultCell.Border = Rectangle.NO_BORDER

        Cell = New PdfPCell(New Phrase("Payments Received by Medicount No Fee:", fntContentBold))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_LEFT
        Cell.Border = Rectangle.NO_BORDER
        Cell.Colspan = 3
        SetCellFormat_Contact(Cell)
        pdfTable_NoFee.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Payments received for claims billed by the previous or new biller & supplemental payments received from Federal & State agencies.", fntContent))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_LEFT
        Cell.Border = Rectangle.NO_BORDER
        Cell.Colspan = 6
        SetCellFormat_Contact(Cell)
        pdfTable_NoFee.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Payments Received by Client No Fee:", fntContentBold))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_LEFT
        Cell.Border = Rectangle.NO_BORDER
        Cell.Colspan = 3
        SetCellFormat_Contact(Cell)
        pdfTable_NoFee.AddCell(Cell)

        Cell = New PdfPCell(New Phrase("Payments Received by Client No Fee: Supplemental payments received from Federal & State agencies.", fntContent))
        Cell.HorizontalAlignment = PdfPCell.ALIGN_LEFT
        Cell.Border = Rectangle.NO_BORDER
        Cell.Colspan = 6
        SetCellFormat_Contact(Cell)
        pdfTable_NoFee.AddCell(Cell)

        pdfTable.AddCell(pdfTable_NoFee)

        Return pdfTable
    End Function

    Protected Function CurrencyFormat(amt As Decimal) As String
        Dim strAmt As String
        strAmt = FormatCurrency(amt)

        If strAmt.Contains("(") Then
            strAmt = strAmt.Replace("($", "-$").Replace(")", "")
        Else
            strAmt = strAmt
        End If

        Return strAmt
    End Function
    Protected Function GetEmptyRow(rHeight As Integer) As PdfPCell
        Dim epdfCell As New PdfPCell()
        epdfCell.BorderWidth = 0
        epdfCell.MinimumHeight = rHeight
        Return epdfCell
    End Function
    Protected Function SetCellFormat(ByRef pdfcell As PdfPCell)

        pdfcell.BorderColor = New BaseColor(169, 169, 169)
        pdfcell.BorderWidth = 1
        pdfcell.PaddingTop = 2
        pdfcell.PaddingBottom = 3
        pdfcell.PaddingLeft = 5
        pdfcell.PaddingRight = 3

        Return pdfcell
    End Function
    Protected Function SetCellFormat_Contact(ByRef pdfcell As PdfPCell)

        pdfcell.PaddingTop = 2
        pdfcell.PaddingBottom = 2
        pdfcell.PaddingLeft = 2
        pdfcell.PaddingRight = 2
        Return pdfcell

    End Function
    Protected Sub ApplyBorder(ByRef pdfDoc As Document, ByRef pdfWrite As PdfWriter)

        Dim content As PdfContentByte
        Dim rect As New Rectangle(pdfDoc.PageSize)
        Dim BordClr As New BaseColor(0, 144, 148)

        content = pdfWrite.DirectContent
        rect.Left += pdfDoc.LeftMargin
        rect.Right -= pdfDoc.RightMargin
        rect.Top -= pdfDoc.TopMargin
        rect.Bottom += pdfDoc.BottomMargin
        content.SetLineWidth(2)
        content.SetColorStroke(BordClr)
        content.Rectangle(rect.Left, rect.Bottom, rect.Width, rect.Height)
        content.Stroke()

    End Sub
#End Region
    Protected Sub EnableDisableDiv(Mode As String)
        divPaymentDetails.Visible = False
        divExtraCharge.Visible = False
        divBillingNotes.Visible = False
        divViewBillingFee.Visible = False
        divCompleteEOM.Visible = False
        divDownloadReport.Visible = False
        divGenerateSnapshot.Visible = False
        If (Mode = "PaymentDetails") Then
            divPaymentDetails.Visible = True
        End If
        If (Mode = "ExtraCharge") Then
            divExtraCharge.Visible = True
        End If
        If (Mode = "BillingNotes") Then
            divBillingNotes.Visible = True
        End If
        If (Mode = "BillingFee") Then
            divViewBillingFee.Visible = True
        End If
        If (Mode = "CompleteEOM") Then
            divCompleteEOM.Visible = True
        End If
        If (Mode = "DownloadReport") Then
            divDownloadReport.Visible = True
        End If
        If (Mode = "GenerateSnapshot") Then
            divGenerateSnapshot.Visible = True
        End If
    End Sub
    Protected Sub UpdateProcessLog(Mode As String)

        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtProcessLog As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_Snapshot_ProcessLog"
            cmd.Parameters.AddWithValue("@Mode", Mode)
            cmd.Parameters.AddWithValue("@SnapshotMonth", ddlSnapshotMonth.SelectedValue.Split(";")(0).ToString())
            cmd.Parameters.AddWithValue("@SnapshotYear", ddlSnapshotMonth.SelectedValue.Split(";")(1).ToString())
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtProcessLog)

            SetButtonVisibility()

        Catch ex As Exception
            LogPageError("UpdateProcessLog", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Protected Sub ExportToCSV(dt As DataTable, FileName As String)

        Try
            Response.Clear()
            Response.Buffer = True
            Response.AddHeader("content-disposition", "attachment;filename=" & FileName)
            Response.Charset = ""
            Response.ContentType = "application/text"

            Response.Output.Write(SharedFunctions.ExportToCSVWOQ(dt))
            Response.Flush()
            Response.SuppressContent = True
            Response.SuppressContent = True
            HttpContext.Current.ApplicationInstance.CompleteRequest()
        Catch ex As Exception
            LogPageError("ExportToCSV", ex.Message)
        End Try
    End Sub
    Private Function ImportCSV(ByVal FilePath As String) As DataTable

        Dim dtInputFile As DataTable = New DataTable()
        Dim row As DataRow

        Using MyReader As New Microsoft.VisualBasic.FileIO.TextFieldParser(FilePath)
            MyReader.TextFieldType = FileIO.FieldType.Delimited
            MyReader.CommentTokens = New String() {""}
            MyReader.Delimiters = New String() {","}
            MyReader.HasFieldsEnclosedInQuotes = True
            Dim iRow As Integer = 0
            Dim currentRow As String()
            While Not MyReader.EndOfData
                currentRow = MyReader.ReadFields()
                If iRow = 0 Then
                    For Each s As String In currentRow
                        dtInputFile.Columns.Add(New DataColumn(s))
                    Next
                Else
                    row = dtInputFile.NewRow()
                    row.ItemArray = currentRow
                    dtInputFile.Rows.Add(row)
                End If
                iRow = iRow + 1
            End While
        End Using
        Return dtInputFile
    End Function

    Private Function ImportCSVold(ByVal FilePath As String) As DataTable

        Dim SR As StreamReader = New StreamReader(FilePath)
        Dim line As String = SR.ReadLine()
        Dim strArray As String() = line.Split(","c)
        Dim dtInputFile As DataTable = New DataTable()
        Dim row As DataRow

        For Each s As String In strArray
            dtInputFile.Columns.Add(New DataColumn(s))
        Next

        Do
            line = SR.ReadLine
            If Not line = String.Empty Then
                row = dtInputFile.NewRow()
                row.ItemArray = line.Split(","c)
                dtInputFile.Rows.Add(row)
            Else
                Exit Do
            End If
        Loop
        Return dtInputFile
    End Function

    Protected Sub btnCreateSnapshotFiles_Click(sender As Object, e As EventArgs)
        GetSnapshotDetails(False)
        UpdateProcessLog("UpdateGenerateSnapshotsFlag")
    End Sub
    Protected Sub btnSyncSnapshot_Click(sender As Object, e As EventArgs)

        GetSnapshotDetails(True)
        UpdateProcessLog("UpdateSyncSnapshotFlag")

        Dim Sql As String = ""
        Dim cmd As New SqlCommand()
        Dim lastDayOfLastMonth = Date.Today.AddDays(-Date.Today.Day)
        Dim firstDayOfLastMonth = lastDayOfLastMonth.AddDays(1 - Date.DaysInMonth(lastDayOfLastMonth.Year, lastDayOfLastMonth.Month))

        Try
            Sql = "DELETE FROM tblMonthlyReportCreation; INSERT INTO tblMonthlyReportCreation(RunDate, StartDate, EndDate, MVA) VALUES('" & DateTime.Now.ToShortDateString() & "','" & firstDayOfLastMonth & "','" & lastDayOfLastMonth & "', 0) "

            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()

        Catch ex As Exception
            LogPageError("btnSyncSnapshot MonthEndSchedule", ex.Message)
        Finally
            cmd.Connection.Close()
        End Try

    End Sub

End Class