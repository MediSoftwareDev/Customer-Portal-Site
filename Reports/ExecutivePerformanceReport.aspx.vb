Imports System.IO
Imports System.Data.SqlClient
Imports System.Data
Imports itext = iTextSharp.text
Imports iTextSharp.text.pdf 'PDF Contents
Imports System.Web.UI.DataVisualization.Charting

Public Class ExecutivePerformanceReport
    Inherits System.Web.UI.Page

    Dim dtEMSExcutiveSummary As New DataTable
    Dim dtEMSMonthlyActivity As New DataTable
    Dim dtEMSKPPTrends As New DataTable
    Dim dtARAging As New DataTable
    Dim dtEMSCollectionStatistics As New DataTable
    Dim dtPayerGroup As New DataTable
    Dim dtSiteAnalysis As New DataTable
    Dim dtPayer As New DataTable

    Dim dtOtherHeader As New DataTable
    Dim dtOtherDetail As New DataTable

    Dim strCompanyIDFileName As String 'Build list below
    Dim strCurrentCompanyNumber As String 'Build list below

    Dim imgUp As iTextSharp.text.Image
    Dim imgDown As iTextSharp.text.Image



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Not IsPostBack Then
            tbCutOffDate.Text = DateAdd(DateInterval.Day, -1, DateTime.Now()).ToString("MM/dd/yyyy")
            lbError.Text = ""
            SharedFunctions.PopulateVendorGroupDropdown(ddlVendorGroup)
            PopulateClientDdl()
        End If

        imgUp = iTextSharp.text.Image.GetInstance(Server.MapPath("/images/arrowup.png"))
        imgDown = iTextSharp.text.Image.GetInstance(Server.MapPath("/images/arrowdown.png"))
        imgUp.ScaleAbsolute(10.0F, 10.0F)
        imgDown.ScaleAbsolute(10.0F, 10.0F)

    End Sub
    Protected Sub ddlVendorGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlVendorGroup.SelectedIndexChanged
        PopulateClientDdl()
    End Sub

    Protected Sub PopulateClientDdl()

        Try
            Dim cmd As New SqlCommand()
            Dim dtSource As New DataTable()
            Dim intIndex As Integer
            Dim liCurrentRow As ListItem
            Dim daClients As New SqlDataAdapter
            Dim cbSQLCommands As New SqlCommandBuilder

            ' Clear out any existing items
            lstClients.Items.Clear()

            ' Connect to database
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_GetCompanyList_AccountSummary"
            cmd.Parameters.Add("@VendorID", SqlDbType.Int).Value = ddlVendorGroup.SelectedValue
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            daClients.SelectCommand = cmd
            daClients.Fill(dtSource)

            With dtSource

                ' Loop through all the records returned in the data set
                For intIndex = 0 To .Rows.Count - 1

                    ' New list item
                    liCurrentRow = New ListItem

                    ' Primary Key column (ordinal value 0)
                    ' Name column (ordinal value 1) 
                    liCurrentRow.Value = .Rows(intIndex).Item(0)
                    liCurrentRow.Text = .Rows(intIndex).Item(1)

                    ' Add the item to the list
                    lstClients.Items.Add(liCurrentRow)
                Next
            End With

            ' Select first item in list if there is one
            If lstClients.Items.Count > 0 Then
                lstClients.SelectedIndex = 0
            End If

            cmd.Connection.Close()
            lstClients.Items.Insert(0, New ListItem(" -- Select All -- ", 0))
            lstClients.SelectedIndex = 0

        Catch ex As Exception
            Throw ex
        Finally

        End Try
    End Sub

    Protected Sub btnRunReport_Click(sender As Object, e As EventArgs) Handles btnRunReport.Click

        Dim CutoffDate As DateTime
        CutoffDate = Convert.ToDateTime(tbCutOffDate.Text)
        If CutoffDate >= Convert.ToDateTime(DateTime.Now.ToShortDateString()) Then
            lbError.Text = "Cutoff Date should be less than today's Date"
            Return
        End If

        Dim CompanyID As String 'Build list below
        Dim strFileName As String

        'Populate CompanyID
        CompanyID = String.Empty
        strCompanyIDFileName = String.Empty

        'if -- Select All -- is choosen then build list of all company ids
        If lstClients.Items(0).Selected Then
            For Each item As ListItem In lstClients.Items
                If item.Value <> "0" Then  'Don't add company 0
                    If CompanyID = String.Empty Then
                        CompanyID = item.Value
                    Else
                        CompanyID = CompanyID & "," & item.Value
                    End If
                End If
            Next
            strCompanyIDFileName = "AllClients"
        Else  'if not select all

            For Each item As ListItem In lstClients.Items
                If item.Selected Then
                    'CompanyID = item.Value

                    'Added 6-22-19 - create comma separated list of comapnyID - replaces line above
                    If CompanyID = String.Empty Then
                        CompanyID = item.Value
                        strCompanyIDFileName = item.Text.ToString
                    Else
                        CompanyID = CompanyID & "," & item.Value
                    End If
                End If
            Next
        End If

        If strCompanyIDFileName! = "AllClients" Then
            ' not need to assign, since it is assigned in previous loop
        ElseIf CompanyID.TrimEnd(",").Split(",").Length = 1 Then
            ' not need to assign, since it is assigned in previous loop
        Else
            strCompanyIDFileName = "MultipleClients"
        End If

        strCurrentCompanyNumber = CompanyID.TrimEnd(",")
        strFileName = "AccountSummaryReport_" & strCompanyIDFileName & "_" & Now().ToString("yyyyMMdd") & ".pdf"

        Dim pdfDoc As New itext.Document(itext.PageSize.A4.Rotate(), 10, 10, 13, 13)
        Dim pdfWrite As PdfWriter
        For index As Integer = 1 To 6
            Try
                pdfWrite = PdfWriter.GetInstance(pdfDoc, Response.OutputStream)
            Catch ex As Exception
                System.Threading.Thread.Sleep(250) 'wait for a while...
            End Try

            If Not (pdfWrite Is Nothing) Then
                Exit For
            End If

        Next

        pdfDoc.Open()
        GenerateEMSExecutiveSummaryHeader(pdfDoc, pdfWrite)
        pdfDoc.NewPage()
        GenerateEMSExecutiveSummaryReviewReport(pdfDoc, pdfWrite)
        pdfDoc.NewPage()
        GenerateEMSExecutiveSummaryReport(pdfDoc, pdfWrite)
        pdfDoc.NewPage()
        GenerateEMSMOnthlyactivityReport(pdfDoc, pdfWrite)
        pdfDoc.NewPage()
        GenerateEMSKPPTrendsReport(pdfDoc, pdfWrite)
        pdfDoc.NewPage()
        GenerateEMSARAgingReport(pdfDoc, pdfWrite)
        pdfDoc.NewPage()
        GenerateCollectionStatisticsReport(pdfDoc, pdfWrite)
        pdfDoc.NewPage()
        GenerateEMSPayerGroupReport(pdfDoc, pdfWrite)

        'Payer report split
        dtPayerGroup = GetEMSSummaryData("Payer")
        If dtPayerGroup Is Nothing Or dtPayerGroup.Rows.Count < 4 Then
            '' Nothing
        Else

            Dim tables = dtPayerGroup.AsEnumerable().
            Select(Function(r, i) New With {.Row = r, .Index = i}).
            GroupBy(Function(x) Math.Floor(x.Index / 42)).
            Select(Function(g) g.Select(Function(x) x.Row).CopyToDataTable())
            For i = 0 To tables.Count - 1
                dtPayer = tables(i)
                pdfDoc.NewPage()
                GenerateEMSPayerReport(pdfDoc, pdfWrite)
            Next
        End If
        pdfDoc.NewPage()

        GenerateModalityReport(pdfDoc, pdfWrite)
        pdfDoc.NewPage()
        GeneratePayClassReport(pdfDoc, pdfWrite)
        pdfDoc.NewPage()

        'Site Alanysis report split
        Dim dsEMSOtherData As DataSet = New DataSet()
        dsEMSOtherData = GetEMSOtherData("SiteAnalysis")
        dtOtherHeader = dsEMSOtherData.Tables(0)
        dtSiteAnalysis = dsEMSOtherData.Tables(1)

        If dtSiteAnalysis Is Nothing Or dtSiteAnalysis.Rows.Count < 1 Then
            '' Nothing
        Else

            Dim tables = dtSiteAnalysis.AsEnumerable().
            Select(Function(r, i) New With {.Row = r, .Index = i}).
            GroupBy(Function(x) Math.Floor(x.Index / 28)).
            Select(Function(g) g.Select(Function(x) x.Row).CopyToDataTable())
            For i = 0 To tables.Count - 1
                dtOtherDetail = tables(i)
                pdfDoc.NewPage()
                GenerateSiteAnalysisReport(pdfDoc, pdfWrite)
            Next
        End If

        pdfDoc.NewPage()
        GenerateCollectionScheduleReport(pdfDoc, pdfWrite)

        pdfDoc.Close()
        Response.ContentType = "application/pdf"
        Response.AddHeader("content-disposition", "attachment;filename=" & strFileName)
        Response.Cache.SetCacheability(HttpCacheability.NoCache)
        Response.Write(pdfDoc)
        Response.End()


    End Sub

    Private Function GetEMSSummaryData(ByVal ReportName As String) As DataTable

        Dim dtEMSSummaryData As DataTable = New DataTable()
        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Try
            cmd.CommandTimeout = 600
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_AccountSummary_Data"
            cmd.Parameters.Add("@ReportName", SqlDbType.VarChar).Value = ReportName
            cmd.Parameters.Add("@CompanyCode", SqlDbType.VarChar).Value = strCurrentCompanyNumber
            cmd.Parameters.Add("@CutOffDate", SqlDbType.Date).Value = tbCutOffDate.Text.ToString()
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtEMSSummaryData)

        Catch ex As Exception
            LogPageError("GetEMSSummaryData", ex.Message)
        Finally
            adapter.Dispose()
        End Try
        'adapter.Dispose()
        Return dtEMSSummaryData

    End Function

    Private Function GetEMSOtherData(ByVal ReportName As String) As DataSet

        Dim dsEMSOtherData As DataSet = New DataSet()
        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Try
            cmd.CommandTimeout = 600
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_AccountSummary_Data_Others"
            cmd.Parameters.Add("@ReportName", SqlDbType.VarChar).Value = ReportName
            cmd.Parameters.Add("@CompanyCode", SqlDbType.VarChar).Value = strCurrentCompanyNumber
            cmd.Parameters.Add("@CutOffDateTime", SqlDbType.DateTime).Value = tbCutOffDate.Text.ToString()
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dsEMSOtherData)

        Catch ex As Exception
            LogPageError("GetEMSOtherData-" + ReportName, ex.Message)
        Finally
            adapter.Dispose()
        End Try
        'adapter.Dispose()
        Return dsEMSOtherData

    End Function

#Region "Executive Summary Header"
    Protected Sub GenerateEMSExecutiveSummaryHeader(ByRef pdfDoc As itext.Document, ByRef pdfWrite As PdfWriter)
        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell
        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 98.0F
        tableLayout.SetWidthPercentage(New Single() {500}, itext.PageSize.A4.Rotate())
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 1
        pdfContent.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetEmptyRow(100))
        pdfContent.AddCell(GetLogoHeader())

        'For Content
        pdfContent.AddCell(GetEmptyRow(12))
        pdfContent.AddCell(GetHeaderContent("Header"))
        pdfContent.AddCell(GetEmptyRow(rHeight))
        pdfContent.AddCell(GetHeaderContent("Company"))
        pdfContent.AddCell(GetEmptyRow(rHeight))
        pdfContent.AddCell(GetHeaderContent("ReportMonth"))
        pdfContent.AddCell(GetEmptyRow(rHeight))
        'pdfContent.AddCell(GetHeaderContent("Misc"))
        'pdfContent.AddCell(GetEmptyRow(rHeight))
        pdfContent.AddCell(GetHeaderContent("Description"))



        '' For Executive Summary
        'Dim transportHdr As New PdfPCell()
        'transportHdr.BorderWidth = 0
        'Dim p As New itext.Paragraph("EXECUTIVE SUMMARY REVIEW", itext.FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148)))
        'p.Alignment = itext.Element.ALIGN_CENTER
        'transportHdr.AddElement(p)
        'pdfContent.AddCell(transportHdr)
        'pdfContent.AddCell(GetEmptyRow(rHeight))


        tableLayout.AddCell(pdfContent)
        pdfDoc.Add(tableLayout)

    End Sub
#End Region

