
Imports System.Data.SqlClient
Imports System.IO
Imports System.Web.UI.DataVisualization.Charting
Imports iTextSharp.text 'Core PDF Text Functionalities
Imports iTextSharp.text.pdf 'PDF Content


Public Class Dashboard
    Inherits System.Web.UI.Page

    Dim dtLevelOfService As New DataTable
    Dim dtEMSBilling As New DataTable


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Or Session("SecRole") = "User" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = "False" Then
            ddlVersion.SelectedValue = "DOE"
            LoadLevelOfService()
            LoadEMSBilling()
            LoadEMSBillingChart()
        End If

    End Sub

    Protected Sub LoadLevelOfService()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Try
            cmd.CommandType = CommandType.StoredProcedure
            If ddlVersion.SelectedValue = "DOE" Then
                cmd.CommandText = "spDashboard_DOE_LevelOfService"
                lbLevelOfService.Text = "Level Of Service by Date of Entry - 24 Month Detail"
            Else
                cmd.CommandText = "spDashboard_DOS_LevelOfService"
                lbLevelOfService.Text = "Level Of Service by Date of Service - 24 Month Detail"
            End If
            cmd.Parameters.Add("@ClientID", SqlDbType.Int).Value = Session("CurrentCompanyID")
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtLevelOfService)
            Session("dtLevelOfService") = dtLevelOfService ' Used for PDF Export

            'Clear grid of previous values
            If gvLevelOfService12.Rows.Count > 0 Then
                gvLevelOfService12.DataSource = Nothing
                gvLevelOfService12.DataBind()
            End If
            If gvLevelOfService24.Rows.Count > 0 Then
                gvLevelOfService24.DataSource = Nothing
                gvLevelOfService24.DataBind()
            End If

            'Load 1-12 month grid
            If dtLevelOfService.Rows.Count > 0 Then
                gvLevelOfService12.DataSource = dtLevelOfService
                gvLevelOfService12.DataBind()
                'Load 13-24 month grid
                gvLevelOfService24.DataSource = dtLevelOfService
                gvLevelOfService24.DataBind()
            Else
                lblevelOfService12.Visible = True
                lbEMSBilling12.Visible = True
            End If

        Catch ex As Exception
            LogPageError("LoadLevelOfService", ex.Message)
        Finally
            adapter.Dispose()
            dtLevelOfService.Dispose()
        End Try

    End Sub

    Protected Sub LoadEMSBilling()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Try
            cmd.CommandType = CommandType.StoredProcedure
            If ddlVersion.SelectedValue = "DOE" Then
                cmd.CommandText = "spDashboard_DOE_EMSBilling"
                lbEMSBilling.Text = "EMS Billing by Date of Entry - 24 Month Activity"
            Else
                cmd.CommandText = "spDashboard_DOS_EMSBilling"
                lbEMSBilling.Text = "EMS Billing by Date of Service - 24 Month Activity"
            End If
            cmd.Parameters.Add("@ClientID", SqlDbType.Int).Value = Session("CurrentCompanyID")
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtEMSBilling)
            Session("dtEMSBilling") = dtEMSBilling ' Used for PDF Export

            'Clear grid of previous values
            If gvEMSBilling12.Rows.Count > 0 Then
                gvEMSBilling12.DataSource = Nothing
                gvEMSBilling12.DataBind()
            End If
            If gvEMSBilling24.Rows.Count > 0 Then
                gvEMSBilling24.DataSource = Nothing
                gvEMSBilling24.DataBind()
            End If

            'Load 1-12 month grid
            If dtEMSBilling.Rows.Count > 0 Then
                gvEMSBilling12.DataSource = dtEMSBilling
                gvEMSBilling12.DataBind()
                'Load 13-24 month grid
                gvEMSBilling24.DataSource = dtEMSBilling
                gvEMSBilling24.DataBind()
            End If

        Catch ex As Exception
            LogPageError("LoadEMSBilling", ex.Message)
        Finally
            adapter.Dispose()
            dtEMSBilling.Dispose()
        End Try

    End Sub

    Protected Sub LoadEMSBillingChart()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dsChart As New DataSet

        Try
            cmd.CommandType = CommandType.StoredProcedure
            If ddlVersion.SelectedValue = "DOE" Then
                cmd.CommandText = "spDashboard_DOE_EMSBillingChart"
                EMSBillingChart.Titles(0).Text = "EMS Billing by Date of Entry - 12 Month Activity"
            Else
                cmd.CommandText = "spDashboard_DOS_EMSBillingChart"
                EMSBillingChart.Titles(0).Text = "EMS Billing by Date of Service - 12 Month Activity"
            End If
            cmd.Parameters.Add("@ClientID", SqlDbType.Int).Value = Session("CurrentCompanyID")
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dsChart)

            EMSBillingChart.DataSource = dsChart

            'Configure chart area
            EMSBillingChart.ChartAreas(0).AxisX.Interval = 1
            EMSBillingChart.ChartAreas(0).AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray
            EMSBillingChart.ChartAreas(0).AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray
            EMSBillingChart.ChartAreas(0).AxisX.LabelStyle.Angle = -90
            EMSBillingChart.ChartAreas(0).AxisY.LabelStyle.Format = "$###,###,##0"


            'Configure Charge line
            EMSBillingChart.Series("Charge").IsValueShownAsLabel = True
            EMSBillingChart.Series("Charge").Label = "#VALY{$###,##0}"
            EMSBillingChart.Series("Charge").Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
            EMSBillingChart.Series("Charge").Color = Drawing.Color.Red
            EMSBillingChart.Series("Charge").MarkerStyle = MarkerStyle.Diamond
            EMSBillingChart.Series("Charge").MarkerSize = 8
            EMSBillingChart.Series("Charge").XValueMember = dsChart.Tables(0).Columns("Date").ToString
            EMSBillingChart.Series("Charge").YValueMembers = dsChart.Tables(0).Columns("Charge").ToString


            'Configure Revenue line
            EMSBillingChart.Series("Revenue").IsValueShownAsLabel = True
            EMSBillingChart.Series("Revenue").Label = "#VALY{$###,##0}"
            EMSBillingChart.Series("Revenue").Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
            EMSBillingChart.Series("Revenue").Color = Drawing.Color.Green
            EMSBillingChart.Series("Revenue").MarkerStyle = MarkerStyle.Diamond
            EMSBillingChart.Series("Revenue").MarkerSize = 8
            EMSBillingChart.Series("Revenue").XValueMember = dsChart.Tables(0).Columns("Date").ToString()
            EMSBillingChart.Series("Revenue").YValueMembers = dsChart.Tables(0).Columns("Revenue").ToString()


            'Bind data to control
            EMSBillingChart.DataBind()

        Catch ex As Exception
            LogPageError("LoadEMSBillingChart", ex.Message)
        Finally
            adapter.Dispose()
            dsChart.Dispose()
        End Try

    End Sub

    Protected Sub ddlVersion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlVersion.SelectedIndexChanged
        LoadLevelOfService()
        LoadEMSBilling()
        LoadEMSBillingChart()
    End Sub

    'Change name of column from Total12 to Total
    Protected Sub gvLevelOfService12_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvLevelOfService12.DataBound
        Me.gvLevelOfService12.HeaderRow.Cells(25).Text = "Total"
    End Sub


    'Hide columns 13-24,26,27
    Protected Sub gvLevelOfService12_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvLevelOfService12.RowDataBound
        e.Row.Cells(13).Visible = False
        e.Row.Cells(14).Visible = False
        e.Row.Cells(15).Visible = False
        e.Row.Cells(16).Visible = False
        e.Row.Cells(17).Visible = False
        e.Row.Cells(18).Visible = False
        e.Row.Cells(19).Visible = False
        e.Row.Cells(20).Visible = False
        e.Row.Cells(21).Visible = False
        e.Row.Cells(22).Visible = False
        e.Row.Cells(23).Visible = False
        e.Row.Cells(24).Visible = False
        e.Row.Cells(26).Visible = False
        e.Row.Cells(27).Visible = False
        e.Row.Cells(28).Visible = False
    End Sub


    'Change name of column from Total24 to Total
    Protected Sub gvLevelOfService24_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvLevelOfService24.DataBound
        Me.gvLevelOfService24.HeaderRow.Cells(26).Text = "Total"
    End Sub


    'Hide columns 1-12,25,27
    Protected Sub gvLevelOfService24_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvLevelOfService24.RowDataBound
        e.Row.Cells(1).Visible = False
        e.Row.Cells(2).Visible = False
        e.Row.Cells(3).Visible = False
        e.Row.Cells(4).Visible = False
        e.Row.Cells(5).Visible = False
        e.Row.Cells(6).Visible = False
        e.Row.Cells(7).Visible = False
        e.Row.Cells(8).Visible = False
        e.Row.Cells(9).Visible = False
        e.Row.Cells(10).Visible = False
        e.Row.Cells(11).Visible = False
        e.Row.Cells(12).Visible = False
        e.Row.Cells(25).Visible = False
        e.Row.Cells(27).Visible = False
        e.Row.Cells(28).Visible = False
    End Sub


    'Change name of column from Total12 to Total
    Protected Sub gvEMSBilling12_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvEMSBilling12.DataBound
        Me.gvEMSBilling12.HeaderRow.Cells(25).Text = "Total"
    End Sub


    'Hide columns 13-24,26,27
    Protected Sub gvEMSBilling12_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvEMSBilling12.RowDataBound
        e.Row.Cells(13).Visible = False
        e.Row.Cells(14).Visible = False
        e.Row.Cells(15).Visible = False
        e.Row.Cells(16).Visible = False
        e.Row.Cells(17).Visible = False
        e.Row.Cells(18).Visible = False
        e.Row.Cells(19).Visible = False
        e.Row.Cells(20).Visible = False
        e.Row.Cells(21).Visible = False
        e.Row.Cells(22).Visible = False
        e.Row.Cells(23).Visible = False
        e.Row.Cells(24).Visible = False
        e.Row.Cells(26).Visible = False
        e.Row.Cells(27).Visible = False
        e.Row.Cells(28).Visible = False
    End Sub


    'Change name of column from Total24 to Total
    Protected Sub gvEMSBilling24_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvEMSBilling24.DataBound
        Me.gvEMSBilling24.HeaderRow.Cells(26).Text = "Total"
    End Sub


    'Hide columns 1-12,25,27
    Protected Sub gvEMSBilling24_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvEMSBilling24.RowDataBound
        e.Row.Cells(1).Visible = False
        e.Row.Cells(2).Visible = False
        e.Row.Cells(3).Visible = False
        e.Row.Cells(4).Visible = False
        e.Row.Cells(5).Visible = False
        e.Row.Cells(6).Visible = False
        e.Row.Cells(7).Visible = False
        e.Row.Cells(8).Visible = False
        e.Row.Cells(9).Visible = False
        e.Row.Cells(10).Visible = False
        e.Row.Cells(11).Visible = False
        e.Row.Cells(12).Visible = False
        e.Row.Cells(25).Visible = False
        e.Row.Cells(27).Visible = False
        e.Row.Cells(28).Visible = False
    End Sub


    Protected Sub lbExportLevelOfService_Click(sender As Object, e As EventArgs) Handles lbExportLevelOfService.Click

        Dim ReportURL As String, ReportName As String, Parameters As String

        Try
            If ddlVersion.SelectedValue = "DOE" Then
                ReportName = "DashboardLevelofServicebyDOE_Excel"
            Else
                ReportName = "DashboardLevelofServicebyDOS_Excel"
            End If

            ReportURL = "%2f" & ReportName & "&rs:Command=Render&CompanyID=" & Session("CurrentCompanyID").ToString & "&rs:Format=Excel"
            SharedFunctions.BuildReportURL(ReportName, ReportURL, "Excel")

            Parameters = "CompanyID=" & Session("CurrentCompanyID").ToString
            SharedFunctions.LogReportExecution(ReportName, Parameters, "Excel", 0)
        Catch ex As Exception
            LogPageError("ExportLevelOfService", ex.Message)
        End Try
    End Sub

    Protected Sub lbExportEMSBilling_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbExportEMSBilling.Click

        Dim ReportURL As String, ReportName As String, Parameters As String

        Try
            If ddlVersion.SelectedValue = "DOE" Then
                ReportName = "DashboardEMSBillingbyDOE_Excel"
            Else
                ReportName = "DashboardEMSBillingbyDOS_Excel"
            End If

            ReportURL = "%2f" & ReportName & "&rs:Command=Render&CompanyID=" & Session("CurrentCompanyID").ToString & "&rs:Format=Excel"
            SharedFunctions.BuildReportURL(ReportName, ReportURL, "Excel")

            Parameters = "CompanyID=" & Session("CurrentCompanyID").ToString
            SharedFunctions.LogReportExecution(ReportName, Parameters, "Excel", 0)

        Catch ex As Exception
            LogPageError("ExportEMSBilling", ex.Message)
        End Try
    End Sub

    Protected Sub lbExportChart_Click(sender As Object, e As EventArgs) Handles lbExportChart.Click
        ExportChart()
    End Sub

    Protected Sub lnkExportAllToPDF_Click(sender As Object, e As EventArgs) Handles lnkExportAllToPDF.Click
        dtEMSBilling = Session("dtEMSBilling")
        dtLevelOfService = Session("dtLevelOfService")
        GenerateDashboardPDF()
    End Sub


    Protected Sub GenerateDashboardPDF()
        Dim strFileName As String
        Dim strCompCode As String
        Dim strCompanyName As String
        strCompCode = Session("CurrentCompanyNumber")
        strCompanyName = Session("CurrentCompanyName")

        If ddlVersion.SelectedValue = "DOE" Then
            strFileName = "EMSBillingChartByDateOfEntry_" & strCompanyName & "_" & Now().ToString("yyyyMMdd") & ".pdf"
        Else
            strFileName = "EMSBillingChartByDateOfService_" & strCompanyName & "_" & Now().ToString("yyyyMMdd") & ".pdf"
        End If

        Dim pdfDoc As New Document(PageSize.A4, 10, 10, 13, 13)
        Dim pdfWrite As PdfWriter = PdfWriter.GetInstance(pdfDoc, Response.OutputStream)
        pdfDoc.Open()
        GeneratePdf(pdfDoc, pdfWrite)
        pdfDoc.Close()
        Response.ContentType = "application/pdf"
        Response.AddHeader("content-disposition", "attachment;filename=" & strFileName)
        Response.Cache.SetCacheability(HttpCacheability.NoCache)
        Response.Write(pdfDoc)
        Response.End()

    End Sub

    Protected Sub GeneratePdf(ByRef pdfDoc As Document, ByRef pdfWrite As PdfWriter)

        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell
        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 98.0F
        tableLayout.SetWidthPercentage(New Single() {600}, PageSize.A4)
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 4
        pdfContent.DefaultCell.Border = Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetLogo())

        ' For Transport
        Dim transportHdr As New PdfPCell()
        transportHdr.BorderWidth = 0
        Dim p As New Paragraph(lbLevelOfService.Text, FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, New BaseColor(0, 144, 148)))
        p.Alignment = Element.ALIGN_CENTER
        transportHdr.AddElement(p)
        pdfContent.AddCell(transportHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        ' For Tranport counts
        Dim pdfTransportMain As New PdfPTable(1)
        Dim pdfTransport As New PdfPTable(1)
        pdfTransportMain.DefaultCell.Border = Rectangle.NO_BORDER
        pdfTransportMain.HorizontalAlignment = Rectangle.ALIGN_CENTER
        pdfTransportMain.WidthPercentage = 95.0F
        pdfTransport = GetPdfTableForTransports() ' Get Transport Grid Details
        pdfTransportMain.AddCell(pdfTransport)
        pdfContent.AddCell(pdfTransportMain)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        ' For Revenue Header
        Dim revenueHdr As New PdfPCell()
        revenueHdr.BorderWidth = 0
        Dim pRevenue As New Paragraph(lbEMSBilling.Text, FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, New BaseColor(0, 144, 148)))
        pRevenue.Alignment = Element.ALIGN_CENTER
        revenueHdr.AddElement(pRevenue)
        pdfContent.AddCell(revenueHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        ' For Revenue counts
        Dim pdfRevenueMain As New PdfPTable(1)
        Dim pdfRevenue As New PdfPTable(1)
        pdfRevenueMain.DefaultCell.Border = Rectangle.NO_BORDER
        pdfRevenueMain.HorizontalAlignment = Rectangle.ALIGN_CENTER
        pdfRevenueMain.WidthPercentage = 95.0F
        pdfRevenue = GetPdfTableForRevenue() ' Get Revenue Grid Details
        pdfRevenueMain.AddCell(pdfRevenue)
        pdfContent.AddCell(pdfRevenueMain)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        Dim stream As MemoryStream = New MemoryStream
        LoadEMSBillingChart()
        EMSBillingChart.SaveImage(stream, ChartImageFormat.Png)
        Dim chartImage As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(stream.GetBuffer)
        chartImage.SetAbsolutePosition(0, 0)
        chartImage.ScaleAbsoluteHeight(350)
        chartImage.ScaleAbsoluteWidth(500)

        Dim pdfBlankCell As New PdfPCell()
        pdfBlankCell.Border = Rectangle.NO_BORDER
        Dim pdfChart As New PdfPTable(New Single() {1, 15, 1})
        pdfChart.DefaultCell.Border = Rectangle.NO_BORDER
        pdfChart.HorizontalAlignment = Rectangle.ALIGN_CENTER
        pdfChart.AddCell(pdfBlankCell)
        pdfChart.AddCell(chartImage)
        pdfChart.AddCell(pdfBlankCell)
        pdfContent.AddCell(pdfChart)

        tableLayout.AddCell(pdfContent)
        pdfDoc.Add(tableLayout)

    End Sub

    Public Shared Function ResizeImage(ByVal InputImage As System.Drawing.Image) As System.Drawing.Image
        Return New System.Drawing.Bitmap(InputImage, New System.Drawing.Size(64, 64))
    End Function

    Protected Function GetPdfTableForTransports() As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 6

        Dim fntTitle As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.BOLD, BaseColor.BLACK)
        Dim fntContent As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.BOLD, BaseColor.BLACK)

        Dim transportCell As New PdfPCell()
        transportCell.BorderWidth = 0
        transportCell.PaddingLeft = 1
        transportCell.PaddingRight = 1
        transportCell.AddElement(GetTransportData("12", fntContent, fntTitle, fntContentBold))
        pdfContent.AddCell(transportCell)

        pdfContent.AddCell(GetEmptyRow(2))

        Dim transportPrior As New PdfPCell()
        transportPrior.BorderWidth = 0
        Dim ptransport As New Paragraph("   * Current month totals include through prior day.", FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.BOLD, New BaseColor(0, 144, 148)))
        ptransport.Alignment = Element.ALIGN_LEFT
        transportPrior.AddElement(ptransport)
        pdfContent.AddCell(transportPrior)

        pdfContent.AddCell(GetEmptyRow(2))

        transportCell = New PdfPCell()
        transportCell.BorderWidth = 0
        transportCell.PaddingLeft = 1
        transportCell.PaddingRight = 1
        transportCell.AddElement(GetTransportData("24", fntContent, fntTitle, fntContentBold))
        pdfContent.AddCell(transportCell)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        Return pdfContent

    End Function
    Protected Function GetTransportData(strMode As String, fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(15)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        'Header Row

        Dim iCol As Int16
        For iCol = 0 To 26
            If iCol = 0 Then 'Header
                Cell = New PdfPCell(New Phrase(dtLevelOfService.Columns(iCol).ColumnName, fntTitle))
                Cell.Colspan = 2
                Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                Cell.BackgroundColor = New BaseColor(231, 230, 230)
                SetCellFormat(Cell)
                pdfTable.AddCell(Cell)
            ElseIf strMode = "12" And iCol > 0 And iCol < 13 Then '12 Months
                Cell = New PdfPCell(New Phrase(dtLevelOfService.Columns(iCol).ColumnName, fntTitle))
                Cell.Colspan = 1
                Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                Cell.BackgroundColor = New BaseColor(231, 230, 230)
                SetCellFormat(Cell)
                pdfTable.AddCell(Cell)
            ElseIf strMode = "24" And iCol > 12 And iCol < 25 Then '24 Months
                Cell = New PdfPCell(New Phrase(dtLevelOfService.Columns(iCol).ColumnName, fntTitle))
                Cell.Colspan = 1
                Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                Cell.BackgroundColor = New BaseColor(231, 230, 230)
                SetCellFormat(Cell)
                pdfTable.AddCell(Cell)
            ElseIf (strMode = "12" And iCol = 25) Or (strMode = "24" And iCol = 26) Then 'Total12
                Cell = New PdfPCell(New Phrase("Total", fntTitle))
                Cell.Colspan = 1
                Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                Cell.BackgroundColor = New BaseColor(231, 230, 230)
                SetCellFormat(Cell)
                pdfTable.AddCell(Cell)
            End If

        Next

        Dim iRow As Int16
        For iRow = 0 To 7
            For iCol = 0 To 26
                If iCol = 0 Then 'Header
                    Cell = New PdfPCell(New Phrase(dtLevelOfService.Rows(iRow)(iCol).ToString(), fntTotalContent))
                    Cell.Colspan = 2
                    Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                    SetCellFormat(Cell)
                    pdfTable.AddCell(Cell)
                ElseIf strMode = "12" And iCol > 0 And iCol < 13 Then '12 Months
                    Cell = New PdfPCell(New Phrase(dtLevelOfService.Rows(iRow)(iCol).ToString(), fntContent))
                    Cell.Colspan = 1
                    Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                    SetCellFormat(Cell)
                    pdfTable.AddCell(Cell)
                ElseIf strMode = "24" And iCol > 12 And iCol < 25 Then '24 Months
                    Cell = New PdfPCell(New Phrase(dtLevelOfService.Rows(iRow)(iCol).ToString(), fntContent))
                    Cell.Colspan = 1
                    Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                    SetCellFormat(Cell)
                    pdfTable.AddCell(Cell)
                ElseIf (strMode = "12" And iCol = 25) Or (strMode = "24" And iCol = 26) Then 'Total12
                    Cell = New PdfPCell(New Phrase(dtLevelOfService.Rows(iRow)(iCol).ToString(), fntTotalContent))
                    Cell.Colspan = 1
                    Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                    SetCellFormat(Cell)
                    pdfTable.AddCell(Cell)
                End If
            Next
        Next

        Return pdfTable
    End Function

    Protected Function GetPdfTableForRevenue() As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 6

        Dim fntTitle As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.BOLD, BaseColor.BLACK)
        Dim fntContent As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.BOLD, BaseColor.BLACK)

        Dim revenueCell As New PdfPCell()
        revenueCell.BorderWidth = 0
        revenueCell.PaddingLeft = 1
        revenueCell.PaddingRight = 1
        revenueCell.AddElement(GetRevenueData("12", fntContent, fntTitle, fntContentBold))
        pdfContent.AddCell(revenueCell)

        pdfContent.AddCell(GetEmptyRow(2))

        Dim transportPrior As New PdfPCell()
        transportPrior.BorderWidth = 0
        Dim ptransport As New Paragraph("   * Current month totals include through prior day.", FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.BOLD, New BaseColor(0, 144, 148)))
        ptransport.Alignment = Element.ALIGN_LEFT
        transportPrior.AddElement(ptransport)
        pdfContent.AddCell(transportPrior)

        pdfContent.AddCell(GetEmptyRow(2))

        revenueCell = New PdfPCell()
        revenueCell.BorderWidth = 0
        revenueCell.PaddingLeft = 1
        revenueCell.PaddingRight = 1
        revenueCell.AddElement(GetRevenueData("24", fntContent, fntTitle, fntContentBold))
        pdfContent.AddCell(revenueCell)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        Return pdfContent

    End Function
    Protected Function GetRevenueData(strMode As String, fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(58)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        'Header Row

        Dim iCol As Int16
        For iCol = 0 To 26
            If iCol = 0 Then 'Header
                Cell = New PdfPCell(New Phrase(dtEMSBilling.Columns(iCol).ColumnName, fntTitle))
                Cell.Colspan = 5
                Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                Cell.BackgroundColor = New BaseColor(231, 230, 230)
                SetCellFormat(Cell)
                pdfTable.AddCell(Cell)
            ElseIf strMode = "12" And iCol > 0 And iCol < 13 Then '12 Months
                Cell = New PdfPCell(New Phrase(dtEMSBilling.Columns(iCol).ColumnName, fntTitle))
                Cell.Colspan = 4
                Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                Cell.BackgroundColor = New BaseColor(231, 230, 230)
                SetCellFormat(Cell)
                pdfTable.AddCell(Cell)
            ElseIf strMode = "24" And iCol > 12 And iCol < 25 Then '24 Months
                Cell = New PdfPCell(New Phrase(dtEMSBilling.Columns(iCol).ColumnName, fntTitle))
                Cell.Colspan = 4
                Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                Cell.BackgroundColor = New BaseColor(231, 230, 230)
                SetCellFormat(Cell)
                pdfTable.AddCell(Cell)
            ElseIf (strMode = "12" And iCol = 25) Or (strMode = "24" And iCol = 26) Then 'Total12
                Cell = New PdfPCell(New Phrase("Total", fntTitle))
                Cell.Colspan = 5
                Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                Cell.BackgroundColor = New BaseColor(231, 230, 230)
                SetCellFormat(Cell)
                pdfTable.AddCell(Cell)
            End If

        Next

        Dim iRow As Int16
        For iRow = 0 To 4
            For iCol = 0 To 26
                If iCol = 0 Then 'Header
                    Cell = New PdfPCell(New Phrase(dtEMSBilling.Rows(iRow)(iCol).ToString(), fntTotalContent))
                    Cell.Colspan = 5
                    Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                    SetCellFormat(Cell)
                    pdfTable.AddCell(Cell)
                ElseIf strMode = "12" And iCol > 0 And iCol < 13 Then '12 Months
                    Cell = New PdfPCell(New Phrase(dtEMSBilling.Rows(iRow)(iCol).ToString(), fntContent))
                    Cell.Colspan = 4
                    Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                    SetCellFormat(Cell)
                    pdfTable.AddCell(Cell)
                ElseIf strMode = "24" And iCol > 12 And iCol < 25 Then '24 Months
                    Cell = New PdfPCell(New Phrase(dtEMSBilling.Rows(iRow)(iCol).ToString(), fntContent))
                    Cell.Colspan = 4
                    Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                    SetCellFormat(Cell)
                    pdfTable.AddCell(Cell)
                ElseIf (strMode = "12" And iCol = 25) Or (strMode = "24" And iCol = 26) Then 'Total12
                    Cell = New PdfPCell(New Phrase(dtEMSBilling.Rows(iRow)(iCol).ToString(), fntTotalContent))
                    Cell.Colspan = 5
                    Cell.HorizontalAlignment = Rectangle.ALIGN_LEFT
                    SetCellFormat(Cell)
                    pdfTable.AddCell(Cell)
                End If
            Next
        Next

        Return pdfTable
    End Function

    Protected Function SetCellFormat(ByRef pdfcell As PdfPCell)

        pdfcell.BorderColor = New BaseColor(169, 169, 169)
        pdfcell.BorderWidth = 1
        pdfcell.PaddingTop = 2
        pdfcell.PaddingBottom = 2
        pdfcell.PaddingLeft = 2
        pdfcell.PaddingRight = 2

        Return pdfcell
    End Function
    Protected Function GetEmptyRow(rHeight As Integer) As PdfPCell
        Dim epdfCell As New PdfPCell()
        epdfCell.BorderWidth = 0
        epdfCell.MinimumHeight = rHeight
        Return epdfCell
    End Function

    Protected Function GetLogo() As PdfPTable

        Dim img As Image
        img = Image.GetInstance(Server.MapPath("\Images\Logo.jpg"))
        img.ScaleAbsolute(160.0F, 45.0F)
        img.Alignment = Image.ALIGN_LEFT


        Dim pdfTable As New PdfPTable(2)
        pdfTable.PaddingTop = 4
        pdfTable.DefaultCell.Border = Rectangle.NO_BORDER

        'For Logo
        Dim Celllogo As New PdfPCell(img)
        Celllogo.Border = Rectangle.NO_BORDER
        pdfTable.AddCell(Celllogo)

        'For Content
        Dim pdfHdrTable As New PdfPTable(1)
        pdfHdrTable.DefaultCell.VerticalAlignment = PdfPCell.ALIGN_BOTTOM
        pdfHdrTable.DefaultCell.HorizontalAlignment = PdfPCell.ALIGN_LEFT

        Dim Cell As New PdfPCell()
        Cell = New PdfPCell(New Phrase(Session("CurrentCompanyNumber") & " - " & Session("CurrentCompanyName"), FontFactory.GetFont("Calibri", 10, iTextSharp.text.Font.BOLD, New BaseColor(0, 144, 148))))
        Cell.Border = Rectangle.NO_BORDER
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        pdfHdrTable.AddCell(Cell)
        Cell = New PdfPCell(New Phrase("Report Date :" + DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt"), FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.NORMAL, New BaseColor(0, 0, 0))))
        Cell.Border = Rectangle.NO_BORDER
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        pdfHdrTable.AddCell(Cell)

        pdfTable.AddCell(pdfHdrTable)
        pdfTable.DefaultCell.Colspan = 3
        Return pdfTable

    End Function
    Protected Sub ApplyBorder(ByRef pdfDoc As Document, ByRef pdfWrite As PdfWriter)

        Dim content As PdfContentByte
        Dim rect As New iTextSharp.text.Rectangle(pdfDoc.PageSize)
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

    Protected Sub ExportChart()
        Dim FileName As String
        Dim pdfDoc As Document = New Document(PageSize.LEGAL.Rotate, 10.0!, 10.0!, 10.0!, 0.0!)
        PdfWriter.GetInstance(pdfDoc, Response.OutputStream)

        If ddlVersion.SelectedValue = "DOE" Then
            FileName = "EMSBillingChartByDateOfEntry_" & Now().ToString("yyyyMMdd") & ".pdf"
        Else
            FileName = "EMSBillingChartByDateOfService_" & Now().ToString("yyyyMMdd") & ".pdf"
        End If

        pdfDoc.Open()

        Dim stream As MemoryStream = New MemoryStream
        LoadEMSBillingChart()
        EMSBillingChart.SaveImage(stream, ChartImageFormat.Png)

        Dim chartImage As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(stream.GetBuffer)
        'chartImage.ScalePercent(75.0!)
        pdfDoc.Add(chartImage)
        pdfDoc.Close()
        Response.ContentType = "application/pdf"
        Response.AddHeader("content-disposition", "attachment;filename=" & FileName)
        Response.Cache.SetCacheability(HttpCacheability.NoCache)
        Response.Write(pdfDoc)
        Response.End()
    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("Dashboard.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class