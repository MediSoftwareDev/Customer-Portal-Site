Imports System.IO
Imports System.Data.SqlClient
Imports System.Data
Imports OfficeOpenXml
Public Class FacilitySummaryReport
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Not IsPostBack Then
            lbError.Text = ""
            SharedFunctions.PopulateVendorGroupDropdown(ddlVendorGroup)
            PopulateClientDdl()
        End If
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

            'lstClients
            lstClients.Items.Insert(0, New ListItem(" -- Select All -- ", 0))
            lstClients.SelectedIndex = 0

        Catch ex As Exception
            Throw ex
        Finally

        End Try
    End Sub

    Protected Sub btnRunReport_Click(sender As Object, e As EventArgs) Handles btnRunReport.Click

        Dim CompanyID As String 'Build list below
        Dim dtSource As New DataTable()

        Try
            'Populate CompanyID
            CompanyID = String.Empty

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
            Else  'if not select all

                For Each item As ListItem In lstClients.Items
                    If item.Selected Then
                        'CompanyID = item.Value

                        'Added 6-22-19 - create comma separated list of comapnyID - replaces line above
                        If CompanyID = String.Empty Then
                            CompanyID = item.Value
                        Else
                            CompanyID = CompanyID & "," & item.Value
                        End If


                    End If
                Next
            End If


            Dim cmd As New SqlCommand()

            Dim daFacility As New SqlDataAdapter
            Dim cbSQLCommands As New SqlCommandBuilder

            ' Connect to database
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandTimeout = 600
            'cmd.CommandText = "spRpt_GetCompanyList"
            cmd.CommandText = "spRpt_FacilitySummaryReport"
            cmd.Parameters.Add("@ClientID", SqlDbType.VarChar).Value = CompanyID
            cmd.Parameters.Add("@ReportType", SqlDbType.VarChar).Value = ddlReportType.SelectedValue.ToString()
            cmd.Parameters.Add("@AgingDate", SqlDbType.VarChar).Value = tbAgingDate.Text.ToString()
            cmd.Parameters.Add("@ESSplit", SqlDbType.VarChar).Value = rdbtnESSplit.SelectedItem.Value.ToString()
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            daFacility.SelectCommand = cmd
            daFacility.Fill(dtSource)

        Catch ex As Exception
            LogPageError("btnRunReport", ex.Message)
        End Try

        ExportToExcel("FacilitySummaryReport.xlsx", dtSource)

    End Sub

    Private Sub ExportToExcel(ByVal strFileName As String, ByVal dtFacilityPayer As DataTable)
        ''This export method uses the EPPlus open source library (see references)
        Dim excel As ExcelPackage = New ExcelPackage()
        Dim workSheet = excel.Workbook.Worksheets.Add(ddlReportType.SelectedValue.ToString())
        Dim totalCols = dtFacilityPayer.Columns.Count
        Dim totalRows = dtFacilityPayer.Rows.Count
        For col = 1 To totalCols
            workSheet.Cells(1, col).Value = (dtFacilityPayer.Columns(col - 1).ColumnName).Replace("@", " ").Replace("_Payments", " Payments")
            workSheet.Cells(1, col).Value = (dtFacilityPayer.Columns(col - 1).ColumnName).Replace("@", " ").Replace("_Charges", " Charges")
            workSheet.Cells(1, col).Value = (dtFacilityPayer.Columns(col - 1).ColumnName).Replace("@", "")
        Next

        For row = 1 To totalRows
            For col = 0 To totalCols - 1
                workSheet.Cells(row + 1, col + 1).Value = dtFacilityPayer.Rows(row - 1)(col)
                'If col = 3 And row <> 1 Then
                '    If Convert.ToInt32(dtFacilityPayer.Rows(row - 1)(col)) = 0 Then
                '        workSheet.Cells("A" & row + 1 & ":D" & row + 1).Style.Fill.PatternType = Style.ExcelFillStyle.Solid
                '        workSheet.Cells("A" & row + 1 & ":D" & row + 1).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightSeaGreen)
                '    End If
                'End If
            Next
        Next

        workSheet.Cells("A1:AA1").Style.Font.Bold = True
        workSheet.Cells("A1:AA1").Style.WrapText = True

        workSheet.Cells("A1:AA1").Style.HorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        workSheet.Cells("A1:C1").Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("A1:C1").Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.White)

        workSheet.Cells("D1:E1").Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("D1:E1").Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray)
        workSheet.Cells("F1:F" & totalRows + 2).Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("F1:F" & totalRows + 2).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightYellow)
        workSheet.Cells("G1:G" & totalRows + 2).Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("G1:G" & totalRows + 2).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen)

        workSheet.Cells("H1:I1").Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("H1:I1").Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray)
        workSheet.Cells("J1:J" & totalRows + 2).Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("J1:J" & totalRows + 2).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightYellow)
        workSheet.Cells("K1:K" & totalRows + 2).Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("K1:K" & totalRows + 2).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen)

        workSheet.Cells("L1:M1").Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("L1:M1").Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray)
        workSheet.Cells("N1:N" & totalRows + 2).Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("N1:N" & totalRows + 2).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightYellow)
        workSheet.Cells("O1:O" & totalRows + 2).Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("O1:O" & totalRows + 2).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen)

        workSheet.Cells("P1:Q1").Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("P1:Q1").Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray)
        workSheet.Cells("R1:R" & totalRows + 2).Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("R1:R" & totalRows + 2).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightYellow)
        workSheet.Cells("S1:S" & totalRows + 2).Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("S1:S" & totalRows + 2).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen)

        workSheet.Cells("T1:U1").Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("T1:U1").Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray)
        workSheet.Cells("V1:V" & totalRows + 2).Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("V1:V" & totalRows + 2).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightYellow)
        workSheet.Cells("W1:W" & totalRows + 2).Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("W1:W" & totalRows + 2).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen)

        workSheet.Cells("X1:Y1").Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("X1:Y1").Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray)
        workSheet.Cells("Z1:Z" & totalRows + 2).Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("Z1:Z" & totalRows + 2).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightYellow)
        workSheet.Cells("AA1:AA" & totalRows + 2).Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        workSheet.Cells("AA1:AA" & totalRows + 2).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen)

        workSheet.Cells("A1:AA" & totalRows + 2).Style.Border.Top.Style = Style.ExcelBorderStyle.Thin
        workSheet.Cells("A1:AA" & totalRows + 2).Style.Border.Bottom.Style = Style.ExcelBorderStyle.Thin
        workSheet.Cells("A1:AA" & totalRows + 2).Style.Border.Right.Style = Style.ExcelBorderStyle.Thin
        workSheet.Cells("A1:AA" & totalRows + 2).Style.Border.Left.Style = Style.ExcelBorderStyle.Thin

        workSheet.Cells("A" & totalRows + 2 & ":AA" & totalRows + 2).Style.Font.Bold = True
        'workSheet.Cells("A" & totalRows + 2 & ":T" & totalRows + 2).Style.Fill.PatternType = Style.ExcelFillStyle.Solid
        'workSheet.Cells("A" & totalRows + 2 & ":T" & totalRows + 2).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen)


        workSheet.Cells("D" & totalRows + 2 & ":D" & totalRows + 2).Formula = "Sum(D2:D" & totalRows + 1 & ")"
        workSheet.Cells("E" & totalRows + 2 & ":E" & totalRows + 2).Formula = "Sum(E2:E" & totalRows + 1 & ")"
        workSheet.Cells("F" & totalRows + 2 & ":F" & totalRows + 2).Formula = "Sum(F2:F" & totalRows + 1 & ")"
        workSheet.Cells("G" & totalRows + 2 & ":G" & totalRows + 2).Formula = "Sum(G2:G" & totalRows + 1 & ")"
        workSheet.Cells("H" & totalRows + 2 & ":H" & totalRows + 2).Formula = "Sum(H2:H" & totalRows + 1 & ")"
        workSheet.Cells("I" & totalRows + 2 & ":I" & totalRows + 2).Formula = "Sum(I2:I" & totalRows + 1 & ")"
        workSheet.Cells("J" & totalRows + 2 & ":J" & totalRows + 2).Formula = "Sum(J2:J" & totalRows + 1 & ")"
        workSheet.Cells("K" & totalRows + 2 & ":K" & totalRows + 2).Formula = "Sum(K2:K" & totalRows + 1 & ")"
        workSheet.Cells("L" & totalRows + 2 & ":L" & totalRows + 2).Formula = "Sum(L2:L" & totalRows + 1 & ")"
        workSheet.Cells("M" & totalRows + 2 & ":M" & totalRows + 2).Formula = "Sum(M2:M" & totalRows + 1 & ")"
        workSheet.Cells("O" & totalRows + 2 & ":O" & totalRows + 2).Formula = "Sum(O2:O" & totalRows + 1 & ")"
        workSheet.Cells("P" & totalRows + 2 & ":P" & totalRows + 2).Formula = "Sum(P2:P" & totalRows + 1 & ")"
        workSheet.Cells("Q" & totalRows + 2 & ":Q" & totalRows + 2).Formula = "Sum(Q2:Q" & totalRows + 1 & ")"
        workSheet.Cells("R" & totalRows + 2 & ":R" & totalRows + 2).Formula = "Sum(R2:R" & totalRows + 1 & ")"
        workSheet.Cells("S" & totalRows + 2 & ":S" & totalRows + 2).Formula = "Sum(S2:S" & totalRows + 1 & ")"
        workSheet.Cells("T" & totalRows + 2 & ":T" & totalRows + 2).Formula = "Sum(T2:T" & totalRows + 1 & ")"
        workSheet.Cells("U" & totalRows + 2 & ":U" & totalRows + 2).Formula = "Sum(U2:U" & totalRows + 1 & ")"
        workSheet.Cells("V" & totalRows + 2 & ":V" & totalRows + 2).Formula = "Sum(V2:V" & totalRows + 1 & ")"
        workSheet.Cells("W" & totalRows + 2 & ":W" & totalRows + 2).Formula = "Sum(W2:W" & totalRows + 1 & ")"
        workSheet.Cells("X" & totalRows + 2 & ":X" & totalRows + 2).Formula = "Sum(X2:X" & totalRows + 1 & ")"
        workSheet.Cells("Y" & totalRows + 2 & ":Y" & totalRows + 2).Formula = "Sum(Y2:Y" & totalRows + 1 & ")"
        workSheet.Cells("Z" & totalRows + 2 & ":Z" & totalRows + 2).Formula = "Sum(Z2:Z" & totalRows + 1 & ")"
        workSheet.Cells("AA" & totalRows + 2 & ":AA" & totalRows + 2).Formula = "Sum(AA2:AA" & totalRows + 1 & ")"

        workSheet.Cells("C" & totalRows + 2 & ":C" & totalRows + 2).Value = "Total"

        workSheet.Cells("C2:C" & totalRows + 2).Style.Numberformat.Format = "#,##0"
        workSheet.Cells("D2:D" & totalRows + 2).Style.Numberformat.Format = "#,##0"
        workSheet.Cells("E2:G" & totalRows + 2).Style.Numberformat.Format = "$##,###.00"
        workSheet.Cells("H2:H" & totalRows + 2).Style.Numberformat.Format = "#,##0"
        workSheet.Cells("I2:K" & totalRows + 2).Style.Numberformat.Format = "$##,###.00"
        workSheet.Cells("L2:L" & totalRows + 2).Style.Numberformat.Format = "#,##0"
        workSheet.Cells("M2:O" & totalRows + 2).Style.Numberformat.Format = "$##,###.00"
        workSheet.Cells("P2:P" & totalRows + 2).Style.Numberformat.Format = "#,##0"
        workSheet.Cells("Q2:S" & totalRows + 2).Style.Numberformat.Format = "$##,###.00"
        workSheet.Cells("T2:T" & totalRows + 2).Style.Numberformat.Format = "#,##0"
        workSheet.Cells("U2:W" & totalRows + 2).Style.Numberformat.Format = "$##,###.00"
        workSheet.Cells("X2:X" & totalRows + 2).Style.Numberformat.Format = "#,##0"
        workSheet.Cells("Y2:AA" & totalRows + 2).Style.Numberformat.Format = "$##,###.00"

        workSheet.Cells.AutoFitColumns()

        Dim memoryStream As New MemoryStream()
        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        Response.AddHeader("content-disposition", "attachment;  filename=" & strFileName)
        excel.SaveAs(memoryStream)
        memoryStream.WriteTo(Response.OutputStream)
        Response.Flush()
        Response.End()

    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("FacilitySummaryReport.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class