#Region "Executive Summary Review"
    Protected Sub GenerateEMSExecutiveSummaryReviewReport(ByRef pdfDoc As itext.Document, ByRef pdfWrite As PdfWriter)
        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell
        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 98.0F
        tableLayout.SetWidthPercentage(New Single() {840}, itext.PageSize.A4.Rotate())
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 10
        pdfContent.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetLogo())

        ' For Executive Summary
        Dim transportHdr As New PdfPCell()
        transportHdr.BorderWidth = 0
        Dim p As New itext.Paragraph("EXECUTIVE SUMMARY REVIEW", itext.FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148)))
        p.Alignment = itext.Element.ALIGN_CENTER
        transportHdr.AddElement(p)
        pdfContent.AddCell(transportHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        dtEMSExcutiveSummary = GetEMSSummaryData("ExecutiveSummaryReview")

        ' For Tranport counts
        Dim pdfSummaryMain As New PdfPTable(New Single() {3, 10, 3, 10, 3})
        Dim pdfSummary As New PdfPTable(1)

        Dim pdfBlankCell As New PdfPCell()
        pdfBlankCell.Border = itext.Rectangle.NO_BORDER

        pdfSummaryMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfSummaryMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfSummaryMain.WidthPercentage = 95.0F

        'First Row
        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReviewHdr("Transports")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReviewHdr("Gross Charges")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)

        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReview("", "N", "Transports")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReview("", "C", "GrossCharges")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)

        'Second Row
        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReviewHdr("Gross Collection")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReviewHdr("Net Collection")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)

        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReview("", "C", "GrossCollection")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReview("", "C", "NetCollection")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)

        'Third Row
        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReviewHdr("Account Receivable")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReviewHdr("AR Aged Over 120 Days")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)

        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReview("AR", "C", "AR")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReview("AR", "P", "PercentAR120")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)

        'Fourth Row
        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReviewHdr("Days In AR")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReviewHdr("Revenue Per Transport")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)

        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReview("AR", "D1", "DaysInAR")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)
        pdfSummary = GetPdfTableForExecutiveSummaryReview("AR", "C", "RPT")
        pdfSummaryMain.AddCell(pdfSummary)
        pdfSummaryMain.AddCell(pdfBlankCell)

        pdfContent.AddCell(pdfSummaryMain)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        tableLayout.AddCell(pdfContent)
        pdfDoc.Add(tableLayout)

    End Sub
    Protected Function GetPdfTableForExecutiveSummaryReviewHdr(strChartType) As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 1

        Dim transportHdr As New PdfPCell()
        transportHdr.BorderWidth = 0
        Dim p As New itext.Paragraph(strChartType, itext.FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, itext.BaseColor.BLACK))
        p.Alignment = itext.Element.ALIGN_CENTER
        transportHdr.AddElement(p)
        pdfContent.AddCell(transportHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        Return pdfContent

    End Function
    Protected Function GetPdfTableForExecutiveSummaryReview(strTableType As String, strFormat As String, strChartType As String) As PdfPTable
        Dim pdfContent As New PdfPTable(1)

        Dim fntTitle As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntContent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.BOLD, itext.BaseColor.BLACK)
        Dim fntContentPercent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.NORMAL, itext.BaseColor.RED)
        Dim transportCell As New PdfPCell()
        transportCell.BorderWidth = 0
        transportCell.PaddingLeft = 2
        transportCell.PaddingRight = 2

        If strTableType = "" Then
            transportCell.AddElement(GetExcutiveSummaryReviewTable(strFormat, strChartType, fntContent, fntTitle, fntContentBold, fntContentPercent))
        ElseIf strTableType = "AR" Then
            transportCell.AddElement(GetExcutiveSummaryReviewTableAR(strFormat, strChartType, fntContent, fntTitle, fntContentBold, fntContentPercent))
        End If

        pdfContent.AddCell(transportCell)
        pdfContent.AddCell(GetEmptyRow(1))
        Return pdfContent

    End Function
    Protected Function GetExcutiveSummaryReviewTable(strFormat As String, strChartType As String, fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font, fntContentPercent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(5)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()
        Dim iValue1 As Decimal
        Dim iValue2 As Decimal
        Dim iValue3 As Decimal
        Dim iValue4 As Decimal
        Dim iValue5 As Decimal
        Dim iValue6 As Decimal

        iValue1 = Convert.ToDecimal(dtEMSExcutiveSummary.Rows(0)(strChartType).ToString())
        iValue2 = Convert.ToDecimal(dtEMSExcutiveSummary.Rows(1)(strChartType).ToString())
        If iValue2 > 0 Then
            iValue3 = ((iValue1 - iValue2) / iValue2)
        Else
            iValue3 = 0
        End If


        Cell = New PdfPCell(New itext.Phrase("Current Month".ToString(), fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(FormatData(strFormat, iValue1, 0), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(FormatData("P", iValue3, 1), fntContentPercent))
        Cell.Colspan = 1
        Cell.Rowspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("6 Month Average".ToString(), fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(FormatData(strFormat, iValue2, 0), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        'For YTD
        iValue4 = Convert.ToDecimal(dtEMSExcutiveSummary.Rows(2)(strChartType).ToString())
        iValue5 = Convert.ToDecimal(dtEMSExcutiveSummary.Rows(3)(strChartType).ToString())
        If iValue5 > 0 Then
            iValue6 = ((iValue4 - iValue5) / iValue5)
        Else
            iValue6 = 0
        End If


        Cell = New PdfPCell(New itext.Phrase("Current YTD".ToString(), fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(FormatData(strFormat, iValue4, 0), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(FormatData("P", iValue6, 1), fntContentPercent))
        Cell.Colspan = 1
        Cell.Rowspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Previous YTD".ToString(), fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(FormatData(strFormat, iValue5, 0), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        Return pdfTable
    End Function
    Protected Function GetExcutiveSummaryReviewTableAR(strFormat As String, strChartType As String, fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font, fntContentPercent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(5)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()
        Dim iValue4 As Decimal
        Dim iValue5 As Decimal
        Dim iValue6 As Decimal

        'For YTD
        iValue4 = Convert.ToDecimal(dtEMSExcutiveSummary.Rows(2)(strChartType).ToString())
        iValue5 = Convert.ToDecimal(dtEMSExcutiveSummary.Rows(3)(strChartType).ToString())
        If iValue5 > 0 Then
            iValue6 = ((iValue4 - iValue5) / iValue5)
        Else
            iValue6 = 0
        End If


        Cell = New PdfPCell(New itext.Phrase("Current Year".ToString(), fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(FormatData(strFormat, iValue4, 0), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(FormatData("P", iValue6, 1), fntContentPercent))
        Cell.Colspan = 1
        Cell.Rowspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Previous Year".ToString(), fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(FormatData(strFormat, iValue5, 0), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
        Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
        SetCellFormatExecutiveReview(Cell)
        pdfTable.AddCell(Cell)

        Return pdfTable
    End Function

#End Region

#Region "Executive Summary"
    Protected Sub GenerateEMSExecutiveSummaryReport(ByRef pdfDoc As itext.Document, ByRef pdfWrite As PdfWriter)
        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell
        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 98.0F
        tableLayout.SetWidthPercentage(New Single() {840}, itext.PageSize.A4.Rotate())
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 4
        pdfContent.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetLogo())

        ' For Executive Summary
        Dim transportHdr As New PdfPCell()
        transportHdr.BorderWidth = 0
        Dim p As New itext.Paragraph("EXECUTIVE KEY PERFORMANCE REPORT", itext.FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148)))
        p.Alignment = itext.Element.ALIGN_CENTER
        transportHdr.AddElement(p)
        pdfContent.AddCell(transportHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        ' For Tranport counts
        Dim pdfTransportMain As New PdfPTable(1)
        Dim pdfTransport As New PdfPTable(1)
        pdfTransportMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfTransportMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfTransportMain.WidthPercentage = 95.0F
        pdfTransport = GetPdfTableForExecutiveSummary() ' Get Transport Grid Details
        pdfTransportMain.AddCell(pdfTransport)
        pdfContent.AddCell(pdfTransportMain)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        dtEMSExcutiveSummary = GetEMSSummaryData("ExecutiveSummaryChart")

        Dim pdfBlankCell As New PdfPCell()
        pdfBlankCell.Border = itext.Rectangle.NO_BORDER
        Dim pdfChart As New PdfPTable(New Single() {1, 10, 1, 10, 1, 10, 1})
        pdfChart.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfChart.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfChart.AddCell(pdfBlankCell)
        pdfChart.AddCell(GetExecutiveChartImage("Transport"))
        pdfChart.AddCell(pdfBlankCell)
        pdfChart.AddCell(GetExecutiveChartImage("Payments"))
        pdfChart.AddCell(pdfBlankCell)
        pdfChart.AddCell(GetExecutiveChartImage("Aging"))
        pdfChart.AddCell(pdfBlankCell)
        pdfContent.AddCell(pdfChart)

        tableLayout.AddCell(pdfContent)
        pdfDoc.Add(tableLayout)

    End Sub
    Protected Function GetPdfTableForExecutiveSummary() As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 6

        Dim fntTitle As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntContent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.BOLD, itext.BaseColor.BLACK)
        Dim fntContentPercent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)

        Dim transportCell As New PdfPCell()
        transportCell.BorderWidth = 0
        transportCell.PaddingLeft = 1
        transportCell.PaddingRight = 1
        transportCell.AddElement(GetExcutiveSummaryTable(fntContent, fntTitle, fntContentBold, fntContentPercent))
        pdfContent.AddCell(transportCell)

        pdfContent.AddCell(GetEmptyRow(2))

        Return pdfContent

    End Function
    Protected Function GetExcutiveSummaryTable(fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font, fntContentPercent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(58)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        'Title Header Row
        Cell = New PdfPCell(New itext.Phrase("", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_LEFT
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Transport Volume", fntTitle))
        Cell.Colspan = 12
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Transport Charges", fntTitle))
        Cell.Colspan = 9
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Collections", fntTitle))
        Cell.Colspan = 15
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Collection Rate", fntTitle))
        Cell.Colspan = 6
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Account Receivable", fntTitle))
        Cell.Colspan = 12
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Header Details Row 
        Cell = New PdfPCell(New itext.Phrase("AR Period", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Transport Volume
        Cell = New PdfPCell(New itext.Phrase("ALS", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("ALS2", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("ALSNE", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("BLS", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("BLSNE", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Total", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Charges
        Cell = New PdfPCell(New itext.Phrase("Charges", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Mileage", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Total", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Collections
        Cell = New PdfPCell(New itext.Phrase("Payments", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Adjmnts.", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Write Off", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Refunds", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Write Off%", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Collection Rate
        Cell = New PdfPCell(New itext.Phrase("GCR", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("NCR", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("RPT", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Account Receivable
        Cell = New PdfPCell(New itext.Phrase("AR Credit", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Ending AR", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Days in AR", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("%AR > 120", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        dtEMSExcutiveSummary = GetEMSSummaryData("ExecutiveSummary")

        Dim iRow As Int16
        For iRow = 0 To dtEMSExcutiveSummary.Rows.Count - 1
            Cell = New PdfPCell(New itext.Phrase(dtEMSExcutiveSummary.Rows(iRow)("MonthYear").ToString(), fntTotalContent))  'AR Period
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("ALS").ToString()), 0), fntContent)) 'ALS
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("ALS2").ToString()), 0), fntContent)) 'ALS2
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("ALSNE").ToString()), 0), fntContent)) 'ALSNE
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("BLS").ToString()), 0), fntContent)) 'BLS
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("BLSNE").ToString()), 0), fntContent)) 'BLSNE
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("TotalTransport").ToString()), 0), fntContent)) 'Transport
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'Transport Volume
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("Charges").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("Mileage").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("TotalCharges").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'Collections
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("Payments").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("Adjustments").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("WriteOff").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("Refunds").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("WriteOffPercent").ToString()), 1), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'Collection Rate
            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("GCR").ToString()), 1), fntContent)) 'GCR
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("NCR").ToString()), 1), fntContent)) 'NCR
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("RPT").ToString()), 0), fntContent)) 'RPT
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'Account Receivable
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("ARCredit").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("EndingAR").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("DaysInAR").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtEMSExcutiveSummary.Rows(iRow)("PercentAR120").ToString()), 1), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

        Next

        Return pdfTable
    End Function
    Protected Function GetExecutiveChartImage(strChartType As String) As iTextSharp.text.Image

        Dim ChartExecutivePayments As New Chart

        If strChartType = "Transport" Then
            ChartExecutivePayments.Series.Add("Transports")
            ChartExecutivePayments.ChartAreas.Add("CA1")
            ChartExecutivePayments.Series("Transports").ChartArea = "CA1"
            ChartExecutivePayments.Series("Transports").ChartType = SeriesChartType.Column

        ElseIf strChartType = "Payments" Then
            ChartExecutivePayments.Series.Add("Charges")
            ChartExecutivePayments.ChartAreas.Add("CA1")
            ChartExecutivePayments.Series("Charges").ChartArea = "CA1"
            ChartExecutivePayments.Series("Charges").ChartType = SeriesChartType.Column

            ChartExecutivePayments.Series.Add("Payments")
            ChartExecutivePayments.Series("Payments").ChartArea = "CA1"
            ChartExecutivePayments.Series("Payments").ChartType = SeriesChartType.Column
        Else
            ChartExecutivePayments.Series.Add("Revenue Per Transport")
            ChartExecutivePayments.ChartAreas.Add("CA1")
            ChartExecutivePayments.Series("Revenue Per Transport").ChartArea = "CA1"
            ChartExecutivePayments.Series("Revenue Per Transport").ChartType = SeriesChartType.Column

        End If

        ChartExecutivePayments.DataSource = dtEMSExcutiveSummary

        'Configure chart area
        ChartExecutivePayments.ChartAreas("CA1").AxisX.Interval = 1
        ChartExecutivePayments.ChartAreas("CA1").AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray
        ChartExecutivePayments.ChartAreas("CA1").AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray
        ChartExecutivePayments.ChartAreas("CA1").AxisX.LabelStyle.Angle = -90
        ChartExecutivePayments.ChartAreas("CA1").AxisY.LabelStyle.Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)

        'Configure Column Chart
        If strChartType = "Transport" Then
            ChartExecutivePayments.Series("Transports").Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
            ChartExecutivePayments.Series("Transports").Color = Drawing.Color.Orange
            ChartExecutivePayments.Series("Transports").MarkerStyle = MarkerStyle.None
            ChartExecutivePayments.Series("Transports").MarkerSize = 8S
            ChartExecutivePayments.Series("Transports").XValueMember = dtEMSExcutiveSummary.Columns("MonthYear").ToString
            ChartExecutivePayments.Series("Transports").YValueMembers = dtEMSExcutiveSummary.Columns("TotalTransport").ToString

        ElseIf strChartType = "Payments" Then
            ChartExecutivePayments.Series("Charges").Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
            ChartExecutivePayments.Series("Charges").Color = Drawing.Color.Orange
            ChartExecutivePayments.Series("Charges").MarkerStyle = MarkerStyle.None
            ChartExecutivePayments.Series("Charges").MarkerSize = 8S
            ChartExecutivePayments.Series("Charges").XValueMember = dtEMSExcutiveSummary.Columns("MonthYear").ToString
            ChartExecutivePayments.Series("Charges").YValueMembers = dtEMSExcutiveSummary.Columns("Charges").ToString()

            ChartExecutivePayments.Series("Payments").Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
            ChartExecutivePayments.Series("Payments").Color = Drawing.Color.Green
            ChartExecutivePayments.Series("Payments").MarkerStyle = MarkerStyle.None
            ChartExecutivePayments.Series("Payments").MarkerSize = 8
            ChartExecutivePayments.Series("Payments").XValueMember = dtEMSExcutiveSummary.Columns("MonthYear").ToString()
            ChartExecutivePayments.Series("Payments").YValueMembers = dtEMSExcutiveSummary.Columns("Payments").ToString()
            ChartExecutivePayments.ChartAreas("CA1").RecalculateAxesScale()

        Else
            ChartExecutivePayments.Series("Revenue Per Transport").Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
            ChartExecutivePayments.Series("Revenue Per Transport").Color = Drawing.Color.Green
            ChartExecutivePayments.Series("Revenue Per Transport").MarkerStyle = MarkerStyle.None
            ChartExecutivePayments.Series("Revenue Per Transport").MarkerSize = 8S
            ChartExecutivePayments.Series("Revenue Per Transport").XValueMember = dtEMSExcutiveSummary.Columns("MonthYear").ToString
            ChartExecutivePayments.Series("Revenue Per Transport").YValueMembers = dtEMSExcutiveSummary.Columns("RPT").ToString
        End If

        ChartExecutivePayments.Legends.Add("L1")
        ChartExecutivePayments.Legends(0).Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        ChartExecutivePayments.Legends(0).Enabled = True
        ChartExecutivePayments.Legends(0).Docking = Docking.Bottom
        ChartExecutivePayments.Legends(0).Alignment = Drawing.StringAlignment.Center

        'Bind data to control
        ChartExecutivePayments.DataBind()

        Dim stream As MemoryStream = New MemoryStream
        ChartExecutivePayments.SaveImage(stream, ChartImageFormat.Png)

        Dim chartImage As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(stream.GetBuffer)
        chartImage.SetAbsolutePosition(0, 0)
        chartImage.ScaleAbsoluteHeight(150)
        chartImage.ScaleAbsoluteWidth(200)

        Return chartImage
    End Function
#End Region

