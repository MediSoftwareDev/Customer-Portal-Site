
Imports System.Data.SqlClient
Imports iTextSharp.text 'Core PDF Text Functionalities
Imports iTextSharp.text.pdf 'PDF Content
Imports System.IO

Public Class ClientCompare
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Not IsPostBack Then
            lstClients.Items.Clear()
            lbError.Text = ""
            SharedFunctions.PopulateVendorGroupDropdown(ddlVendorGroup)
            PopulateClientDdl()
            EnableReportbtn()
        End If
    End Sub
    Protected Sub ddlVendorGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlVendorGroup.SelectedIndexChanged
        PopulateClientDdl()
        lstSelectedClients.Items.Clear()
    End Sub
    Protected Sub PopulateClientDdl()

        Try
            Dim cmd As New SqlCommand()
            Dim dtSource As New DataTable()
            Dim intIndex As Integer
            Dim liCurrentRow As System.Web.UI.WebControls.ListItem
            Dim daClients As New SqlDataAdapter
            Dim cbSQLCommands As New SqlCommandBuilder

            ' Clear out any existing items
            lstClients.Items.Clear()

            ' Connect to database
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_GetCompanyList"
            cmd.Parameters.Add("@VendorID", SqlDbType.Int).Value = ddlVendorGroup.SelectedValue
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            daClients.SelectCommand = cmd
            daClients.Fill(dtSource)

            With dtSource

                ' Loop through all the records returned in the data set
                For intIndex = 0 To .Rows.Count - 1

                    ' New list item
                    liCurrentRow = New System.Web.UI.WebControls.ListItem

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

        Catch ex As Exception
            Throw ex
        Finally

        End Try
    End Sub

    Protected Sub EnableReportbtn()

        If lstSelectedClients.Items.Count > 0 And lstSelectedClients.Items.Count < 7 Then
            btnRunReport.Enabled = True
        Else
            btnRunReport.Enabled = False
        End If
    End Sub

    Protected Sub btnNext_Click(sender As Object, e As EventArgs)
        'List will hold items to be removed.
        Dim removedItems As List(Of System.Web.UI.WebControls.ListItem) = New List(Of System.Web.UI.WebControls.ListItem)

        'Loop and transfer the Items to Destination ListBox.
        For Each item As System.Web.UI.WebControls.ListItem In lstClients.Items
            If item.Selected Then
                item.Selected = False
                lstSelectedClients.Items.Add(item)
                removedItems.Add(item)
            End If
        Next

        'Loop and remove the Items from the Source ListBox.
        For Each item As System.Web.UI.WebControls.ListItem In removedItems
            lstClients.Items.Remove(item)
        Next
        If lstSelectedClients.Items.Count = 6 Then
            lstClients.Enabled = False
        End If
        EnableReportbtn()

    End Sub

    Protected Sub btnPrevious_Click(sender As Object, e As EventArgs)
        'List will hold items to be removed.
        Dim removedItems As List(Of System.Web.UI.WebControls.ListItem) = New List(Of System.Web.UI.WebControls.ListItem)

        'Loop and transfer the Items to Destination ListBox.
        For Each item As System.Web.UI.WebControls.ListItem In lstSelectedClients.Items
            If item.Selected Then
                item.Selected = False
                lstClients.Items.Add(item)
                removedItems.Add(item)
            End If
        Next

        'Loop and remove the Items from the Source ListBox.
        For Each item As System.Web.UI.WebControls.ListItem In removedItems
            lstSelectedClients.Items.Remove(item)
        Next
        If lstSelectedClients.Items.Count < 6 Then
            lstClients.Enabled = True
        End If
        EnableReportbtn()
    End Sub

    Protected Sub btnUP_Click(sender As Object, e As EventArgs)
        Dim item As Object = lstSelectedClients.SelectedItem
        If Not item Is Nothing Then
            Dim index As Integer = lstSelectedClients.Items.IndexOf(item)
            If index > 0 Then
                lstSelectedClients.Items.RemoveAt(index)
                index -= 1
                lstSelectedClients.Items.Insert(index, item)
                lstSelectedClients.SelectedIndex = index
            End If
        End If
    End Sub

    Protected Sub btnDown_Click(sender As Object, e As EventArgs)
        Dim item As Object = lstSelectedClients.SelectedItem
        If Not item Is Nothing Then
            Dim index As Integer = lstSelectedClients.Items.IndexOf(item)
            If index < lstSelectedClients.Items.Count - 1 Then
                lstSelectedClients.Items.RemoveAt(index)
                index += 1
                lstSelectedClients.Items.Insert(index, item)
                lstSelectedClients.SelectedIndex = index
            End If
        End If
    End Sub

    Protected Sub btnRefreshAll_Click(sender As Object, e As EventArgs)
        lbError.Text = ""
        lstClients.Items.Clear()
        lstSelectedClients.Items.Clear()
        PopulateClientDdl()
        EnableReportbtn()
    End Sub

    Protected Function GetClientData(CompanyID As Integer) As DataTable

        Dim P1BeginDate As String = tbP1BeginDate.Text.ToString()
        Dim P1EndDate As String = tbP1EndDate.Text.ToString()
        P1BeginDate = tbP1BeginDate.Text.ToString()
        P1EndDate = tbP1EndDate.Text.ToString()

        Dim cmd As New SqlCommand()
        Dim dtSource As New DataTable()
        Dim daClients As New SqlDataAdapter
        Dim cbSQLCommands As New SqlCommandBuilder
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "spRpt_ClientCompareByDOE"
        cmd.Parameters.AddWithValue("@CompanyKey", CompanyID)
        cmd.Parameters.AddWithValue("@Period1BeginDate", P1BeginDate)
        cmd.Parameters.AddWithValue("@Period1EndDate", P1EndDate)
        cmd.Connection = SharedFunctions.GetDbConnection()
        cmd.Connection.Open()
        cmd.CommandTimeout = 900
        daClients.SelectCommand = cmd
        daClients.Fill(dtSource)

        cmd.Connection.Close()

        Return dtSource

    End Function

    Protected Sub btnRunReport_Click(sender As Object, e As EventArgs)
        btnRunReport.Enabled = False
        Dim FileName As String
        FileName = "ClientCompare_" & Now().ToString("yyyyMMdd") & ".pdf"
        Dim pdfDoc As New Document(PageSize.A4, 25, 25, 30, 30)
        'Dim fs As New FileStream(Server.MapPath("\Reports\ClientCompare\Simple" & DateTime.Now.ToString("MMddyyyyhhmmss") & ".pdf"), FileMode.Create, FileAccess.Write)
        Dim pdfWrite As PdfWriter = PdfWriter.GetInstance(pdfDoc, Response.OutputStream)
        pdfDoc.Open()
        GeneratePdf(pdfDoc, pdfWrite)
        pdfDoc.Close()
        Response.ContentType = "application/pdf"
        Response.AddHeader("content-disposition", "attachment;filename=" & FileName)
        Response.Cache.SetCacheability(HttpCacheability.NoCache)
        Response.Write(pdfDoc)
        Response.End()
        btnRunReport.Enabled = True
    End Sub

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

        Footer(pdfDoc, pdfWrite)

    End Sub

    Protected Sub Footer(ByRef pdfDoc As Document, ByRef pdfWrite As PdfWriter)
        Dim content As PdfContentByte
        content = pdfWrite.DirectContent

        ColumnText.ShowTextAligned(content, Element.ALIGN_CENTER, New Phrase("All Reports prepared by Date of Entry                                                                                                                  Date Prepared:" + DateTime.Now.ToString("MM/dd/yyyy"), FontFactory.GetFont("Calibri", 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)),
            (pdfDoc.Right - pdfDoc.Left) / 2 + pdfDoc.LeftMargin,
            pdfDoc.Bottom - 12, 0)

    End Sub


    Protected Sub GeneratePdf(ByRef pdfDoc As Document, ByRef pdfWrite As PdfWriter)

        Dim CompanyID As String 'Build list below
        'CompanyID = "359"

        Dim CompanyName As String 'Build list below
        'CompanyName = "CITY OF COLLINSVILLE #346"

        Dim dtSource As New DataTable()
        Dim tableLayout As New PdfPTable(2)
        Dim pdfCell As New PdfPCell
        Dim pdfCellimg As New PdfPCell

        Dim cols As Single()
        cols = New Single() {284, 284}

        Dim img As Image
        img = Image.GetInstance(Server.MapPath("\Images\Logo.jpg"))
        img.ScaleAbsolute(280.0F, 70.0F)
        img.Alignment = Image.ALIGN_CENTER

        If lstSelectedClients.Items.Count > 0 Then
            For iRow = 1 To lstSelectedClients.Items.Count

                CompanyID = lstSelectedClients.Items(iRow - 1).Value
                CompanyName = lstSelectedClients.Items(iRow - 1).Text
                dtSource = GetClientData(CompanyID)

                If ((iRow Mod 2) <> 0) Then
                    tableLayout = New PdfPTable(2)
                    tableLayout.WidthPercentage = 100.0F
                    tableLayout.SetWidthPercentage(cols, PageSize.A4)
                    tableLayout.HorizontalAlignment = 1
                    pdfDoc.NewPage()
                    pdfDoc.Add(img)
                    ApplyBorder(pdfDoc, pdfWrite)
                    tableLayout.DefaultCell.Border = Rectangle.NO_BORDER

                End If
                tableLayout.AddCell(GetPdfTableByClient(dtSource, CompanyName))

                If ((lstSelectedClients.Items.Count Mod 2 <> 0 And iRow = lstSelectedClients.Items.Count)) Then
                    pdfCell = New PdfPCell
                    pdfCell.Border = 0
                    tableLayout.AddCell(pdfCell)
                End If

                pdfDoc.Add(tableLayout)

            Next
        End If

    End Sub

    Protected Function GetEmptyRow(rHeight As Integer) As PdfPCell
        Dim epdfCell As New PdfPCell()
        epdfCell.BorderWidth = 0
        epdfCell.MinimumHeight = rHeight
        Return epdfCell
    End Function


    Protected Function AssignHeader(pLeft As Integer, strVlaue As String) As PdfPCell
        Dim pdfcell As New PdfPCell()
        pdfcell.BorderWidth = 0
        pdfcell.PaddingLeft = pLeft
        Dim p As New Paragraph(strVlaue, FontFactory.GetFont("Calibri", 9, iTextSharp.text.Font.BOLD, BaseColor.BLACK))
        p.Alignment = Element.ALIGN_CENTER
        pdfcell.AddElement(p)
        Return pdfcell
    End Function

    Protected Function GetPdfTableByClient(dtSource As DataTable, strClient As String) As PdfPTable
        Dim pdfContent As New PdfPTable(1)
        Dim rHeight As Integer = 4

        Dim clientHdr As New PdfPCell()
        clientHdr.BorderWidth = 0
        clientHdr.MinimumHeight = rHeight
        Dim p As New Paragraph(strClient, FontFactory.GetFont("Calibri", 10, iTextSharp.text.Font.BOLD, New BaseColor(0, 144, 148)))
        p.Alignment = Element.ALIGN_CENTER
        clientHdr.AddElement(p)

        pdfContent.AddCell(clientHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        pdfContent.AddCell(AssignHeader(28, tbP1BeginDate.Text.ToString() + " to " + tbP1EndDate.Text.ToString()))
        pdfContent.AddCell(GetEmptyRow(rHeight))

        Dim fntContent As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)
        Dim fntTotalContent As iTextSharp.text.Font = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK)

        Dim chargeHdr As New PdfPCell()
        chargeHdr.BorderWidth = 0
        chargeHdr.PaddingLeft = 4
        chargeHdr.PaddingRight = 4
        chargeHdr.AddElement(GetHeaderCharges(dtSource, fntContent, fntTotalContent))
        pdfContent.AddCell(chargeHdr)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        Dim CollectionRate As New PdfPCell()
        CollectionRate.BorderWidth = 0
        CollectionRate.PaddingLeft = 4
        CollectionRate.PaddingRight = 4
        CollectionRate.AddElement(GetCollectionRate(dtSource, fntContent, fntTotalContent))
        pdfContent.AddCell(CollectionRate)
        pdfContent.AddCell(GetEmptyRow(rHeight))

        pdfContent.AddCell(AssignHeader(6, "Charge Detail"))
        pdfContent.AddCell(GetEmptyRow(rHeight))

        Dim chargeDetail As New PdfPCell()
        chargeDetail.BorderWidth = 0
        chargeDetail.PaddingLeft = 4
        chargeDetail.PaddingRight = 4
        chargeDetail.AddElement(GetChargeDetail(dtSource, fntContent, fntTotalContent))
        pdfContent.AddCell(chargeDetail)

        pdfContent.AddCell(AssignHeader(6, "Payment Detail"))
        pdfContent.AddCell(GetEmptyRow(rHeight))

        Dim paymentDetail As New PdfPCell()
        paymentDetail.BorderWidth = 0
        paymentDetail.PaddingLeft = 4
        paymentDetail.PaddingRight = 4
        paymentDetail.AddElement(GetPaymentDetail(dtSource, fntContent, fntTotalContent))
        pdfContent.AddCell(paymentDetail)

        pdfContent.AddCell(GetEmptyRow(rHeight))

        Return pdfContent
    End Function

    Protected Function SetCellFormat(ByRef pdfcell As PdfPCell)

        pdfcell.BorderColor = New BaseColor(169, 169, 169)
        pdfcell.BorderWidth = 1
        pdfcell.PaddingTop = 3
        pdfcell.PaddingBottom = 4
        pdfcell.PaddingLeft = 5
        pdfcell.PaddingRight = 3

        Return pdfcell
    End Function

    Protected Function GetHeaderCharges(dtSource As DataTable, fntContent As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim chargerows() As DataRow = dtSource.Select("ReportDescription = 'Total' and ReportCategory = 'Charges'")
        Dim paymentrows() As DataRow = dtSource.Select("ReportDescription = 'Total' and ReportCategory = 'Payments'")
        Dim paymentrowsNoFee() As DataRow = dtSource.Select("ReportDescription = 'Total' and ReportCategory = 'Payments No Fee'")
        Dim adjustmentrows() As DataRow = dtSource.Select("ReportDescription = 'Total' and ReportCategory = 'Adjustments'")
        Dim adjustmentrowsNoFee() As DataRow = dtSource.Select("ReportDescription = 'Total' and ReportCategory = 'Adjustments No Fee'")
        Dim Writeoffrows() As DataRow = dtSource.Select("ReportDescription = 'Total' and ReportCategory = 'Write-offs'")
        Dim Refunds() As DataRow = dtSource.Select("ReportDescription = 'Total' and ReportCategory = 'Refunds'")

        Dim dclCharges As Decimal
        Dim dclPayments As Decimal
        Dim dclPaymentsNoFee As Decimal
        Dim dclAdjustments As Decimal
        Dim dclAdjustmentsNoFee As Decimal
        Dim dclWriteOff As Decimal
        Dim dclRefunds As Decimal

        dclCharges = Convert.ToDecimal(chargerows(0)(2))
        dclPayments = Convert.ToDecimal(paymentrows(0)(2))
        dclPaymentsNoFee = Convert.ToDecimal(paymentrowsNoFee(0)(2))
        dclAdjustments = Convert.ToDecimal(adjustmentrows(0)(2))
        dclAdjustmentsNoFee = Convert.ToDecimal(adjustmentrowsNoFee(0)(2))
        dclWriteOff = Convert.ToDecimal(Writeoffrows(0)(2))
        dclRefunds = Convert.ToDecimal(Refunds(0)(2))

        Dim pdfTable As New PdfPTable(5)
        pdfTable.WidthPercentage = 80.0F
        pdfTable.HorizontalAlignment = 1

        Dim Cell As New PdfPCell()

        'Total Charges
        Cell = New PdfPCell(New Phrase("Total Charges", fntContent))
        Cell.Colspan = 3
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(FormatCurrency(dclCharges.ToString("0.00")), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Total Payments
        Cell = New PdfPCell(New Phrase("Total Payments", fntContent))
        Cell.Colspan = 3
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(FormatCurrency(dclPayments.ToString("0.00")), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Total Payments No Fee
        Cell = New PdfPCell(New Phrase("Total Payments No Fee", fntContent))
        Cell.Colspan = 3
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(FormatCurrency(dclPaymentsNoFee.ToString("0.00")), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Total Adjustments
        Cell = New PdfPCell(New Phrase("Total Adjustments", fntContent))
        Cell.Colspan = 3
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(FormatCurrency(dclAdjustments.ToString("0.00")), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Total Adjustments No Fee
        Cell = New PdfPCell(New Phrase("Total Adjustments No Fee", fntContent))
        Cell.Colspan = 3
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(FormatCurrency(dclAdjustmentsNoFee.ToString("0.00")), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Total Writeoff
        Cell = New PdfPCell(New Phrase("Total Write-offs", fntContent))
        Cell.Colspan = 3
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(FormatCurrency(dclWriteOff.ToString("0.00")), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Total Refunds
        Cell = New PdfPCell(New Phrase("Total Refunds", fntContent))
        Cell.Colspan = 3
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(FormatCurrency(dclRefunds.ToString("0.00")), fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Return pdfTable
    End Function

    Protected Function GetCollectionRate(dtSource As DataTable, fntContent As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim chargerows() As DataRow = dtSource.Select("ReportDescription = 'Total' and ReportCategory = 'Charges'")
        Dim paymentrows() As DataRow = dtSource.Select("ReportDescription = 'Total' and ReportCategory = 'Payments'")
        Dim adjustmentrows() As DataRow = dtSource.Select("ReportDescription = 'Total' and ReportCategory = 'Adjustments'")
        Dim refundsrows() As DataRow = dtSource.Select("ReportDescription = 'Total' and ReportCategory = 'Refunds'")

        Dim dclCharges As Decimal
        Dim dclPayments As Decimal
        Dim dclAdjustments As Decimal
        Dim dclRefunds As Decimal
        Dim dclChargeCount As Decimal
        Dim dclCollectionRate As Decimal
        Dim dclRPT As Decimal

        dclCharges = Convert.ToDecimal(chargerows(0)(2))
        dclPayments = Convert.ToDecimal(paymentrows(0)(2))
        dclAdjustments = Convert.ToDecimal(adjustmentrows(0)(2))
        dclRefunds = Convert.ToDecimal(refundsrows(0)(2))
        dclChargeCount = Convert.ToDecimal(chargerows(0)(3))

        ' To avoid Divide By Zero Exception
        If dclCharges <= 0 Then
            dclCharges = 1
        End If

        If dclChargeCount <= 0 Then
            dclChargeCount = 1
        End If

        dclCollectionRate = (((dclPayments + dclAdjustments - dclRefunds) * 100) / dclCharges)
        dclRPT = (dclPayments - dclRefunds) / dclChargeCount

        Dim pdfTable As New PdfPTable(5)
        pdfTable.WidthPercentage = 80.0F
        pdfTable.HorizontalAlignment = 1

        Dim Cell As New PdfPCell()

        'Collection Rate
        Cell = New PdfPCell(New Phrase("Collection Rate", fntContent))
        Cell.Colspan = 3
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(dclCollectionRate.ToString("0.0") + "%", fntContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        'Revenue Per Transport
        Cell = New PdfPCell(New Phrase("Revenue Per Transport", fntTotalContent))
        Cell.Colspan = 3
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Cell = New PdfPCell(New Phrase(FormatCurrency(dclRPT.ToString("0.00")), fntTotalContent))
        Cell.Colspan = 2
        Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
        SetCellFormat(Cell)
        pdfTable.AddCell(Cell)

        Return pdfTable
    End Function

    Protected Function GetChargeDetail(dtSource As DataTable, fntContent As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim rows() As DataRow = dtSource.Select("ReportCategory = 'Charges'", "catordr")
        Dim pdfTable As New PdfPTable(14)
        pdfTable.WidthPercentage = 98.0F
        pdfTable.HorizontalAlignment = 1

        Dim iRow As Integer
        Dim Cell As New PdfPCell()
        ' Print the value one column of each DataRow.
        For iRow = 0 To rows.GetUpperBound(0)


            Cell = New PdfPCell(New Phrase(rows(iRow)(1).ToString(), If(iRow = rows.GetUpperBound(0), fntTotalContent, fntContent))) 'Report Description
            Cell.Colspan = 5
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New Phrase(FormatCurrency(Convert.ToDecimal(rows(iRow)(2)).ToString("0.00")), If(iRow = rows.GetUpperBound(0), fntTotalContent, fntContent))) 'Amount
            Cell.Colspan = 4
            Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New Phrase(If(rows(iRow)(1).ToString() = "Mileage", Convert.ToDecimal(rows(iRow)(3)).ToString("0.0"), Convert.ToDecimal(rows(iRow)(3)).ToString("0")), If(iRow = rows.GetUpperBound(0), fntTotalContent, fntContent))) 'count
            Cell.Colspan = 2
            Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New Phrase(rows(iRow)(4).ToString(), If(iRow = rows.GetUpperBound(0), fntTotalContent, fntContent))) 'Percentage
            Cell.Colspan = 3
            Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
            SetCellFormat(Cell)
            If iRow = rows.GetUpperBound(0) Then
                Cell.Border = 0
            End If
            pdfTable.AddCell(Cell)

        Next iRow
        Return pdfTable

    End Function

    Protected Function GetPaymentDetail(dtSource As DataTable, fntContent As iTextSharp.text.Font, fntTotalContent As iTextSharp.text.Font) As PdfPTable

        Dim rows() As DataRow = dtSource.Select("ReportCategory = 'Payments'", "catordr")
        Dim pdfTable As New PdfPTable(16)
        pdfTable.WidthPercentage = 98.0F
        pdfTable.HorizontalAlignment = 1

        Dim iRow As Integer
        Dim Cell As New PdfPCell()
        ' Print the value one column of each DataRow.
        For iRow = 0 To rows.GetUpperBound(0)

            Cell = New PdfPCell(New Phrase(rows(iRow)(1).ToString(), If(iRow = rows.GetUpperBound(0), fntTotalContent, fntContent))) 'Report Description
            Cell.Colspan = 8
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New Phrase(FormatCurrency(Convert.ToDecimal(rows(iRow)(2)).ToString("0.00")), If(iRow = rows.GetUpperBound(0), fntTotalContent, fntContent))) 'Amount
            Cell.Colspan = 5
            Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
            SetCellFormat(Cell)
            pdfTable.AddCell(Cell)

            Cell = New PdfPCell(New Phrase(rows(iRow)(4).ToString(), If(iRow = rows.GetUpperBound(0), fntTotalContent, fntContent))) 'Percentage
            Cell.Colspan = 3
            Cell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT
            SetCellFormat(Cell)
            If iRow = rows.GetUpperBound(0) Then
                Cell.Border = 0
            End If
            pdfTable.AddCell(Cell)

        Next iRow


        Return pdfTable

    End Function

End Class