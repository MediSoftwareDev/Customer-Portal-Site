
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Web.UI.WebControls
Imports OfficeOpenXml


Public Class ChargeRateTickets
    Inherits System.Web.UI.Page

    Dim dtExport As New DataTable()
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Then
            ' Allow Page Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        lbExportExcel.Visible = False

        If Page.IsPostBack = False Then
            lbError.Text = ""
            lbSuccess.Text = ""
            ViewState("SortDirection") = "SeqID Desc"
            LoadChargeRateList()
        End If

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As System.EventArgs) Handles btnSearch.Click
        LoadChargeRateList()
    End Sub

    Protected Sub btnClearFilter_Click(sender As Object, e As System.EventArgs) Handles btnClearFilter.Click
        txtSearch.Text = ""
        ddlFileStatus.SelectedIndex = 0
        txtFromDate.Text = ""
        txtToDate.Text = ""
        LoadChargeRateList()
    End Sub

    Protected Sub LoadChargeRateList()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtChargeRates As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spChargeRates_GetTickets"
            cmd.Parameters.AddWithValue("@CompanyName", txtSearch.Text.ToString())
            cmd.Parameters.AddWithValue("@FileStatus", ddlFileStatus.SelectedValue.ToString())
            cmd.Parameters.AddWithValue("@FromDate", txtFromDate.Text.ToString())
            cmd.Parameters.AddWithValue("@ToDate", txtToDate.Text.ToString())
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtChargeRates)

            Dim dataView As New DataView(dtChargeRates)
            If IsNothing(ViewState("SortDirection")) = False Then
                dataView.Sort = ViewState("SortDirection").ToString()
            End If

            If dtChargeRates.Rows.Count > 0 Then

                lbExportExcel.Visible = True

                'Create datatable of files to display to user
                dtExport.Columns.Add("CompanyCode")
                dtExport.Columns.Add("CompanyName")
                dtExport.Columns.Add("FileName")
                dtExport.Columns.Add("UploadedDate")
                dtExport.Columns.Add("ActionBy")
                dtExport.Columns.Add("ActionDate")
                dtExport.Columns.Add("FileStatus")

                Dim dtExportSource As New DataTable()
                Dim dr As DataRow
                dtExportSource = dataView.ToTable()
                For i = 0 To dtExportSource.Rows.Count - 1
                    dr = dtExport.NewRow()
                    dr("CompanyCode") = dtExportSource.Rows(i).Item("AccessCode").ToString()
                    dr("CompanyName") = dtExportSource.Rows(i).Item("DisplayCompanyName").ToString()
                    dr("FileName") = dtExportSource.Rows(i).Item("FileName").ToString()
                    dr("UploadedDate") = dtExportSource.Rows(i).Item("FileUploadedDate").ToString()
                    dr("ActionBy") = dtExportSource.Rows(i).Item("FileLastActionBy").ToString()
                    dr("ActionDate") = dtExportSource.Rows(i).Item("FileLastActionDate").ToString()
                    dr("FileStatus") = dtExportSource.Rows(i).Item("FileStatusDesc").ToString()
                    dtExport.Rows.Add(dr)
                Next
            End If

            Session("dtExportExcel") = dtExport

            gvChargeRates.DataSource = dataView
            gvChargeRates.DataBind()
            'End If

        Catch ex As Exception
            LogPageError("LoadChargeRatesGrid", ex.Message, 0)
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
                lbError.Text = file.Name.Replace(",", "") & " - File not available for download."
            End If

        Catch ex As Exception
            LogPageError("Download Command", ex.Message, 5)
        End Try

    End Sub

    Protected Sub gvChargeRates_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvChargeRates.PageIndexChanging
        gvChargeRates.PageIndex = e.NewPageIndex
        LoadChargeRateList()
    End Sub

    Protected Sub gvChargeRates_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvChargeRates.Sorting

        Dim direction As String

        If ViewState("SortDirection").ToString.Contains("ASC") Then
            direction = "DESC"
        Else
            direction = "ASC"
        End If

        ViewState("SortDirection") = e.SortExpression & " " & direction

        LoadChargeRateList()

    End Sub


    Protected Sub gvChargeRates_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        'Set the edit index.
        gvChargeRates.EditIndex = e.NewEditIndex
        LoadChargeRateList()
    End Sub

    Protected Sub gvChargeRates_RowCancelEdit(ByVal sender As Object, ByVal e As EventArgs)
        'Set the edit index.
        gvChargeRates.EditIndex = -1
        LoadChargeRateList()
    End Sub

    Protected Sub gvChargeRates_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvChargeRates.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then

                ' Get the status value from the DataItem
                Dim status As String = DataBinder.Eval(e.Row.DataItem, "FileStatus").ToString()
                ' Find the Edit button (assuming CommandField or ButtonField with CommandName="Edit")
                Dim editButton As LinkButton = CType(e.Row.Cells(0).Controls.OfType(Of Control)().FirstOrDefault(Function(c) TypeOf c Is LinkButton AndAlso CType(c, LinkButton).CommandName = "Edit"), LinkButton)

                If editButton IsNot Nothing AndAlso status = "3" Then
                    editButton.Enabled = False
                    editButton.ForeColor = System.Drawing.Color.Gray
                    editButton.ToolTip = "Editing disabled for Completed records"
                ElseIf editButton IsNot Nothing AndAlso status = "4" Then
                    editButton.Enabled = False
                    editButton.ForeColor = System.Drawing.Color.Gray
                    editButton.ToolTip = "Editing disabled for Invalid records"
                End If
            End If
        Catch ex As Exception
            LogPageError("Row Bound", ex.Message, 0)
        Finally
            ' no code
        End Try
    End Sub

    Protected Sub gvChargeRates_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)

        Dim cmd As New SqlCommand()
        Dim FileStatus As Int16
        Dim Row As GridViewRow
        Dim SeqID As String

        Dim ddlFileStatus As DropDownList

        Row = gvChargeRates.Rows(e.RowIndex)
        ddlFileStatus = Row.Cells(8).Controls(1)

        Try
            SeqID = e.NewValues("SeqID").ToString
            FileStatus = ddlFileStatus.SelectedValue.ToString

            'Build SQL query
            Dim SB As New StringBuilder
            SB.Append("Update tblChargeRateChangeTickets SET FileStatus = " & FileStatus)
            SB.Append(", FileLastActionDate = getdate() ")
            SB.Append(", FileLastActionBy = '" & Session("UserName") & "' ")
            SB.Append(" Where SeqID=" & SeqID & ";")

            cmd.CommandType = CommandType.Text
            cmd.CommandText = SB.ToString
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()

            gvChargeRates.EditIndex = -1
            LoadChargeRateList()

        Catch ex As Exception
            LogPageError("Row Updating", ex.Message, 6)
        Finally
            cmd.Connection.Close()
            cmd.Dispose()
        End Try
    End Sub


    Protected Sub lbExportExcel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbExportExcel.Click

        Try
            ExportToExcel("ChargeRateChangeForm.xlsx")
        Catch ex As Exception
            LogPageError("ExportExcel", ex.Message, 0)
        End Try
    End Sub

    Private Sub ExportToExcel(ByVal strFileName As String)

        Dim dtChargeRates As DataTable = TryCast(Session("dtExportExcel"), DataTable)


        ''This export method uses the EPPlus open source library (see references)
        Dim excel As ExcelPackage = New ExcelPackage()
        Dim workSheet = excel.Workbook.Worksheets.Add(ddlFileStatus.SelectedItem.Text.ToString())
        Dim totalCols = dtChargeRates.Columns.Count
        Dim totalRows = dtChargeRates.Rows.Count
        For col = 1 To totalCols
            workSheet.Cells(1, col).Value = (dtChargeRates.Columns(col - 1).ColumnName.ToString())
        Next
        For row = 1 To totalRows
            For col = 0 To totalCols - 1
                workSheet.Cells(row + 1, col + 1).Value = dtChargeRates.Rows(row - 1)(col)
            Next
        Next

        workSheet.Cells("A1:G1").Style.Font.Bold = True


        workSheet.Cells("A1:G1").Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center

        workSheet.Cells("A1:G" & totalRows + 1).Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin
        workSheet.Cells("A1:G" & totalRows + 1).Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin
        workSheet.Cells("A1:G" & totalRows + 1).Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin
        workSheet.Cells("A1:G" & totalRows + 1).Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin

        workSheet.Cells.AutoFitColumns()

        Dim memoryStream As New MemoryStream()
        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        Response.AddHeader("content-disposition", "attachment;  filename=" & strFileName)
        excel.SaveAs(memoryStream)
        memoryStream.WriteTo(Response.OutputStream)
        Response.Flush()
        Response.End()

    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String, ErrorLine As Integer)
        SharedFunctions.LogError("ChargeRateTickets.aspx - " & Location, ErrorMessage)

        If ErrorLine = 1 Then
            lbError.Text = "An error occurred during the upload of file to Medicount. Please try again later. Medicount support personnel have been notified of the issue."
        ElseIf ErrorLine = 2 Then
            lbError.Text = "An error occurred during the logging of the upload. The file was successfully uploaded to Medicount. Medicount support personnel have been notified of the issue."
        ElseIf ErrorLine = 3 Then
            lbError.Text = "An error occurred during the notification of Medicount staff of the upload. The file was successfully uploaded to Medicount. Medicount support personnel have been notified of the issue."
        ElseIf ErrorLine = 4 Then
            lbError.Text = "An error occurred during the notification of Client staff of the upload. The file was successfully uploaded to Medicount. Medicount support personnel have been notified of the issue."
        ElseIf ErrorLine = 5 Then
            lbError.Text = "An error occurred during the download of the file. Medicount support personnel have been notified of the issue."
        ElseIf ErrorLine = 6 Then
            lbError.Text = "An error occurred during the updating the status of the file. Medicount support personnel have been notified of the issue."
        Else
            lbError.Text = "An error occurred during page setup. Medicount support personnel have been notified of the issue."

        End If
        'Response.Redirect("~/Error.aspx")
    End Sub

End Class