#Region "Monthly Activity Trends"
    Protected Sub GenerateEMSMOnthlyactivityReport(ByRef pdfDoc As itext.Document, ByRef pdfWrite As PdfWriter)
        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell
        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 98.0F
        tableLayout.SetWidthPercentage(New Single() {840}, itext.PageSize.A4.Rotate())
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 4
        pdfContent.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetLogo())

        ' For Executive Summary
        Dim transportHdr As New PdfPCell()
        transportHdr.BorderWidth = 0
        Dim p As New itext.Paragraph("MONTHLY ACTIVITY REPORTS", itext.FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148)))
        p.Alignment = itext.Element.ALIGN_CENTER
        transportHdr.AddElement(p)
        pdfContent.AddCell(transportHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        ' For Tranport counts
        Dim pdfTransportMain As New PdfPTable(1)
        Dim pdfTransport As New PdfPTable(1)
        pdfTransportMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfTransportMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfTransportMain.WidthPercentage = 95.0F
        pdfTransport = GetPdfTableForMonthlyActivity() ' Get Transport Grid Details
        pdfTransportMain.AddCell(pdfTransport)
        pdfContent.AddCell(pdfTransportMain)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        dtEMSMonthlyActivity = GetEMSSummaryData("MonthlyActivityChart")

        Dim pdfBlankCell As New PdfPCell()
        pdfBlankCell.Border = itext.Rectangle.NO_BORDER
        Dim pdfChart As New PdfPTable(New Single() {1, 10, 1})
        pdfChart.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfChart.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfChart.AddCell(pdfBlankCell)
        pdfChart.AddCell(GetMonthlyActivityChartImage())
        pdfChart.AddCell(pdfBlankCell)
        pdfContent.AddCell(pdfChart)

        dtEMSMonthlyActivity = GetEMSSummaryData("MonthlyActivityStackChart")

        pdfBlankCell.Border = itext.Rectangle.NO_BORDER
        Dim pdfStackChart As New PdfPTable(New Single() {1, 10, 1})
        pdfStackChart.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfStackChart.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfStackChart.AddCell(pdfBlankCell)
        pdfStackChart.AddCell(GetMonthlyActivityStackChartImage())
        pdfStackChart.AddCell(pdfBlankCell)
        pdfContent.AddCell(pdfStackChart)

        tableLayout.AddCell(pdfContent)
        pdfDoc.Add(tableLayout)

    End Sub
    Protected Function GetPdfTableForMonthlyActivity() As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 6

        Dim fntTitle As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntContent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.BOLD, itext.BaseColor.BLACK)

        Dim transportCell As New PdfPCell()
        transportCell.BorderWidth = 0
        transportCell.PaddingLeft = 1
        transportCell.PaddingRight = 1
        transportCell.AddElement(GetMonthlyActivityTable(fntContent, fntTitle, fntContentBold))
        pdfContent.AddCell(transportCell)

        pdfContent.AddCell(GetEmptyRow(2))

        Return pdfContent

    End Function
    Protected Function GetMonthlyActivityTable(fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(18)
        pdfTable.WidthPercentage = 100.0F
        dtEMSMonthlyActivity = GetEMSSummaryData("MonthlyActivity")

        Dim Cell As New PdfPCell()
        'Header
        Dim iCol As Int16
        For iCol = 0 To 14

            Cell = New PdfPCell(New itext.Phrase(dtEMSMonthlyActivity.Columns(iCol).ColumnName, fntTitle))
            If iCol = 0 Then 'Header
                Cell.Colspan = 2
            ElseIf iCol >= 1 And iCol <= 12 Then 'Header
                Cell.Colspan = 1
            ElseIf (iCol = 13 Or iCol = 14) Then
                Cell.Colspan = 2
            End If
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
            SetMonthlyActivityCellFormat(Cell)
            pdfTable.AddCell(Cell)

        Next

        Dim iRow As Int16
        For iRow = 0 To 4
            For iCol = 0 To 14
                If iCol = 0 Then 'Header
                    Cell = New PdfPCell(New itext.Phrase(dtEMSMonthlyActivity.Rows(iRow)(iCol).ToString(), fntTotalContent))
                    Cell.Colspan = 2
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
                    SetMonthlyActivityCellFormat(Cell)
                    pdfTable.AddCell(Cell)
                ElseIf iCol >= 1 And iCol <= 12 Then '12 Months
                    Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSMonthlyActivity.Rows(iRow)(iCol).ToString()), 0), fntContent))
                    Cell.Colspan = 1
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    SetMonthlyActivityCellFormat(Cell)
                    pdfTable.AddCell(Cell)
                ElseIf iCol = 13 Or iCol = 14 Then 'Monthly Average
                    Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSMonthlyActivity.Rows(iRow)(iCol).ToString()), 0), fntContent))
                    Cell.Colspan = 2
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    SetMonthlyActivityCellFormat(Cell)
                    pdfTable.AddCell(Cell)
                End If
            Next
        Next

        Return pdfTable
    End Function
    Protected Function GetMonthlyActivityChartImage() As iTextSharp.text.Image

        Dim MonthlyActivityChart As New Chart
        MonthlyActivityChart.Series.Add("S1")
        MonthlyActivityChart.ChartAreas.Add("CA1")
        MonthlyActivityChart.Series("S1").ChartArea = "CA1"
        MonthlyActivityChart.Series("S1").ChartType = SeriesChartType.Line

        Dim T1 As New DataVisualization.Charting.Title()
        T1.Alignment = Drawing.ContentAlignment.TopCenter
        T1.ForeColor = Drawing.Color.Blue
        T1.Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        T1.Name = "T1"
        MonthlyActivityChart.Titles.Add(T1)

        MonthlyActivityChart.DataSource = dtEMSMonthlyActivity

        'Configure chart area
        MonthlyActivityChart.ChartAreas("CA1").AxisX.Interval = 1
        MonthlyActivityChart.ChartAreas("CA1").AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray
        MonthlyActivityChart.ChartAreas("CA1").AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray
        MonthlyActivityChart.ChartAreas("CA1").AxisX.LabelStyle.Angle = -45
        MonthlyActivityChart.ChartAreas("CA1").AxisX.LabelStyle.Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        MonthlyActivityChart.ChartAreas("CA1").AxisY.LabelStyle.Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)

        'Configure Line Chart
        MonthlyActivityChart.Series("S1").IsValueShownAsLabel = True
        MonthlyActivityChart.Series("S1").Label = "#VALY{$###,##0}"
        MonthlyActivityChart.Series("S1").Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        MonthlyActivityChart.Series("S1").Color = Drawing.Color.Red
        MonthlyActivityChart.Series("S1").MarkerStyle = MarkerStyle.None
        MonthlyActivityChart.Series("S1").MarkerSize = 8
        MonthlyActivityChart.Series("S1").XValueMember = dtEMSMonthlyActivity.Columns("MonthYear").ToString()
        MonthlyActivityChart.Series("S1").YValueMembers = dtEMSMonthlyActivity.Columns("TotalCharges").ToString
        MonthlyActivityChart.Titles("T1").Text = "Monthly Activity - Charges"

        MonthlyActivityChart.Height = 130
        MonthlyActivityChart.Width = 600

        'Bind data to control
        MonthlyActivityChart.DataBind()

        Dim stream As MemoryStream = New MemoryStream
        MonthlyActivityChart.SaveImage(stream, ChartImageFormat.Png)

        Dim chartImage As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(stream.GetBuffer)
        chartImage.SetAbsolutePosition(0, 0)
        'chartImage.ScaleAbsoluteHeight(150)
        'chartImage.ScaleAbsoluteWidth(200)

        Return chartImage
    End Function
    Protected Function GetMonthlyActivityStackChartImage() As iTextSharp.text.Image

        Dim Chart1 As New Chart
        Chart1.ChartAreas.Add("CA1")

        Dim T1 As New DataVisualization.Charting.Title()
        T1.Alignment = Drawing.ContentAlignment.TopCenter
        T1.ForeColor = Drawing.Color.Blue
        T1.Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        T1.Name = "T1"
        Chart1.Titles.Add(T1)
        Chart1.Titles("T1").Text = "Monthly Activity - Payments, Adjustments, WriteOff, Refunds"

        Chart1.ChartAreas("CA1").AxisX.Interval = 1
        Chart1.ChartAreas("CA1").AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray
        Chart1.ChartAreas("CA1").AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray
        Chart1.ChartAreas("CA1").AxisX.LabelStyle.Angle = -45
        Chart1.ChartAreas("CA1").AxisX.LabelStyle.Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        Chart1.ChartAreas("CA1").AxisY.LabelStyle.Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)

        'Chart1.DataSource = dtEMSMonthlyActivity

        'Get the DISTINCT Countries.
        Dim CollectionTypes As String()
        CollectionTypes = dtEMSMonthlyActivity.Rows(0)("Legends").ToString().Split(",")

        'Loop through the Countries.
        For Each CollectionType As String In CollectionTypes

            'Get the Year for each Country.
            Dim x As String() = (From p In dtEMSMonthlyActivity.AsEnumerable()
                                 Where p.Field(Of String)("CollectionType") = CollectionType
                                 Order By p.Field(Of Int64)("RNo")
                                 Select p.Field(Of String)("MonthYear")).ToArray()

            'Get the Total of Orders for each Country.
            Dim y As Decimal() = (From p In dtEMSMonthlyActivity.AsEnumerable()
                                  Where p.Field(Of String)("CollectionType") = CollectionType
                                  Order By p.Field(Of Int64)("RNo")
                                  Select p.Field(Of Decimal)("Payments")).ToArray()

            'Add Series to the Chart.
            Chart1.Series.Add(New Series(CollectionType))
            Chart1.Series(CollectionType).ChartType = SeriesChartType.Column
            Chart1.Series(CollectionType).Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
            'Chart1.Series(CollectionType).Color = Drawing.Color.Red
            Chart1.Series(CollectionType).MarkerStyle = MarkerStyle.None
            Chart1.Series(CollectionType).MarkerSize = 8
            Chart1.Series(CollectionType).Points.DataBindXY(x, y)
        Next

        Chart1.Legends.Add("L1")
        Chart1.Legends(0).Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        Chart1.Legends(0).Enabled = True
        Chart1.Legends(0).Docking = Docking.Bottom
        Chart1.Legends(0).Alignment = Drawing.StringAlignment.Center

        Chart1.Height = 160
        Chart1.Width = 600

        'Bind data to control
        Chart1.DataBind()

        Dim stream As MemoryStream = New MemoryStream
        Chart1.SaveImage(stream, ChartImageFormat.Png)

        Dim chartImage As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(stream.GetBuffer)
        chartImage.SetAbsolutePosition(0, 0)
        'chartImage.ScaleAbsoluteHeight(150)
        'chartImage.ScaleAbsoluteWidth(200)

        Return chartImage
    End Function
#End Region

#Region "KPP Trends"
    Protected Sub GenerateEMSKPPTrendsReport(ByRef pdfDoc As itext.Document, ByRef pdfWrite As PdfWriter)
        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell
        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 98.0F
        tableLayout.SetWidthPercentage(New Single() {840}, itext.PageSize.A4.Rotate())
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 4
        pdfContent.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetLogo())

        ' For Executive Summary
        Dim transportHdr As New PdfPCell()
        transportHdr.BorderWidth = 0
        Dim p As New itext.Paragraph("KEY PERFORMANCE MEASUREMENTS TRENDS", itext.FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148)))
        p.Alignment = itext.Element.ALIGN_CENTER
        transportHdr.AddElement(p)
        pdfContent.AddCell(transportHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        ' For Tranport counts
        Dim pdfTransportMain As New PdfPTable(1)
        Dim pdfTransport As New PdfPTable(1)
        pdfTransportMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfTransportMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfTransportMain.WidthPercentage = 95.0F
        pdfTransport = GetPdfTableForKPPTrends() ' Get Transport Grid Details
        pdfTransportMain.AddCell(pdfTransport)
        pdfContent.AddCell(pdfTransportMain)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        dtEMSKPPTrends = GetEMSSummaryData("KPPTrendsChart")

        Dim pdfBlankCell As New PdfPCell()
        pdfBlankCell.Border = itext.Rectangle.NO_BORDER
        Dim pdfChart As New PdfPTable(New Single() {1, 10, 1, 10, 1, 10, 1})
        pdfChart.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfChart.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfChart.AddCell(pdfBlankCell)
        pdfChart.AddCell(GetKPPTrendsChartImage("TransportRate"))
        pdfChart.AddCell(pdfBlankCell)
        pdfChart.AddCell(GetKPPTrendsChartImage("PaymentRate"))
        pdfChart.AddCell(pdfBlankCell)
        pdfChart.AddCell(GetKPPTrendsChartImage("Aging"))
        pdfChart.AddCell(pdfBlankCell)
        pdfContent.AddCell(pdfChart)

        tableLayout.AddCell(pdfContent)
        pdfDoc.Add(tableLayout)

    End Sub
    Protected Function GetPdfTableForKPPTrends() As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 6

        Dim fntTitle As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntContent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, itext.BaseColor.BLACK)

        Dim transportCell As New PdfPCell()
        transportCell.BorderWidth = 0
        transportCell.PaddingLeft = 1
        transportCell.PaddingRight = 1
        transportCell.AddElement(GetKPPTrendsTable(fntContent, fntTitle, fntContentBold))
        pdfContent.AddCell(transportCell)

        pdfContent.AddCell(GetEmptyRow(2))

        Return pdfContent

    End Function
    Protected Function GetKPPTrendsTable(fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(46)
        pdfTable.WidthPercentage = 100.0F

        dtEMSKPPTrends = GetEMSSummaryData("KPPTrends")

        Dim Cell As New PdfPCell()

        'Title Header Row
        Cell = New PdfPCell(New itext.Phrase("", fntTitle))
        Cell.Colspan = 5
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_LEFT
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormatKPPTrends(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Current Month", fntTitle))
        Cell.Colspan = 8
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormatKPPTrends(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Comparative Rolling QTR", fntTitle))
        Cell.Colspan = 15
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormatKPPTrends(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Comparative Year", fntTitle))
        Cell.Colspan = 9
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormatKPPTrends(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Comparative Over Year", fntTitle))
        Cell.Colspan = 9
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormatKPPTrends(Cell)
        pdfTable.AddCell(Cell)

        Dim iCol As Int16
        For iCol = 1 To 15
            If iCol = 1 Then
                Cell = New PdfPCell(New itext.Phrase(dtEMSKPPTrends.Columns(iCol).ColumnName.ToString(), fntTotalContent))
                Cell.Rowspan = 2
                Cell.Colspan = 5
            ElseIf iCol = 2 Or iCol = 3 Then
                Cell = New PdfPCell(New itext.Phrase(dtEMSKPPTrends.Columns(iCol).ColumnName.ToString(), fntTotalContent))
                Cell.Rowspan = 2
                Cell.Colspan = 3
            ElseIf iCol = 4 Then
                Cell = New PdfPCell(New itext.Phrase(dtEMSKPPTrends.Columns(iCol).ColumnName.ToString(), fntTotalContent))
                Cell.Rowspan = 2
                Cell.Colspan = 2
            ElseIf iCol >= 5 And iCol <= 15 Then
                Cell = New PdfPCell(New itext.Phrase(dtEMSKPPTrends.Columns(iCol).ColumnName.ToString(), fntTotalContent))
                Cell.Rowspan = 2
                Cell.Colspan = 3
            End If

            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_MIDDLE
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
            SetCellFormatKPPTrends(Cell)
            pdfTable.AddCell(Cell)
        Next

        Dim VarNewValue As Decimal
        Dim VarOldValue As Decimal
        Dim VarValue As Decimal


        Dim iRow As Int16
        For iRow = 0 To dtEMSKPPTrends.Rows.Count - 2 ' remove header rows and dt default row

            For iCol = 1 To 15
                'Current Month
                If iCol = 1 Then
                    Cell = New PdfPCell(New itext.Phrase(dtEMSKPPTrends.Rows(iRow)(iCol).ToString(), fntTotalContent))
                    Cell.Rowspan = 2
                    Cell.Colspan = 5
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
                    Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
                ElseIf iCol = 2 Or iCol = 3 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData(dtEMSKPPTrends.Rows(iRow)(0).ToString(), dtEMSKPPTrends.Rows(iRow)(iCol).ToString(), 0), fntContent))
                    Cell.Rowspan = 2
                    Cell.Colspan = 3
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
                ElseIf iCol = 4 Then 'Variance
                    VarNewValue = Convert.ToDecimal(dtEMSKPPTrends.Rows(iRow)(iCol - 2).ToString())
                    VarOldValue = Convert.ToDecimal(dtEMSKPPTrends.Rows(iRow)(iCol - 1).ToString())
                    VarValue = If(VarOldValue = 0, 0, (VarNewValue - VarOldValue) / VarOldValue)
                    Cell = New PdfPCell(New itext.Phrase(FormatData("P", VarValue, 1), fntContent))
                    Cell.Rowspan = 2
                    Cell.Colspan = 2
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
                    'Comparitive Rolling Quater
                ElseIf iCol >= 5 And iCol <= 7 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData(dtEMSKPPTrends.Rows(iRow)(0).ToString(), dtEMSKPPTrends.Rows(iRow)(iCol).ToString(), 0), fntContent))
                    Cell.Rowspan = 2
                    Cell.Colspan = 3
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
                ElseIf iCol = 8 Then 'Variance Previous Year Quater
                    VarNewValue = Convert.ToDecimal(dtEMSKPPTrends.Rows(iRow)(iCol - 1).ToString())
                    VarOldValue = Convert.ToDecimal(dtEMSKPPTrends.Rows(iRow)(iCol - 3).ToString())
                    VarValue = If(VarOldValue = 0, 0, (VarNewValue - VarOldValue) / VarOldValue)
                    Cell = New PdfPCell(New itext.Phrase(FormatData("P", VarValue, 1), fntContent))
                    Cell.Rowspan = 2
                    Cell.Colspan = 3
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
                ElseIf iCol = 9 Then  'Variance Previous Quater
                    VarNewValue = Convert.ToDecimal(dtEMSKPPTrends.Rows(iRow)(iCol - 2).ToString())
                    VarOldValue = Convert.ToDecimal(dtEMSKPPTrends.Rows(iRow)(iCol - 3).ToString())
                    VarValue = If(VarOldValue = 0, 0, (VarNewValue - VarOldValue) / VarOldValue)
                    Cell = New PdfPCell(New itext.Phrase(FormatData("P", VarValue, 1), fntContent))
                    Cell.Rowspan = 2
                    Cell.Colspan = 3
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE

                    'FYTD
                ElseIf iCol >= 10 And iCol <= 11 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData(dtEMSKPPTrends.Rows(iRow)(0).ToString(), dtEMSKPPTrends.Rows(iRow)(iCol).ToString(), 0), fntContent))
                    Cell.Rowspan = 2
                    Cell.Colspan = 3
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER

                    Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
                ElseIf iCol = 12 Then
                    VarNewValue = Convert.ToDecimal(dtEMSKPPTrends.Rows(iRow)(iCol - 1).ToString())
                    VarOldValue = Convert.ToDecimal(dtEMSKPPTrends.Rows(iRow)(iCol - 2).ToString())
                    VarValue = If(VarOldValue = 0, 0, (VarNewValue - VarOldValue) / VarOldValue)
                    Cell = New PdfPCell(New itext.Phrase(FormatData("P", VarValue, 1), fntContent))
                    Cell.Rowspan = 2
                    Cell.Colspan = 3
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE

                    'Fiscal Over Year
                ElseIf iCol >= 13 And iCol <= 14 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData(dtEMSKPPTrends.Rows(iRow)(0).ToString(), dtEMSKPPTrends.Rows(iRow)(iCol).ToString(), 0), fntContent))
                    Cell.Rowspan = 2
                    Cell.Colspan = 3
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
                ElseIf iCol = 15 Then  'Variance Previous Quater
                    VarNewValue = Convert.ToDecimal(dtEMSKPPTrends.Rows(iRow)(iCol - 1).ToString())
                    VarOldValue = Convert.ToDecimal(dtEMSKPPTrends.Rows(iRow)(iCol - 2).ToString())
                    VarValue = If(VarOldValue = 0, 0, (VarNewValue - VarOldValue) / VarOldValue)
                    Cell = New PdfPCell(New itext.Phrase(FormatData("P", VarValue, 1), fntContent))
                    Cell.Rowspan = 2
                    Cell.Colspan = 3
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE

                End If
                SetCellFormatKPPTrends(Cell)
                pdfTable.AddCell(Cell)
            Next
        Next

        Return pdfTable
    End Function
    Protected Function GetKPPTrendsChartImage(strChartType As String) As iTextSharp.text.Image

        Dim Chart1 As New Chart

        If strChartType = "TransportRate" Then
            Chart1.Series.Add("Charge Per Transport")
            Chart1.Series.Add("Payment Per Transport")
            Chart1.ChartAreas.Add("CA1")
            Chart1.Series("Charge Per Transport").ChartArea = "CA1"
            Chart1.Series("Charge Per Transport").ChartType = SeriesChartType.Column
            Chart1.Series("Payment Per Transport").ChartArea = "CA1"
            Chart1.Series("Payment Per Transport").ChartType = SeriesChartType.Column

        ElseIf strChartType = "PaymentRate" Then
            Chart1.Series.Add("GCR")
            Chart1.Series.Add("NCR")
            Chart1.ChartAreas.Add("CA1")
            Chart1.Series("GCR").ChartArea = "CA1"
            Chart1.Series("GCR").ChartType = SeriesChartType.Column
            Chart1.Series("NCR").ChartArea = "CA1"
            Chart1.Series("NCR").ChartType = SeriesChartType.Column

        ElseIf strChartType = "Aging" Then
            'Chart1.Series.Add("DaysInAR")
            Chart1.Series.Add("PercentAR120")
            Chart1.ChartAreas.Add("CA1")
            'Chart1.Series("DaysInAR").ChartArea = "CA1"
            'Chart1.Series("DaysInAR").ChartType = SeriesChartType.Column
            Chart1.Series("PercentAR120").ChartArea = "CA1"
            Chart1.Series("PercentAR120").ChartType = SeriesChartType.Column
        End If

        Chart1.DataSource = dtEMSKPPTrends

        'Configure chart area
        Chart1.ChartAreas("CA1").AxisX.Interval = 1
        Chart1.ChartAreas("CA1").AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray
        Chart1.ChartAreas("CA1").AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray
        Chart1.ChartAreas("CA1").AxisX.LabelStyle.Angle = -90
        Chart1.ChartAreas("CA1").AxisX.LabelStyle.Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        Chart1.ChartAreas("CA1").AxisY.LabelStyle.Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)

        If strChartType = "TransportRate" Then
            'Configure Column Chart
            Chart1.Series("Charge Per Transport").Font = New System.Drawing.Font("Arial", 6, System.Drawing.FontStyle.Regular)
            Chart1.Series("Charge Per Transport").Color = Drawing.Color.CornflowerBlue
            Chart1.Series("Charge Per Transport").MarkerStyle = MarkerStyle.None
            Chart1.Series("Charge Per Transport").MarkerSize = 8
            Chart1.Series("Charge Per Transport").XValueMember = dtEMSKPPTrends.Columns("MonthYear").ToString
            Chart1.Series("Charge Per Transport").YValueMembers = dtEMSKPPTrends.Columns("CPT").ToString

            'Configure Column Chart
            Chart1.Series("Payment Per Transport").Font = New System.Drawing.Font("Arial", 6, System.Drawing.FontStyle.Regular)
            Chart1.Series("Payment Per Transport").Color = Drawing.Color.Orange
            Chart1.Series("Payment Per Transport").MarkerStyle = MarkerStyle.None
            Chart1.Series("Payment Per Transport").MarkerSize = 8
            Chart1.Series("Payment Per Transport").XValueMember = dtEMSKPPTrends.Columns("MonthYear").ToString()
            Chart1.Series("Payment Per Transport").YValueMembers = dtEMSKPPTrends.Columns("RPT").ToString()
            Chart1.ChartAreas("CA1").RecalculateAxesScale()

        ElseIf strChartType = "PaymentRate" Then
            'Configure Column Chart
            Chart1.Series("GCR").Font = New System.Drawing.Font("Arial", 6, System.Drawing.FontStyle.Regular)
            Chart1.Series("GCR").Color = Drawing.Color.CornflowerBlue
            Chart1.Series("GCR").MarkerStyle = MarkerStyle.None
            Chart1.Series("GCR").MarkerSize = 8
            Chart1.Series("GCR").XValueMember = dtEMSKPPTrends.Columns("MonthYear").ToString
            Chart1.Series("GCR").YValueMembers = dtEMSKPPTrends.Columns("GCR").ToString

            'Configure Column Chart
            Chart1.Series("NCR").Font = New System.Drawing.Font("Arial", 6, System.Drawing.FontStyle.Regular)
            Chart1.Series("NCR").Color = Drawing.Color.Orange
            Chart1.Series("NCR").MarkerStyle = MarkerStyle.None
            Chart1.Series("NCR").MarkerSize = 8
            Chart1.Series("NCR").XValueMember = dtEMSKPPTrends.Columns("MonthYear").ToString()
            Chart1.Series("NCR").YValueMembers = dtEMSKPPTrends.Columns("NCR").ToString()
            Chart1.ChartAreas("CA1").RecalculateAxesScale()

        ElseIf strChartType = "Aging" Then
            'Configure Column Chart
            'Chart1.Series("DaysInAR").Font = New System.Drawing.Font("Arial", 6, System.Drawing.FontStyle.Regular)
            'Chart1.Series("DaysInAR").Color = Drawing.Color.CornflowerBlue
            'Chart1.Series("DaysInAR").MarkerStyle = MarkerStyle.None
            'Chart1.Series("DaysInAR").MarkerSize = 8
            'Chart1.Series("DaysInAR").XValueMember = dtEMSKPPTrends.Columns("MonthYear").ToString
            'Chart1.Series("DaysInAR").YValueMembers = dtEMSKPPTrends.Columns("DaysInAR").ToString

            'Configure Column Chart
            Chart1.Series("PercentAR120").Font = New System.Drawing.Font("Arial", 6, System.Drawing.FontStyle.Regular)
            Chart1.Series("PercentAR120").Color = Drawing.Color.Orange
            Chart1.Series("PercentAR120").MarkerStyle = MarkerStyle.None
            Chart1.Series("PercentAR120").MarkerSize = 8
            Chart1.Series("PercentAR120").XValueMember = dtEMSKPPTrends.Columns("MonthYear").ToString()
            Chart1.Series("PercentAR120").YValueMembers = dtEMSKPPTrends.Columns("PercentAR120").ToString()
            Chart1.ChartAreas("CA1").RecalculateAxesScale()

        End If

        Chart1.Legends.Add("L1")
        Chart1.Legends(0).Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        Chart1.Legends(0).Enabled = True
        Chart1.Legends(0).Docking = Docking.Bottom
        Chart1.Legends(0).Alignment = Drawing.StringAlignment.Center

        Chart1.Height = 200
        Chart1.Width = 300

        'Bind data to control
        Chart1.DataBind()

        Dim stream As MemoryStream = New MemoryStream
        Chart1.SaveImage(stream, ChartImageFormat.Png)
        Dim chartImage As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(stream.GetBuffer)
        Return chartImage
    End Function
#End Region

#Region "AR Aging"
    Protected Sub GenerateEMSARAgingReport(ByRef pdfDoc As itext.Document, ByRef pdfWrite As PdfWriter)
        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell
        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 98.0F
        tableLayout.SetWidthPercentage(New Single() {840}, itext.PageSize.A4.Rotate())
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 4
        pdfContent.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetLogo())

        ' For Executive Summary
        Dim transportHdr As New PdfPCell()
        transportHdr.BorderWidth = 0
        Dim p As New itext.Paragraph("ACCOUNT RECEIVABLE AGING REPORT", itext.FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148)))
        p.Alignment = itext.Element.ALIGN_CENTER
        transportHdr.AddElement(p)
        pdfContent.AddCell(transportHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        dtARAging = GetEMSSummaryData("ARAging")

        Dim pdfBlankCell As New PdfPCell()
        pdfBlankCell.Border = itext.Rectangle.NO_BORDER
        Dim pdfChart As New PdfPTable(New Single() {1, 30, 1})
        pdfChart.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfChart.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfChart.AddCell(pdfBlankCell)
        pdfChart.AddCell(GetARAgingChartImage())
        pdfChart.AddCell(pdfBlankCell)
        pdfContent.AddCell(pdfChart)

        ' For Tranport counts
        Dim pdfTransportMain As New PdfPTable(1)
        Dim pdfTransport As New PdfPTable(1)
        pdfTransportMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfTransportMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfTransportMain.WidthPercentage = 95.0F
        pdfTransport = GetPdfTableForARAging() ' Get Transport Grid Details
        pdfTransportMain.AddCell(pdfTransport)
        pdfContent.AddCell(pdfTransportMain)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        tableLayout.AddCell(pdfContent)
        pdfDoc.Add(tableLayout)

    End Sub
    Protected Function GetPdfTableForARAging() As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 6

        Dim fntTitle As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntContent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, itext.BaseColor.BLACK)

        Dim transportCell As New PdfPCell()
        transportCell.BorderWidth = 0
        transportCell.PaddingLeft = 1
        transportCell.PaddingRight = 1
        transportCell.AddElement(GetARAgingTable(fntContent, fntTitle, fntContentBold))
        pdfContent.AddCell(transportCell)

        pdfContent.AddCell(GetEmptyRow(2))

        Return pdfContent

    End Function
    Protected Function GetARAgingTable(fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(33)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()
        'Header
        Dim iCol As Int16
        For iCol = 2 To 17

            Cell = New PdfPCell(New itext.Phrase(dtARAging.Columns(iCol).ColumnName, fntTitle))
            If iCol = 2 Then 'Header
                Cell.Colspan = 3
            ElseIf iCol >= 3 And iCol <= 17 Then 'Header
                Cell.Colspan = 2
            End If
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
            SetMonthlyActivityCellFormat(Cell)
            pdfTable.AddCell(Cell)

        Next

        Dim iRow As Int16
        For iRow = 0 To dtARAging.Rows.Count - 1
            For iCol = 2 To 17
                If iCol = 2 Then 'Header
                    Cell = New PdfPCell(New itext.Phrase(dtARAging.Rows(iRow)(iCol).ToString(), fntTotalContent))
                    Cell.Colspan = 3
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
                    Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
                    SetMonthlyActivityCellFormat(Cell)
                    pdfTable.AddCell(Cell)
                ElseIf iCol >= 3 And iCol <= 16 Then '12 Months
                    Cell = New PdfPCell(New itext.Phrase(FormatData(dtARAging.Rows(iRow)("FormatType").ToString(), Convert.ToDecimal(dtARAging.Rows(iRow)(iCol).ToString()), 0), fntContent))
                    Cell.Colspan = 2
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
                    SetMonthlyActivityCellFormat(Cell)
                    pdfTable.AddCell(Cell)
                ElseIf iCol = 17 Then 'Variance
                    Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtARAging.Rows(iRow)(iCol).ToString()), 0), fntContent))
                    Cell.Colspan = 2
                    Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                    Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
                    SetMonthlyActivityCellFormat(Cell)
                    pdfTable.AddCell(Cell)
                End If
            Next
        Next

        Return pdfTable
    End Function
    Protected Function GetARAgingChartImage() As iTextSharp.text.Image

        Dim dtARAgingChart As New DataTable()
        dtARAgingChart.Columns.Add("RNo", GetType(Integer))
        dtARAgingChart.Columns.Add("AgingDays", GetType(String))
        dtARAgingChart.Columns.Add("AgingPeriod", GetType(String))
        dtARAgingChart.Columns.Add("AgingPercent", GetType(Decimal))
        dtARAgingChart.Columns(0).AutoIncrement = True
        Dim dtRow As DataRow = dtARAgingChart.NewRow
        Dim iCol As Int16
        Dim iRow As Int16
        Dim iRowCount As Int16
        iRowCount = 7
        Dim Q1, Q2, Q3, Q4, RowTotal As Decimal

        Dim RowHeader As String
        RowHeader = ""
        Dim ChartQtrHdr As String
        ChartQtrHdr = ""

        For iRow = 0 To iRowCount

            Q1 = 0
            Q2 = 0
            Q3 = 0
            Q4 = 0

            For iCol = 2 To 14
                If iCol = 2 Then
                    RowHeader = dtARAging.Rows(iRow)(iCol).ToString

                ElseIf iCol >= 3 And iCol <= 5 Then
                    Q1 = Q1 + Convert.ToDecimal(dtARAging.Rows(iRow)(iCol).ToString)
                ElseIf iCol >= 6 And iCol <= 8 Then
                    Q2 = Q2 + Convert.ToDecimal(dtARAging.Rows(iRow)(iCol).ToString)
                ElseIf iCol >= 9 And iCol <= 11 Then
                    Q3 = Q3 + Convert.ToDecimal(dtARAging.Rows(iRow)(iCol).ToString)
                ElseIf iCol >= 12 And iCol <= 14 Then
                    Q4 = Q4 + Convert.ToDecimal(dtARAging.Rows(iRow)(iCol).ToString)
                End If
            Next
            RowTotal = Q1 + Q2 + Q3 + Q4
            If RowTotal = 0 Then
                RowTotal = 1
            End If

            For iCol = 2 To 14
                If iCol = 5 Then
                    dtRow = dtARAgingChart.NewRow
                    dtRow("AgingDays") = RowHeader
                    dtRow("AgingPeriod") = dtARAging.Columns(iCol).ColumnName
                    dtRow("AgingPercent") = (Q1 / RowTotal) * 100
                    dtARAgingChart.Rows.Add(dtRow)
                    If iRow = 0 Then
                        ChartQtrHdr = ChartQtrHdr + dtARAging.Columns(iCol).ColumnName + ","
                    End If
                ElseIf iCol = 8 Then
                    dtRow = dtARAgingChart.NewRow
                    dtRow("AgingDays") = RowHeader
                    dtRow("AgingPeriod") = dtARAging.Columns(iCol).ColumnName
                    dtRow("AgingPercent") = (Q2 / RowTotal) * 100
                    dtARAgingChart.Rows.Add(dtRow)
                    If iRow = 0 Then
                        ChartQtrHdr = ChartQtrHdr + dtARAging.Columns(iCol).ColumnName + ","
                    End If
                ElseIf iCol = 11 Then
                    dtRow = dtARAgingChart.NewRow
                    dtRow("AgingDays") = RowHeader
                    dtRow("AgingPeriod") = dtARAging.Columns(iCol).ColumnName
                    dtRow("AgingPercent") = (Q3 / RowTotal) * 100
                    dtARAgingChart.Rows.Add(dtRow)
                    If iRow = 0 Then
                        ChartQtrHdr = ChartQtrHdr + dtARAging.Columns(iCol).ColumnName + ","
                    End If
                ElseIf iCol = 14 Then
                    dtRow = dtARAgingChart.NewRow
                    dtRow("AgingDays") = RowHeader
                    dtRow("AgingPeriod") = dtARAging.Columns(iCol).ColumnName
                    dtRow("AgingPercent") = (Q4 / RowTotal) * 100
                    dtARAgingChart.Rows.Add(dtRow)
                    If iRow = 0 Then
                        ChartQtrHdr = ChartQtrHdr + dtARAging.Columns(iCol).ColumnName + ","
                    End If
                End If

            Next
        Next

        Dim Chart1 As New Chart
        Chart1.ChartAreas.Add("CA1")

        'Dim T1 As New DataVisualization.Charting.Title()
        'T1.Alignment = Drawing.ContentAlignment.TopCenter
        'T1.ForeColor = Drawing.Color.Blue
        'T1.Font = New System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Regular)
        'T1.Name = "T1"
        'Chart1.Titles.Add(T1)
        'Chart1.Titles("T1").Text = "Account Receivable Aging by Quaterwise"

        Chart1.ChartAreas("CA1").AxisX.Interval = 1
        Chart1.ChartAreas("CA1").AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray
        Chart1.ChartAreas("CA1").AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray
        Chart1.ChartAreas("CA1").AxisX.LabelStyle.Angle = 0
        Chart1.ChartAreas("CA1").AxisX.LabelStyle.Font = New System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Regular)
        Chart1.ChartAreas("CA1").AxisY.LabelStyle.Font = New System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Regular)
        Chart1.ChartAreas("CA1").AxisY.LabelStyle.Format = "{#}%"

        'Chart1.DataSource = dtEMSMonthlyActivity

        'Get the AgingPeriod.
        Dim CollectionTypes As String()
        CollectionTypes = ChartQtrHdr.Trim(",").Split(",")

        'Loop through the Countries.
        For Each CollectionType As String In CollectionTypes

            'Get the Year for each Country.
            Dim x As String() = (From p In dtARAgingChart.AsEnumerable()
                                 Where p.Field(Of String)("AgingPeriod") = CollectionType
                                 Order By p.Field(Of Integer)("RNo")
                                 Select p.Field(Of String)("AgingDays")).ToArray()

            'Get the Total of Orders for each Country.
            Dim y As Decimal() = (From p In dtARAgingChart.AsEnumerable()
                                  Where p.Field(Of String)("AgingPeriod") = CollectionType
                                  Order By p.Field(Of Integer)("RNo")
                                  Select p.Field(Of Decimal)("AgingPercent")).ToArray()

            'Add Series to the Chart.
            Chart1.Series.Add(New Series(CollectionType))
            Chart1.Series(CollectionType).ChartType = SeriesChartType.Column
            Chart1.Series(CollectionType).Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
            'Chart1.Series(CollectionType).Color = Drawing.Color.Red
            Chart1.Series(CollectionType).MarkerStyle = MarkerStyle.None
            Chart1.Series(CollectionType).MarkerSize = 8
            Chart1.Series(CollectionType).Points.DataBindXY(x, y)
        Next

        Chart1.Legends.Add("L1")
        Chart1.Legends(0).Font = New System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Regular)
        Chart1.Legends(0).Enabled = True
        Chart1.Legends(0).Docking = Docking.Bottom
        Chart1.Legends(0).Alignment = Drawing.StringAlignment.Center

        Chart1.Height = 350
        Chart1.Width = 1500

        'Bind data to control
        Chart1.DataBind()

        Dim stream As MemoryStream = New MemoryStream
        Chart1.SaveImage(stream, ChartImageFormat.Png)

        Dim chartImage As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(stream.GetBuffer)
        'chartImage.SetAbsolutePosition(0, 0)
        'chartImage.ScaleAbsoluteHeight(150)
        'chartImage.ScaleAbsoluteWidth(200)

        Return chartImage

    End Function
#End Region

#Region "Collection Statistics"
    Protected Sub GenerateCollectionStatisticsReport(ByRef pdfDoc As itext.Document, ByRef pdfWrite As PdfWriter)
        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell
        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 98.0F
        tableLayout.SetWidthPercentage(New Single() {840}, itext.PageSize.A4.Rotate())
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 4
        pdfContent.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetLogo())

        ' For Executive Summary
        Dim transportHdr As New PdfPCell()
        transportHdr.BorderWidth = 0
        Dim p As New itext.Paragraph("COLLECTION STATISTICS REPORT", itext.FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148)))
        p.Alignment = itext.Element.ALIGN_CENTER
        transportHdr.AddElement(p)
        pdfContent.AddCell(transportHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        ' For Tranport counts
        Dim pdfTransportMain As New PdfPTable(1)
        Dim pdfTransport As New PdfPTable(1)
        pdfTransportMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfTransportMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfTransportMain.WidthPercentage = 95.0F
        pdfTransport = GetPdfTableForCollectionStatistics() ' Get Transport Grid Details
        pdfTransportMain.AddCell(pdfTransport)
        pdfContent.AddCell(pdfTransportMain)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        dtEMSCollectionStatistics = GetEMSSummaryData("CollectionStatisticsChart")

        Dim pdfBlankCell As New PdfPCell()
        pdfBlankCell.Border = itext.Rectangle.NO_BORDER
        Dim pdfChart As New PdfPTable(New Single() {1, 10, 1})
        pdfChart.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfChart.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfChart.AddCell(pdfBlankCell)
        pdfChart.AddCell(GetCollectionStatisticsChartImage("Transport"))
        pdfChart.AddCell(pdfBlankCell)
        pdfContent.AddCell(pdfChart)

        tableLayout.AddCell(pdfContent)
        pdfDoc.Add(tableLayout)

    End Sub
    Protected Function GetPdfTableForCollectionStatistics() As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 6

        Dim fntTitle As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntContent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.BOLD, itext.BaseColor.BLACK)
        Dim fntContentPercent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)

        Dim transportCell As New PdfPCell()
        transportCell.BorderWidth = 0
        transportCell.PaddingLeft = 1
        transportCell.PaddingRight = 1
        transportCell.AddElement(GetCollectionStatisticsTable(fntContent, fntTitle, fntContentBold, fntContentPercent))
        pdfContent.AddCell(transportCell)

        pdfContent.AddCell(GetEmptyRow(2))

        Return pdfContent

    End Function
    Protected Function GetCollectionStatisticsTable(fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font, fntContentPercent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(15)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        'Title Header Row
        Cell = New PdfPCell(New itext.Phrase("", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_LEFT
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Charges", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Collections", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("% of Gross Charges", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        dtEMSCollectionStatistics = GetEMSSummaryData("CollectionStatistics")

        ' Header Details Row
        Dim iCol As Int16
        For iCol = 0 To dtEMSCollectionStatistics.Columns.Count - 1
            Cell = New PdfPCell(New itext.Phrase(dtEMSCollectionStatistics.Columns(iCol).ColumnName.ToString, fntTitle))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
        Next

        Dim iRow As Int16
        For iRow = 0 To dtEMSCollectionStatistics.Rows.Count - 1
            Cell = New PdfPCell(New itext.Phrase(dtEMSCollectionStatistics.Rows(iRow)("Charge Month").ToString(), fntTotalContent))  'AR Period
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtEMSCollectionStatistics.Rows(iRow)("Transports").ToString()), 0), fntContent)) 'Transport
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'Transport Volume
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSCollectionStatistics.Rows(iRow)("Charges").ToString()), 0), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSCollectionStatistics.Rows(iRow)("Adjustments").ToString()), 0), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSCollectionStatistics.Rows(iRow)("NetCharges").ToString()), 0), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'Collections
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSCollectionStatistics.Rows(iRow)("Payments").ToString()), 0), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSCollectionStatistics.Rows(iRow)("Refunds").ToString()), 0), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSCollectionStatistics.Rows(iRow)("NetPayments").ToString()), 0), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            ' Others
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSCollectionStatistics.Rows(iRow)("OtherAdjsutments").ToString()), 0), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSCollectionStatistics.Rows(iRow)("ARBalance").ToString()), 0), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtEMSCollectionStatistics.Rows(iRow)("RPT").ToString()), 0), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            '% of gross Charges
            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtEMSCollectionStatistics.Rows(iRow)("% UnResolved").ToString()), 1), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtEMSCollectionStatistics.Rows(iRow)("ChargeAdj").ToString()), 1), fntContent)) 'RPT
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtEMSCollectionStatistics.Rows(iRow)("NetCollection").ToString()), 1), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)
            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtEMSCollectionStatistics.Rows(iRow)("OtherAdj").ToString()), 1), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)


        Next

        Return pdfTable
    End Function
    Protected Function GetCollectionStatisticsChartImage(strChartType As String) As iTextSharp.text.Image

        Dim Chart1 As New Chart
        Chart1.ChartAreas.Add("CA1")

        Chart1.Series.Add("% UnResolved")
        Chart1.Series.Add("ChargeAdj")
        Chart1.Series.Add("NetCollection")
        Chart1.Series.Add("OtherAdj")

        dtEMSCollectionStatistics.Rows.RemoveAt(0) 'Remove First Row
        dtEMSCollectionStatistics.Rows.RemoveAt(dtEMSCollectionStatistics.Rows.Count - 1) 'Remove Last Row
        dtEMSCollectionStatistics.AcceptChanges()
        Chart1.DataSource = dtEMSCollectionStatistics

        'Configure chart area
        Chart1.ChartAreas("CA1").AxisX.Interval = 1
        Chart1.ChartAreas("CA1").AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray
        Chart1.ChartAreas("CA1").AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray
        Chart1.ChartAreas("CA1").AxisX.LabelStyle.Angle = -45
        Chart1.ChartAreas("CA1").AxisX.LabelStyle.Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        Chart1.ChartAreas("CA1").AxisY.LabelStyle.Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        Chart1.ChartAreas("CA1").AxisY.LabelStyle.Format = "{#}%"


        Chart1.Series("% UnResolved").Font = New System.Drawing.Font("Arial", 3, System.Drawing.FontStyle.Regular)
        Chart1.Series("% UnResolved").ChartType = SeriesChartType.StackedColumn
        Chart1.Series("% UnResolved").Color = Drawing.Color.Orange
        Chart1.Series("% UnResolved").MarkerStyle = MarkerStyle.None
        Chart1.Series("% UnResolved").MarkerSize = 8S
        Chart1.Series("% UnResolved").XValueMember = dtEMSCollectionStatistics.Columns("Charge Month").ToString
        Chart1.Series("% UnResolved").YValueMembers = dtEMSCollectionStatistics.Columns("% UnResolved").ToString()

        Chart1.Series("ChargeAdj").Font = New System.Drawing.Font("Arial", 3, System.Drawing.FontStyle.Regular)
        Chart1.Series("ChargeAdj").ChartType = SeriesChartType.StackedColumn
        Chart1.Series("ChargeAdj").Color = Drawing.Color.Green
        Chart1.Series("ChargeAdj").MarkerStyle = MarkerStyle.None
        Chart1.Series("ChargeAdj").MarkerSize = 8
        Chart1.Series("ChargeAdj").XValueMember = dtEMSCollectionStatistics.Columns("Charge Month").ToString()
        Chart1.Series("ChargeAdj").YValueMembers = dtEMSCollectionStatistics.Columns("ChargeAdj").ToString()

        Chart1.Series("NetCollection").Font = New System.Drawing.Font("Arial", 3, System.Drawing.FontStyle.Regular)
        Chart1.Series("NetCollection").ChartType = SeriesChartType.StackedColumn
        Chart1.Series("NetCollection").Color = Drawing.Color.SkyBlue
        Chart1.Series("NetCollection").MarkerStyle = MarkerStyle.None
        Chart1.Series("NetCollection").MarkerSize = 8
        Chart1.Series("NetCollection").XValueMember = dtEMSCollectionStatistics.Columns("Charge Month").ToString()
        Chart1.Series("NetCollection").YValueMembers = dtEMSCollectionStatistics.Columns("NetCollection").ToString()

        Chart1.Series("OtherAdj").Font = New System.Drawing.Font("Arial", 3, System.Drawing.FontStyle.Regular)
        Chart1.Series("OtherAdj").ChartType = SeriesChartType.StackedColumn
        Chart1.Series("OtherAdj").Color = Drawing.Color.Brown
        Chart1.Series("OtherAdj").MarkerStyle = MarkerStyle.None
        Chart1.Series("OtherAdj").MarkerSize = 8
        Chart1.Series("OtherAdj").XValueMember = dtEMSCollectionStatistics.Columns("Charge Month").ToString()
        Chart1.Series("OtherAdj").YValueMembers = dtEMSCollectionStatistics.Columns("OtherAdj").ToString()

        Chart1.Legends.Add("L1")
        Chart1.Legends(0).Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        Chart1.Legends(0).Enabled = True
        Chart1.Legends(0).Docking = Docking.Bottom
        Chart1.Legends(0).Alignment = Drawing.StringAlignment.Center

        Chart1.Height = 200
        Chart1.Width = 600

        'Bind data to control
        Chart1.DataBind()

        Dim stream As MemoryStream = New MemoryStream
        Chart1.SaveImage(stream, ChartImageFormat.Png)
        Dim chartImage As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(stream.GetBuffer)
        chartImage.SetAbsolutePosition(0, 0)
        Return chartImage
    End Function

#End Region

#Region "Payer Group"
    Protected Sub GenerateEMSPayerGroupReport(ByRef pdfDoc As itext.Document, ByRef pdfWrite As PdfWriter)
        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell
        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 98.0F
        tableLayout.SetWidthPercentage(New Single() {840}, itext.PageSize.A4.Rotate())
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 4
        pdfContent.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetLogo())

        ' For Executive Summary
        Dim transportHdr As New PdfPCell()
        transportHdr.BorderWidth = 0
        Dim p As New itext.Paragraph("ACCOUNTS RECEIVABLE AGING BY PAYOR GROUP", itext.FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148)))
        p.Alignment = itext.Element.ALIGN_CENTER
        transportHdr.AddElement(p)
        pdfContent.AddCell(transportHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        dtPayerGroup = GetEMSSummaryData("PayerGroup")
        If dtPayerGroup Is Nothing Or dtPayerGroup.Rows.Count < 3 Then
            '' Nothing
        Else

            ' For Tranport counts
            Dim pdfTransportMain As New PdfPTable(1)
            Dim pdfTransport As New PdfPTable(1)
            pdfTransportMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
            pdfTransportMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            pdfTransportMain.WidthPercentage = 95.0F
            pdfTransport = GetPdfTableForPayerGroup() ' Get Transport Grid Details
            pdfTransportMain.AddCell(pdfTransport)
            pdfContent.AddCell(pdfTransportMain)
            pdfContent.AddCell(GetEmptyRow(rHeight))

            Dim pdfBlankCell As New PdfPCell()
            pdfBlankCell.Border = itext.Rectangle.NO_BORDER
            Dim pdfChart As New PdfPTable(New Single() {1, 10, 1})
            pdfChart.DefaultCell.Border = itext.Rectangle.NO_BORDER
            pdfChart.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            pdfChart.AddCell(pdfBlankCell)
            pdfChart.AddCell(GetPayerGroupChartImage("Transport"))
            pdfChart.AddCell(pdfBlankCell)
            pdfContent.AddCell(pdfChart)
        End If

        tableLayout.AddCell(pdfContent)
        pdfDoc.Add(tableLayout)

    End Sub
    Protected Function GetPdfTableForPayerGroup() As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 6

        Dim fntTitle As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntContent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, itext.BaseColor.BLACK)
        Dim fntContentPercent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)

        Dim transportCell As New PdfPCell()
        transportCell.BorderWidth = 0
        transportCell.PaddingLeft = 1
        transportCell.PaddingRight = 1
        transportCell.AddElement(GetPayerGroupTable(fntContent, fntTitle, fntContentBold, fntContentPercent))
        pdfContent.AddCell(transportCell)

        pdfContent.AddCell(GetEmptyRow(2))

        Return pdfContent

    End Function
    Protected Function GetPayerGroupTable(fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font, fntContentPercent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(15)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        'Title Header Row
        Cell = New PdfPCell(New itext.Phrase("Date Of Service", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("AR Amount", fntTitle))
        Cell.Colspan = 13
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Header Details Row 
        Cell = New PdfPCell(New itext.Phrase("Payor", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Total", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Total%", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("0-30", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("31-60", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("61-90", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("91-120", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("121-150", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("151-180", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("181-365", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("366+", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Over120", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("% Over120", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("% Over366+", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Dim iRow As Int16
        For iRow = 0 To dtPayerGroup.Rows.Count - 1
            Cell = New PdfPCell(New itext.Phrase(dtPayerGroup.Rows(iRow)("PayerGroup").ToString(), fntTotalContent))  'Payer Group
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_LEFT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(iRow = dtPayerGroup.Rows.Count - 1, "P", "C"), Convert.ToDecimal(dtPayerGroup.Rows(iRow)("Total").ToString()), If(iRow = dtPayerGroup.Rows.Count - 1, 1, 0)), fntContent)) 'Total
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtPayerGroup.Rows(iRow)("Total%").ToString()), If(iRow = dtPayerGroup.Rows.Count - 1, 1, 0)), fntContent)) 'Total%
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(iRow = dtPayerGroup.Rows.Count - 1, "P", "C"), Convert.ToDecimal(dtPayerGroup.Rows(iRow)("0-30").ToString()), If(iRow = dtPayerGroup.Rows.Count - 1, 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(iRow = dtPayerGroup.Rows.Count - 1, "P", "C"), Convert.ToDecimal(dtPayerGroup.Rows(iRow)("31-60").ToString()), If(iRow = dtPayerGroup.Rows.Count - 1, 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(iRow = dtPayerGroup.Rows.Count - 1, "P", "C"), Convert.ToDecimal(dtPayerGroup.Rows(iRow)("61-90").ToString()), If(iRow = dtPayerGroup.Rows.Count - 1, 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(iRow = dtPayerGroup.Rows.Count - 1, "P", "C"), Convert.ToDecimal(dtPayerGroup.Rows(iRow)("91-120").ToString()), If(iRow = dtPayerGroup.Rows.Count - 1, 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(iRow = dtPayerGroup.Rows.Count - 1, "P", "C"), Convert.ToDecimal(dtPayerGroup.Rows(iRow)("121-150").ToString()), If(iRow = dtPayerGroup.Rows.Count - 1, 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(iRow = dtPayerGroup.Rows.Count - 1, "P", "C"), Convert.ToDecimal(dtPayerGroup.Rows(iRow)("151-180").ToString()), If(iRow = dtPayerGroup.Rows.Count - 1, 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(iRow = dtPayerGroup.Rows.Count - 1, "P", "C"), Convert.ToDecimal(dtPayerGroup.Rows(iRow)("181-365").ToString()), If(iRow = dtPayerGroup.Rows.Count - 1, 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(iRow = dtPayerGroup.Rows.Count - 1, "P", "C"), Convert.ToDecimal(dtPayerGroup.Rows(iRow)("366+").ToString()), If(iRow = dtPayerGroup.Rows.Count - 1, 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(iRow = dtPayerGroup.Rows.Count - 1, "P", "C"), Convert.ToDecimal(dtPayerGroup.Rows(iRow)("Over120").ToString()), If(iRow = dtPayerGroup.Rows.Count - 1, 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtPayerGroup.Rows(iRow)("Over120Percent").ToString()), 0), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtPayerGroup.Rows(iRow)("Over366Percent").ToString()), 0), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

        Next

        Return pdfTable
    End Function
    Protected Function GetPayerGroupChartImage(strChartType As String) As iTextSharp.text.Image

        Dim Chart1 As New Chart
        Chart1.ChartAreas.Add("CA1")

        Chart1.Series.Add("All AR Amount")
        Chart1.Series.Add("AR Amount Over 120")


        dtPayerGroup.Rows.RemoveAt(dtPayerGroup.Rows.Count - 1) 'Remove Last Row
        dtPayerGroup.Rows.RemoveAt(dtPayerGroup.Rows.Count - 1) 'Remove Last Row
        dtPayerGroup.AcceptChanges()
        Chart1.DataSource = dtPayerGroup

        'Configure chart area
        Chart1.ChartAreas("CA1").AxisX.Interval = 1
        Chart1.ChartAreas("CA1").AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray
        Chart1.ChartAreas("CA1").AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray
        Chart1.ChartAreas("CA1").AxisX.LabelStyle.Angle = -45
        Chart1.ChartAreas("CA1").AxisX.LabelStyle.Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        Chart1.ChartAreas("CA1").AxisY.LabelStyle.Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        Chart1.ChartAreas("CA1").AxisY.LabelStyle.Format = "{$###,##0}"

        Chart1.Series("All AR Amount").Font = New System.Drawing.Font("Arial", 3, System.Drawing.FontStyle.Regular)
        Chart1.Series("All AR Amount").ChartType = SeriesChartType.Column
        Chart1.Series("All AR Amount").Color = Drawing.Color.Orange
        Chart1.Series("All AR Amount").MarkerStyle = MarkerStyle.None
        Chart1.Series("All AR Amount").MarkerSize = 8
        Chart1.Series("All AR Amount").XValueMember = dtPayerGroup.Columns("PayerGroup").ToString()
        Chart1.Series("All AR Amount").YValueMembers = dtPayerGroup.Columns("Total").ToString()

        Chart1.Series("AR Amount Over 120").Font = New System.Drawing.Font("Arial", 3, System.Drawing.FontStyle.Regular)
        Chart1.Series("AR Amount Over 120").ChartType = SeriesChartType.Column
        Chart1.Series("AR Amount Over 120").Color = Drawing.Color.Green
        Chart1.Series("AR Amount Over 120").MarkerStyle = MarkerStyle.None
        Chart1.Series("AR Amount Over 120").MarkerSize = 8
        Chart1.Series("AR Amount Over 120").XValueMember = dtPayerGroup.Columns("PayerGroup").ToString()
        Chart1.Series("AR Amount Over 120").YValueMembers = dtPayerGroup.Columns("Over120").ToString()

        Chart1.Legends.Add("L1")
        Chart1.Legends(0).Font = New System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Regular)
        Chart1.Legends(0).Enabled = True
        Chart1.Legends(0).Docking = Docking.Bottom
        Chart1.Legends(0).Alignment = Drawing.StringAlignment.Center

        Chart1.Height = 200
        Chart1.Width = 600

        'Bind data to control
        Chart1.DataBind()

        Dim stream As MemoryStream = New MemoryStream
        Chart1.SaveImage(stream, ChartImageFormat.Png)
        Dim chartImage As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(stream.GetBuffer)
        chartImage.SetAbsolutePosition(0, 0)
        Return chartImage
    End Function
#End Region

#Region "Payer "
    Protected Sub GenerateEMSPayerReport(ByRef pdfDoc As itext.Document, ByRef pdfWrite As PdfWriter)
        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell
        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 98.0F
        tableLayout.SetWidthPercentage(New Single() {840}, itext.PageSize.A4.Rotate())
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 4
        pdfContent.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetLogo())

        ' For Payer
        Dim transportHdr As New PdfPCell()
        transportHdr.BorderWidth = 0
        Dim p As New itext.Paragraph("ACCOUNTS RECEIVABLE AGING BY PAYOR ", itext.FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148)))
        p.Alignment = itext.Element.ALIGN_CENTER
        transportHdr.AddElement(p)
        pdfContent.AddCell(transportHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))


        ' For Tranport counts
        Dim pdfPayerMain As New PdfPTable(1)
        Dim pdfPayer As New PdfPTable(1)
        pdfPayerMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfPayerMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfPayerMain.WidthPercentage = 95.0F
        pdfPayer = GetPdfTableForPayer() ' Get Transport Grid Details
        pdfPayerMain.AddCell(pdfPayer)
        pdfContent.AddCell(pdfPayerMain)
        pdfContent.AddCell(GetEmptyRow(rHeight))


        tableLayout.AddCell(pdfContent)
        pdfDoc.Add(tableLayout)

    End Sub
    Protected Function GetPdfTableForPayer() As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 6

        Dim fntTitle As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntContent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.BOLD, itext.BaseColor.BLACK)
        Dim fntContentPercent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)

        Dim transportCell As New PdfPCell()
        transportCell.BorderWidth = 0
        transportCell.PaddingLeft = 1
        transportCell.PaddingRight = 1
        transportCell.AddElement(GetPayerTable(fntContent, fntTitle, fntContentBold, fntContentPercent))
        pdfContent.AddCell(transportCell)

        pdfContent.AddCell(GetEmptyRow(2))

        Return pdfContent

    End Function
    Protected Function GetPayerTable(fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font, fntContentPercent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(18)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        'Title Header Row
        Cell = New PdfPCell(New itext.Phrase("Date Of Service", fntTitle))
        Cell.Colspan = 5
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("AR Amount", fntTitle))
        Cell.Colspan = 13
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Header Details Row 
        Cell = New PdfPCell(New itext.Phrase("PayorGroup", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Payor", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Total", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Total%", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("0-30", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("31-60", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("61-90", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("91-120", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("121-150", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("151-180", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("181-365", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("366+", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Over120", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("% Over120", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("% Over366+", fntTitle))
        Cell.Colspan = 1
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Dim iRow As Int16
        For iRow = 0 To dtPayer.Rows.Count - 1

            Cell = New PdfPCell(New itext.Phrase(dtPayer.Rows(iRow)("PayerGroup").ToString(), fntTotalContent))  'Payer Group
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_LEFT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(dtPayer.Rows(iRow)("Payer").ToString(), fntTotalContent))  'Payer 
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_LEFT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If (iRow = dtPayer.Rows.Count - 1 And dtPayer.Rows(iRow)("Payer").ToString() = "Percentage") Then
                Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtPayer.Rows(iRow)("Total").ToString()), 1), fntContent)) 'Total
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtPayer.Rows(iRow)("Total").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)


            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtPayer.Rows(iRow)("Total%").ToString()), If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", 1, 0)), fntContent)) 'Total%
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", "P", "C"), Convert.ToDecimal(dtPayer.Rows(iRow)("0-30").ToString()), If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", "P", "C"), Convert.ToDecimal(dtPayer.Rows(iRow)("31-60").ToString()), If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", "P", "C"), Convert.ToDecimal(dtPayer.Rows(iRow)("61-90").ToString()), If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", "P", "C"), Convert.ToDecimal(dtPayer.Rows(iRow)("91-120").ToString()), If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", "P", "C"), Convert.ToDecimal(dtPayer.Rows(iRow)("121-150").ToString()), If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", "P", "C"), Convert.ToDecimal(dtPayer.Rows(iRow)("151-180").ToString()), If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", "P", "C"), Convert.ToDecimal(dtPayer.Rows(iRow)("181-365").ToString()), If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", "P", "C"), Convert.ToDecimal(dtPayer.Rows(iRow)("366+").ToString()), If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData(If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", "P", "C"), Convert.ToDecimal(dtPayer.Rows(iRow)("Over120").ToString()), If(dtPayer.Rows(iRow)("Payer").ToString() = "Percentage", 1, 0)), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtPayer.Rows(iRow)("Over120Percent").ToString()), 0), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtPayer.Rows(iRow)("Over366Percent").ToString()), 0), fntContent))
            Cell.Colspan = 1
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

        Next

        Return pdfTable
    End Function

#End Region

#Region "Modality Analysis"
    Protected Sub GenerateModalityReport(ByRef pdfDoc As itext.Document, ByRef pdfWrite As PdfWriter)
        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell
        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 98.0F
        tableLayout.SetWidthPercentage(New Single() {840}, itext.PageSize.A4.Rotate())
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 4
        pdfContent.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetLogo())

        ' For Executive Summary
        Dim transportHdr As New PdfPCell()
        transportHdr.BorderWidth = 0
        Dim p As New itext.Paragraph("MODALITY ANALYSIS", itext.FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148)))
        p.Alignment = itext.Element.ALIGN_CENTER
        transportHdr.AddElement(p)
        pdfContent.AddCell(transportHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        Dim dsEMSOtherData As DataSet = New DataSet()
        dsEMSOtherData = GetEMSOtherData("Modality")
        dtOtherHeader = dsEMSOtherData.Tables(0)
        dtOtherDetail = dsEMSOtherData.Tables(1)

        ' For Current Month
        Dim pdfTransportMain As New PdfPTable(1)
        Dim pdfTransport As New PdfPTable(1)
        pdfTransportMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfTransportMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfTransportMain.WidthPercentage = 95.0F
        pdfTransport = GetPdfTableForModalityAnalysis("Month")
        pdfTransportMain.AddCell(pdfTransport)
        pdfContent.AddCell(pdfTransportMain)
        pdfContent.AddCell(GetEmptyRow(6))

        pdfTransportMain = New PdfPTable(1)
        pdfTransport = New PdfPTable(1)
        pdfTransportMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfTransportMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfTransportMain.WidthPercentage = 95.0F
        pdfTransport = GetPdfTableForModalityAnalysis("Year")
        pdfTransportMain.AddCell(pdfTransport)
        pdfContent.AddCell(pdfTransportMain)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        tableLayout.AddCell(pdfContent)
        pdfDoc.Add(tableLayout)

    End Sub
    Protected Function GetPdfTableForModalityAnalysis(type As String) As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 6

        Dim fntTitleHeader As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntTitle As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntContent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.BOLD, itext.BaseColor.BLACK)

        Dim transportCell As New PdfPCell()
        transportCell.BorderWidth = 0
        transportCell.PaddingLeft = 1
        transportCell.PaddingRight = 1
        If type = "Month" Then
            transportCell.AddElement(GetModalityTable_For_Month(fntTitle, fntTitleHeader, fntContent, fntContentBold))
        Else
            transportCell.AddElement(GetModalityTable_For_Year(fntTitle, fntTitleHeader, fntContent, fntContentBold))
        End If

        pdfContent.AddCell(transportCell)

        pdfContent.AddCell(GetEmptyRow(2))

        Return pdfContent

    End Function
    Protected Function GetModalityTable_For_Month(fntTitle As iTextSharp.text.Font, fntTitleHeader As iTextSharp.text.Font, fntContent As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(52)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        'Modality Header Row
        Cell = New PdfPCell(New itext.Phrase("CURRENT MONTH VS. 6 MONTH AVERAGE", fntTitleHeader))
        Cell.Colspan = 52
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Title Header Row

        Cell = New PdfPCell(New itext.Phrase("", fntTitleHeader))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(dtOtherHeader.Rows(0)("CM").ToString(), fntTitleHeader))
        Cell.Colspan = 30
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("6 Month Average", fntTitleHeader))
        Cell.Colspan = 18
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Header Details Row 
        Cell = New PdfPCell(New itext.Phrase("Charge Desc.", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Current Month
        Cell = New PdfPCell(New itext.Phrase("Runs", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Gross Charge Header
        Cell = New PdfPCell(New itext.Phrase("Gross Charges", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Ch.%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr. Vs 6 Mth Avg.", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Gross Collection Header
        Cell = New PdfPCell(New itext.Phrase("Gross Collection", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Coll.%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr. Vs 6 Mth Avg.", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Avg Chg Vs Avg Coll
        Cell = New PdfPCell(New itext.Phrase("Avg Chg", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr. Vs 6 Mth Avg.", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Avg Coll.", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr. Vs 6 Mth Avg.", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        '6 Month Average

        Cell = New PdfPCell(New itext.Phrase("Runs", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Charges", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Ch%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Collection", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Coll.% ", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Avg Chg.", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Avg Coll.", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Dim iRow As Int16
        Dim blnLastRow As Boolean
        For iRow = 0 To dtOtherDetail.Rows.Count - 1

            If iRow = dtOtherDetail.Rows.Count - 1 Then
                blnLastRow = True
                fntContent = fntTotalContent
            Else
                blnLastRow = False
            End If

            Cell = New PdfPCell(New itext.Phrase(dtOtherDetail.Rows(iRow)("ChargeDesc").ToString(), fntTotalContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_LEFT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMRuns").ToString()), 0), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'CM Charge
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCharge").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMChargePercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("CMCharge_VS_SMCharge").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If

            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'CM Collection
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCollection").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCollectionPercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("CMCollection_VS_SMCollection").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'Avg Charge Vs Avg Collection
            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCharge").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If

            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMAvgCharge").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("CMAvgCharge_VS_SMAvgCharge").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCollection").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If

            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMAvgCollection").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("CMAvgCollection_VS_SMAvgCollection").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            '6 Month Average
            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMRuns").ToString()), 0), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCharge").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMChargePercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCollection").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCollectionPercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCharge").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If

            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMAvgCharge").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCollection").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMAvgCollection").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

        Next

        Return pdfTable
    End Function
    Protected Function GetModalityTable_For_Year(fntTitle As iTextSharp.text.Font, fntTitleHeader As iTextSharp.text.Font, fntContent As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(52)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        'Modality Header Row
        Cell = New PdfPCell(New itext.Phrase("CURRENT 12 MONTHS VS. PRIOR 12 MONTHS", fntTitleHeader))
        Cell.Colspan = 52
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Title Header Row

        Cell = New PdfPCell(New itext.Phrase("", fntTitleHeader))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(dtOtherHeader.Rows(0)("YTD").ToString(), fntTitleHeader))
        Cell.Colspan = 30
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(dtOtherHeader.Rows(0)("PYTD").ToString(), fntTitleHeader))
        Cell.Colspan = 18
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Header Details Row 
        Cell = New PdfPCell(New itext.Phrase("Charge Desc.", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Current Month
        Cell = New PdfPCell(New itext.Phrase("Runs", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Gross Charge Header
        Cell = New PdfPCell(New itext.Phrase("Gross Charges", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Ch.%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr.Yr Vs Pr.Yr", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Gross Collection Header
        Cell = New PdfPCell(New itext.Phrase("Gross Collection", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Coll.%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr.Yr Vs Pr.Yr", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Avg Chg Vs Avg Coll
        Cell = New PdfPCell(New itext.Phrase("Avg Chg", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr.Yr Vs Pr.Yr", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Avg Coll.", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr.Yr Vs Pr.Yr", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'PYTD

        Cell = New PdfPCell(New itext.Phrase("Runs", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Charges", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Ch%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Collection", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Coll.% ", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Avg Chg.", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Avg Coll.", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Dim iRow As Int16
        Dim blnLastRow As Boolean
        For iRow = 0 To dtOtherDetail.Rows.Count - 1

            If iRow = dtOtherDetail.Rows.Count - 1 Then
                blnLastRow = True
                fntContent = fntTotalContent
            Else
                blnLastRow = False
            End If

            Cell = New PdfPCell(New itext.Phrase(dtOtherDetail.Rows(iRow)("ChargeDesc").ToString(), fntTotalContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_LEFT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDRuns").ToString()), 0), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'CM Charge
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCharge").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDChargePercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("YTDCharge_VS_PYTDCharge").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If

            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'CM Collection
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCollection").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCollectionPercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("YTDCollection_VS_PYTDCollection").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'Avg Charge Vs Avg Collection
            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCharge").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDAvgCharge").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("YTDAvgCharge_VS_PYTDAvgCharge").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCollection").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDAvgCollection").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("YTDAvgCollection_VS_PYTDAvgCollection").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            '6 Month Average
            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDRuns").ToString()), 0), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCharge").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDChargePercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCollection").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCollectionPercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCharge").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDAvgCharge").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCollection").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDAvgCollection").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

        Next

        Return pdfTable
    End Function
#End Region

#Region "PayClass Analysis"
    Protected Sub GeneratePayClassReport(ByRef pdfDoc As itext.Document, ByRef pdfWrite As PdfWriter)
        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell
        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 98.0F
        tableLayout.SetWidthPercentage(New Single() {840}, itext.PageSize.A4.Rotate())
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 4
        pdfContent.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetLogo())

        ' For Executive Summary
        Dim transportHdr As New PdfPCell()
        transportHdr.BorderWidth = 0
        Dim p As New itext.Paragraph("PAYCLASS ANALYSIS", itext.FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148)))
        p.Alignment = itext.Element.ALIGN_CENTER
        transportHdr.AddElement(p)
        pdfContent.AddCell(transportHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        Dim dsEMSOtherData As DataSet = New DataSet()
        dsEMSOtherData = GetEMSOtherData("PayClassAnalysis")
        dtOtherHeader = dsEMSOtherData.Tables(0)
        dtOtherDetail = dsEMSOtherData.Tables(1)

        ' For Current Month
        Dim pdfTransportMain As New PdfPTable(1)
        Dim pdfTransport As New PdfPTable(1)
        pdfTransportMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfTransportMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfTransportMain.WidthPercentage = 95.0F
        pdfTransport = GetPdfTableForPayClassAnalysis("Month")
        pdfTransportMain.AddCell(pdfTransport)
        pdfContent.AddCell(pdfTransportMain)
        pdfContent.AddCell(GetEmptyRow(6))

        pdfTransportMain = New PdfPTable(1)
        pdfTransport = New PdfPTable(1)
        pdfTransportMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfTransportMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfTransportMain.WidthPercentage = 95.0F
        pdfTransport = GetPdfTableForPayClassAnalysis("Year")
        pdfTransportMain.AddCell(pdfTransport)
        pdfContent.AddCell(pdfTransportMain)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        tableLayout.AddCell(pdfContent)
        pdfDoc.Add(tableLayout)

    End Sub
    Protected Function GetPdfTableForPayClassAnalysis(type As String) As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 6

        Dim fntTitleHeader As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntTitle As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntContent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.BOLD, itext.BaseColor.BLACK)

        Dim transportCell As New PdfPCell()
        transportCell.BorderWidth = 0
        transportCell.PaddingLeft = 1
        transportCell.PaddingRight = 1
        If type = "Month" Then
            transportCell.AddElement(GetPayClassTable_For_Month(fntTitle, fntTitleHeader, fntContent, fntContentBold))
        Else
            transportCell.AddElement(GetPayClassTable_For_Year(fntTitle, fntTitleHeader, fntContent, fntContentBold))
        End If

        pdfContent.AddCell(transportCell)

        pdfContent.AddCell(GetEmptyRow(2))

        Return pdfContent

    End Function
    Protected Function GetPayClassTable_For_Month(fntTitle As iTextSharp.text.Font, fntTitleHeader As iTextSharp.text.Font, fntContent As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(42)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        'Modality Header Row
        Cell = New PdfPCell(New itext.Phrase("CURRENT MONTH VS. 6 MONTH AVERAGE", fntTitleHeader))
        Cell.Colspan = 42
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Title Header Row

        Cell = New PdfPCell(New itext.Phrase("", fntTitleHeader))
        Cell.Colspan = 8
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(dtOtherHeader.Rows(0)("CM").ToString(), fntTitleHeader))
        Cell.Colspan = 20
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("6 Month Average", fntTitleHeader))
        Cell.Colspan = 14
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Header Details Row 
        Cell = New PdfPCell(New itext.Phrase("Payclass", fntTitle))
        Cell.Colspan = 8
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Current Month
        Cell = New PdfPCell(New itext.Phrase("Runs", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Gross Charge Header
        Cell = New PdfPCell(New itext.Phrase("Gross Charges", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Ch.%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr. Vs 6 Mth Avg.", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Gross Collection Header
        Cell = New PdfPCell(New itext.Phrase("Gross Collection", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr. Vs 6 Mth Avg.", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr Mth GCR", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        '6 Month Average
        Cell = New PdfPCell(New itext.Phrase("Runs", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Charges", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Ch%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Collection", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("6 Mth GCR", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Dim iRow As Int16
        Dim blnLastRow As Boolean
        For iRow = 0 To dtOtherDetail.Rows.Count - 1

            If iRow = dtOtherDetail.Rows.Count - 1 Then
                blnLastRow = True
                fntContent = fntTotalContent
            Else
                blnLastRow = False
            End If

            Cell = New PdfPCell(New itext.Phrase(dtOtherDetail.Rows(iRow)("PayerReportGroupDescription").ToString(), fntTotalContent))
            Cell.Colspan = 8
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_LEFT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMRuns").ToString()), 0), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'CM Charge
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCharge").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMChargePercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("CMCharge_VS_SMCharge").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If

            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'CM Collection
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCollection").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("CMCollection_VS_SMCollection").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCharge").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCollection").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCharge").ToString()), 1), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMGCRPercent").ToString()), 1), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            '6 Month Average
            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMRuns").ToString()), 0), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCharge").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMChargePercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCollection").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCharge").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCollection").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCharge").ToString()), 1), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMGCRPercent").ToString()), 1), fntContent))
            End If

            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

        Next

        Return pdfTable
    End Function
    Protected Function GetPayClassTable_For_Year(fntTitle As iTextSharp.text.Font, fntTitleHeader As iTextSharp.text.Font, fntContent As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(42)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        'Modality Header Row
        Cell = New PdfPCell(New itext.Phrase("CURRENT 12 MONTHS VS. PRIOR 12 MONTHS", fntTitleHeader))
        Cell.Colspan = 42
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Title Header Row

        Cell = New PdfPCell(New itext.Phrase("", fntTitleHeader))
        Cell.Colspan = 8
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(dtOtherHeader.Rows(0)("YTD").ToString(), fntTitleHeader))
        Cell.Colspan = 20
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(dtOtherHeader.Rows(0)("PYTD").ToString(), fntTitleHeader))
        Cell.Colspan = 14
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Header Details Row 
        Cell = New PdfPCell(New itext.Phrase("Payclass", fntTitle))
        Cell.Colspan = 8
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Current Month
        Cell = New PdfPCell(New itext.Phrase("Runs", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Gross Charge Header
        Cell = New PdfPCell(New itext.Phrase("Gross Charges", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Ch.%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr.Yr Vs Pr.Yr", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Gross Collection Header
        Cell = New PdfPCell(New itext.Phrase("Gross Collection", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr.Yr Vs Pr.Yr", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr. 12Mth GCR", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'PYTD

        Cell = New PdfPCell(New itext.Phrase("Runs", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Charges", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Ch%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Collection", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Prior 12Mth GCR ", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Dim iRow As Int16
        Dim blnLastRow As Boolean
        For iRow = 0 To dtOtherDetail.Rows.Count - 1

            If iRow = dtOtherDetail.Rows.Count - 1 Then
                blnLastRow = True
                fntContent = fntTotalContent
            Else
                blnLastRow = False
            End If

            Cell = New PdfPCell(New itext.Phrase(dtOtherDetail.Rows(iRow)("PayerReportGroupDescription").ToString(), fntTotalContent))
            Cell.Colspan = 8
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_LEFT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDRuns").ToString()), 0), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'CM Charge
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCharge").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDChargePercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("YTDCharge_VS_PYTDCharge").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If

            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'CM Collection
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCollection").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("YTDCollection_VS_PYTDCollection").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCharge").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCollection").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCharge").ToString()), 1), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDGCRPercent").ToString()), 1), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            '6 Month Average
            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDRuns").ToString()), 0), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCharge").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDChargePercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCollection").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCharge").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCollection").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCharge").ToString()), 1), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDGCRPercent").ToString()), 1), fntContent))
            End If


            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

        Next

        Return pdfTable
    End Function
#End Region

#Region "Site Analysis"
    Protected Sub GenerateSiteAnalysisReport(ByRef pdfDoc As itext.Document, ByRef pdfWrite As PdfWriter)
        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell
        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 98.0F
        tableLayout.SetWidthPercentage(New Single() {840}, itext.PageSize.A4.Rotate())
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 4
        pdfContent.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetLogo())

        ' For Executive Summary
        Dim transportHdr As New PdfPCell()
        transportHdr.BorderWidth = 0
        Dim p As New itext.Paragraph("SITE ANALYSIS", itext.FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148)))
        p.Alignment = itext.Element.ALIGN_CENTER
        transportHdr.AddElement(p)
        pdfContent.AddCell(transportHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        ' For Current Month
        Dim pdfTransportMain As New PdfPTable(1)
        Dim pdfTransport As New PdfPTable(1)
        pdfTransportMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
        pdfTransportMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        pdfTransportMain.WidthPercentage = 95.0F
        pdfTransport = GetPdfTableForSiteAnalysis("Month")
        pdfTransportMain.AddCell(pdfTransport)
        pdfContent.AddCell(pdfTransportMain)
        pdfContent.AddCell(GetEmptyRow(6))

        'pdfTransportMain = New PdfPTable(1)
        'pdfTransport = New PdfPTable(1)
        'pdfTransportMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
        'pdfTransportMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        'pdfTransportMain.WidthPercentage = 95.0F
        'pdfTransport = GetPdfTableForSiteAnalysis("Year")
        'pdfTransportMain.AddCell(pdfTransport)
        'pdfContent.AddCell(pdfTransportMain)
        'pdfContent.AddCell(GetEmptyRow(rHeight))

        tableLayout.AddCell(pdfContent)
        pdfDoc.Add(tableLayout)

    End Sub
    Protected Function GetPdfTableForSiteAnalysis(type As String) As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 6

        Dim fntTitleHeader As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntTitle As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntContent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.BOLD, itext.BaseColor.BLACK)

        Dim transportCell As New PdfPCell()
        transportCell.BorderWidth = 0
        transportCell.PaddingLeft = 1
        transportCell.PaddingRight = 1
        If type = "Month" Then
            transportCell.AddElement(GetSiteAnalysisTable_For_Month(fntTitle, fntTitleHeader, fntContent, fntContentBold))
        Else
            transportCell.AddElement(GetSiteAnalysisTable_For_Year(fntTitle, fntTitleHeader, fntContent, fntContentBold))
        End If

        pdfContent.AddCell(transportCell)

        pdfContent.AddCell(GetEmptyRow(2))

        Return pdfContent

    End Function
    Protected Function GetSiteAnalysisTable_For_Month(fntTitle As iTextSharp.text.Font, fntTitleHeader As iTextSharp.text.Font, fntContent As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(56)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        'Modality Header Row
        Cell = New PdfPCell(New itext.Phrase("CURRENT MONTH VS. 6 MONTH AVERAGE", fntTitleHeader))
        Cell.Colspan = 56
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Title Header Row

        Cell = New PdfPCell(New itext.Phrase("", fntTitleHeader))
        Cell.Colspan = 12
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(dtOtherHeader.Rows(0)("CM").ToString(), fntTitleHeader))
        Cell.Colspan = 28
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("6 Month Average", fntTitleHeader))
        Cell.Colspan = 16
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Header Details Row 
        Cell = New PdfPCell(New itext.Phrase("Hospital", fntTitle))
        Cell.Colspan = 12
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Current Month
        Cell = New PdfPCell(New itext.Phrase("Runs", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Gross Charge Header
        Cell = New PdfPCell(New itext.Phrase("Gross Charges", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Ch.%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr. Vs 6 Mth Avg.", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Gross Collection Header
        Cell = New PdfPCell(New itext.Phrase("Gross Collection", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Coll.%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr. Vs 6 Mth Avg.", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Avg Chg Vs Avg Coll
        Cell = New PdfPCell(New itext.Phrase("Avg Chg", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr. Vs 6 Mth Avg.", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Avg Coll.", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr. Vs 6 Mth Avg.", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        '6 Month Average

        Cell = New PdfPCell(New itext.Phrase("Runs", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Charges", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Ch%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Collection", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Coll.% ", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Avg Chg.", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Avg Coll.", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Dim iRow As Int16
        Dim blnLastRow As Boolean
        For iRow = 0 To dtOtherDetail.Rows.Count - 1

            If iRow = dtOtherDetail.Rows.Count - 1 And dtOtherDetail.Rows(iRow)("HospitalName").ToString() = "Total" Then
                blnLastRow = True
                fntContent = fntTotalContent
            Else
                blnLastRow = False
            End If

            Cell = New PdfPCell(New itext.Phrase(dtOtherDetail.Rows(iRow)("HospitalName").ToString(), fntTotalContent))
            Cell.Colspan = 12
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_LEFT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMRuns").ToString()), 0), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'CM Charge
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCharge").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMChargePercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("CMCharge_VS_SMCharge").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If

            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'CM Collection
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCollection").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCollectionPercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("CMCollection_VS_SMCollection").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'Avg Charge Vs Avg Collection
            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCharge").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMAvgCharge").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("CMAvgCharge_VS_SMAvgCharge").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMCollection").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("CMAvgCollection").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("CMAvgCollection_VS_SMAvgCollection").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            '6 Month Average
            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMRuns").ToString()), 0), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCharge").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMChargePercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCollection").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCollectionPercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCharge").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMAvgCharge").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMCollection").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("SMAvgCollection").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

        Next

        Return pdfTable
    End Function
    Protected Function GetSiteAnalysisTable_For_Year(fntTitle As iTextSharp.text.Font, fntTitleHeader As iTextSharp.text.Font, fntContent As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(56)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        'Modality Header Row
        Cell = New PdfPCell(New itext.Phrase("CURRENT 12 MONTHS VS. PRIOR 12 MONTHS", fntTitleHeader))
        Cell.Colspan = 56
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Title Header Row

        Cell = New PdfPCell(New itext.Phrase("", fntTitleHeader))
        Cell.Colspan = 8
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(dtOtherHeader.Rows(0)("YTD").ToString(), fntTitleHeader))
        Cell.Colspan = 30
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase(dtOtherHeader.Rows(0)("PYTD").ToString(), fntTitleHeader))
        Cell.Colspan = 18
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Header Details Row 
        Cell = New PdfPCell(New itext.Phrase("Hospital", fntTitle))
        Cell.Colspan = 8
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        ' Current Month
        Cell = New PdfPCell(New itext.Phrase("Runs", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Gross Charge Header
        Cell = New PdfPCell(New itext.Phrase("Gross Charges", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Ch.%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr.Yr Vs Pr.Yr", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Gross Collection Header
        Cell = New PdfPCell(New itext.Phrase("Gross Collection", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Coll.%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr.Yr Vs Pr.Yr", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Avg Chg Vs Avg Coll
        Cell = New PdfPCell(New itext.Phrase("Avg Chg", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr.Yr Vs Pr.Yr", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Avg Coll.", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Curr.Yr Vs Pr.Yr", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'PYTD

        Cell = New PdfPCell(New itext.Phrase("Runs", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Charges", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Ch%", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Collection", fntTitle))
        Cell.Colspan = 4
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Gross Coll.% ", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Avg Chg.", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Avg Coll.", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Dim iRow As Int16
        Dim blnLastRow As Boolean
        For iRow = 0 To dtOtherDetail.Rows.Count - 1

            If iRow = dtOtherDetail.Rows.Count - 1 Then
                blnLastRow = True
                fntContent = fntTotalContent
            Else
                blnLastRow = False
            End If

            Cell = New PdfPCell(New itext.Phrase(dtOtherDetail.Rows(iRow)("HospitalName").ToString(), fntTotalContent))
            Cell.Colspan = 8
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_LEFT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDRuns").ToString()), 0), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'CM Charge
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCharge").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDChargePercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("YTDCharge_VS_PYTDCharge").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If

            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'CM Collection
            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCollection").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCollectionPercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("YTDCollection_VS_PYTDCollection").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            'Avg Charge Vs Avg Collection
            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCharge").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCharge").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDRuns").ToString()), 0), fntContent))
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDAvgCharge").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("YTDAvgCharge_VS_PYTDAvgCharge").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDCollection").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("YTDAvgCollection").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                Cell = New PdfPCell(New itext.Phrase("", fntContent))
            ElseIf dtOtherDetail.Rows(iRow)("YTDAvgCollection_VS_PYTDAvgCollection").ToString() = "1" Then
                Cell = New PdfPCell(imgUp)
            Else
                Cell = New PdfPCell(imgDown)
            End If
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            '6 Month Average
            Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDRuns").ToString()), 0), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCharge").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDChargePercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCollection").ToString()), 0), fntContent))
            Cell.Colspan = 4
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("P", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCollectionPercent").ToString()), 1), fntContent))
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCharge").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDAvgCharge").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            If blnLastRow Then
                If Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDRuns").ToString()) > 0 Then
                    Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDCollection").ToString()) / Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDRuns").ToString()), 0), fntContent))
                Else
                    Cell = New PdfPCell(New itext.Phrase("", fntContent))
                End If
            Else
                Cell = New PdfPCell(New itext.Phrase(FormatData("N", Convert.ToDecimal(dtOtherDetail.Rows(iRow)("PYTDAvgCollection").ToString()), 0), fntContent))
            End If
            Cell.Colspan = 2
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_RIGHT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

        Next

        Return pdfTable
    End Function
#End Region

#Region "Collection Schedule"
    Protected Sub GenerateCollectionScheduleReport(ByRef pdfDoc As itext.Document, ByRef pdfWrite As PdfWriter)
        Dim tableLayout As New PdfPTable(1)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell
        ApplyBorder(pdfDoc, pdfWrite)
        tableLayout.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER
        tableLayout.WidthPercentage = 98.0F
        tableLayout.SetWidthPercentage(New Single() {840}, itext.PageSize.A4.Rotate())
        tableLayout.HorizontalAlignment = 1

        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 4
        pdfContent.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        pdfContent.AddCell(GetLogo())

        ' For Executive Summary
        Dim transportHdr As New PdfPCell()
        transportHdr.BorderWidth = 0
        Dim p As New itext.Paragraph("COLLECTION SCHEDULE REPORT", itext.FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148)))
        p.Alignment = itext.Element.ALIGN_CENTER
        transportHdr.AddElement(p)
        pdfContent.AddCell(transportHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        Dim dsEMSOtherData As DataSet = New DataSet()
        dsEMSOtherData = GetEMSOtherData("CollectionSchedule")
        dtOtherHeader = dsEMSOtherData.Tables(1)
        If dtOtherHeader Is Nothing Or dtOtherHeader.Rows.Count < 3 Then
            '' NothingdtOtherHeader
        Else

            ' For Tranport counts
            Dim pdfTransportMain As New PdfPTable(1)
            Dim pdfTransport As New PdfPTable(1)
            pdfTransportMain.DefaultCell.Border = itext.Rectangle.NO_BORDER
            pdfTransportMain.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            pdfTransportMain.WidthPercentage = 95.0F
            pdfTransport = GetPdfTableForCollectionSchedule() ' Get Transport Grid Details
            pdfTransportMain.AddCell(pdfTransport)
            pdfContent.AddCell(pdfTransportMain)
            pdfContent.AddCell(GetEmptyRow(rHeight))

        End If

        tableLayout.AddCell(pdfContent)
        pdfDoc.Add(tableLayout)

    End Sub
    Protected Function GetPdfTableForCollectionSchedule() As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 6

        Dim fntTitle As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.BOLD, itext.BaseColor.WHITE)
        Dim fntContent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)
        Dim fntContentBold As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.BOLD, itext.BaseColor.BLACK)
        Dim fntContentPercent As iTextSharp.text.Font = itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.NORMAL, itext.BaseColor.BLACK)

        Dim transportCell As New PdfPCell()
        transportCell.BorderWidth = 0
        transportCell.PaddingLeft = 1
        transportCell.PaddingRight = 1
        transportCell.AddElement(GetCollectionScheduleTable(fntContent, fntTitle, fntContentBold, fntContentPercent))
        pdfContent.AddCell(transportCell)

        pdfContent.AddCell(GetEmptyRow(2))

        Return pdfContent

    End Function
    Protected Function GetCollectionScheduleTable(fntContent As iTextSharp.text.Font, fntTitle As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font, fntContentPercent As iTextSharp.text.Font) As PdfPTable

        Dim pdfTable As New PdfPTable(39)
        pdfTable.WidthPercentage = 100.0F

        Dim Cell As New PdfPCell()

        ' Header Details Row 
        Cell = New PdfPCell(New itext.Phrase("Month Year", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Charges", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Collections", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Current Month", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Month1", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Month2", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Month3", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Month4", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Month5", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Month6", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Month7", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Month8", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Month9", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Month10", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Month11", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("Month12", fntTitle))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New itext.Phrase("After 1 Year", fntTitle))
        Cell.Colspan = 3
        Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
        Cell.BackgroundColor = New itext.BaseColor(0, 43, 73)
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Dim iRow As Int16
        Dim iCol As Int16
        For iRow = 0 To dtOtherHeader.Rows.Count - 1

            Cell = New PdfPCell(New itext.Phrase(dtOtherHeader.Rows(iRow)("MonthYear").ToString(), fntTotalContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_LEFT
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            Cell.BackgroundColor = New itext.BaseColor(231, 230, 230)
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherHeader.Rows(iRow)("Charges").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherHeader.Rows(iRow)("Collections").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherHeader.Rows(iRow)("CurrentMonth").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            iCol = 4
            For iCol = 4 To 15
                Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherHeader.Rows(iRow)(iCol).ToString()), 0), fntContent))
                Cell.Colspan = 2
                Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
                Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
                SetCellFormat(Cell)
                pdfTable.AddCell(Cell)
            Next

            Cell = New PdfPCell(New itext.Phrase(FormatData("C", Convert.ToDecimal(dtOtherHeader.Rows(iRow)("After1Year").ToString()), 0), fntContent))
            Cell.Colspan = 3
            Cell.HorizontalAlignment = itext.Rectangle.ALIGN_CENTER
            Cell.VerticalAlignment = itext.Rectangle.ALIGN_MIDDLE
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

        Next

        Return pdfTable
    End Function

#End Region

    Protected Function SetCellFormat(ByRef pdfcell As PdfPCell)

        pdfcell.BorderColor = New itext.BaseColor(169, 169, 169)
        pdfcell.BorderWidth = 1
        pdfcell.PaddingTop = 2
        pdfcell.PaddingBottom = 2
        pdfcell.PaddingLeft = 2
        pdfcell.PaddingRight = 2

        Return pdfcell
    End Function

    Protected Function SetCellFormatExecutiveReview(ByRef pdfcell As PdfPCell)

        pdfcell.BorderColor = New itext.BaseColor(169, 169, 169)
        pdfcell.BorderWidth = 1
        pdfcell.PaddingTop = 4
        pdfcell.PaddingBottom = 4
        pdfcell.PaddingLeft = 4
        pdfcell.PaddingRight = 4

        Return pdfcell
    End Function

    Protected Function SetMonthlyActivityCellFormat(ByRef pdfcell As PdfPCell)

        pdfcell.BorderColor = New itext.BaseColor(169, 169, 169)
        pdfcell.BorderWidth = 1
        pdfcell.PaddingTop = 4
        pdfcell.PaddingBottom = 4
        pdfcell.PaddingLeft = 4
        pdfcell.PaddingRight = 4

        Return pdfcell
    End Function

    Protected Function SetCellFormatKPPTrends(ByRef pdfcell As PdfPCell)

        pdfcell.BorderColor = New itext.BaseColor(169, 169, 169)
        pdfcell.BorderWidth = 1
        pdfcell.PaddingTop = 3
        pdfcell.PaddingBottom = 4
        pdfcell.PaddingLeft = 3
        pdfcell.PaddingRight = 3

        Return pdfcell
    End Function
    Protected Function GetEmptyRow(rHeight As Integer) As PdfPCell
        Dim epdfCell As New PdfPCell()
        epdfCell.BorderWidth = 0
        epdfCell.MinimumHeight = rHeight
        Return epdfCell
    End Function

    Protected Function GetLogo() As PdfPTable

        Dim img As itext.Image
        img = itext.Image.GetInstance(Server.MapPath("\Images\Logo.jpg"))
        img.ScaleAbsolute(160.0F, 45.0F)
        img.Alignment = itext.Image.ALIGN_LEFT


        Dim pdfTable As New PdfPTable(2)
        pdfTable.PaddingTop = 4
        pdfTable.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        Dim Celllogo As New PdfPCell(img)
        Celllogo.Border = itext.Rectangle.NO_BORDER
        pdfTable.AddCell(Celllogo)

        'For Content
        Dim pdfHdrTable As New PdfPTable(1)
        pdfHdrTable.DefaultCell.VerticalAlignment = PdfPCell.ALIGN_BOTTOM
        pdfHdrTable.DefaultCell.HorizontalAlignment = PdfPCell.ALIGN_LEFT

        Dim Cell As New PdfPCell()
        Cell = New PdfPCell(New itext.Phrase(strCompanyIDFileName, itext.FontFactory.GetFont("Calibri", 10, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148))))
        Cell.Border = itext.Rectangle.NO_BORDER
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        pdfHdrTable.AddCell(Cell)
        Cell = New PdfPCell(New itext.Phrase("Report Date :" + DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt"), itext.FontFactory.GetFont("Calibri", 7, iTextSharp.text.Font.NORMAL, New itext.BaseColor(0, 0, 0))))
        Cell.Border = itext.Rectangle.NO_BORDER
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        pdfHdrTable.AddCell(Cell)

        pdfTable.AddCell(pdfHdrTable)
        pdfTable.DefaultCell.Colspan = 3
        Return pdfTable

    End Function

    Protected Function GetLogoHeader() As PdfPTable

        Dim img As itext.Image
        img = itext.Image.GetInstance(Server.MapPath("\Images\Logo.jpg"))
        img.ScaleAbsolute(380.0F, 105.0F)
        img.Alignment = itext.Image.ALIGN_CENTER


        Dim pdfTable As New PdfPTable(1)
        pdfTable.PaddingTop = 4
        pdfTable.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Logo
        Dim Celllogo As New PdfPCell(img)
        Celllogo.Border = itext.Rectangle.NO_BORDER
        Celllogo.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        pdfTable.AddCell(Celllogo)

        pdfTable.DefaultCell.Colspan = 3
        Return pdfTable

    End Function

    Protected Function GetHeaderContent(type As String) As PdfPTable

        Dim pdfTable As New PdfPTable(1)
        pdfTable.DefaultCell.Border = itext.Rectangle.NO_BORDER

        'For Content
        Dim pdfHdrTable As New PdfPTable(1)
        pdfHdrTable.DefaultCell.VerticalAlignment = PdfPCell.ALIGN_BOTTOM
        pdfHdrTable.DefaultCell.HorizontalAlignment = PdfPCell.ALIGN_CENTER

        Dim Cell As New PdfPCell()

        If type = "Header" Then
            Cell = New PdfPCell(New itext.Phrase("EXECUTIVE PERFORMANCE REPORT", itext.FontFactory.GetFont("Calibri", 16, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148))))
        ElseIf type = "Company" Then
            Cell = New PdfPCell(New itext.Phrase(strCompanyIDFileName, itext.FontFactory.GetFont("Calibri", 14, iTextSharp.text.Font.BOLD, New itext.BaseColor(0, 144, 148))))
        ElseIf type = "ReportMonth" Then
            Dim cutoffdt As Date = Convert.ToDateTime(tbCutOffDate.Text)
            Cell = New PdfPCell(New itext.Phrase("Report Month : " + cutoffdt.ToString("MMMM") + " - " + cutoffdt.Year.ToString(), itext.FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.NORMAL, New itext.BaseColor(0, 0, 0))))
        ElseIf type = "Misc" Then
            Cell = New PdfPCell(New itext.Phrase("Include Misc Debit/Credit in Net Charges: Yes", itext.FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.NORMAL, New itext.BaseColor(0, 0, 0))))
        ElseIf type = "Description" Then
            Dim strdesc As String = "The Executive Performance Report Package presents a comprehensive monthly view of the practice through a series of reports. View major production measures and performance metrics. Track month to month over 12 months and compare metrics year to year."
            Cell = New PdfPCell(New itext.Phrase(strdesc, itext.FontFactory.GetFont("Calibri", 10, iTextSharp.text.Font.NORMAL, New itext.BaseColor(0, 0, 0))))
        End If

        Cell.Border = itext.Rectangle.NO_BORDER
        Cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER
        pdfHdrTable.AddCell(Cell)

        pdfTable.AddCell(pdfHdrTable)
        Return pdfTable

    End Function

    Protected Sub ApplyBorder(ByRef pdfDoc As itext.Document, ByRef pdfWrite As PdfWriter)

        Dim content As PdfContentByte
        Dim rect As New iTextSharp.text.Rectangle(pdfDoc.PageSize)
        Dim BordClr As New itext.BaseColor(0, 144, 148)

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

    Protected Function FormatData(type As String, value As Decimal, DigitsNum As Int16) As String

        Dim returnData As String
        returnData = value.ToString()
        If type = "C" Then
            returnData = FormatCurrency(value, DigitsNum)
            'If returnData.Contains("(") Then
            '    returnData = returnData.Replace("($", "-$").Replace(")", "")
            'Else
            '    returnData = returnData
            'End If
        ElseIf type = "N" Then
            returnData = FormatNumber(value, DigitsNum)
        ElseIf type = "D1" Then
            returnData = FormatNumber(value, 1)
        ElseIf type = "D2" Then
            returnData = FormatNumber(value, 2)
        ElseIf type = "P" Then
            returnData = FormatPercent(value, DigitsNum, TriState.UseDefault, TriState.True)
        End If

        Return returnData
    End Function


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("AccountSummaryReport.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class