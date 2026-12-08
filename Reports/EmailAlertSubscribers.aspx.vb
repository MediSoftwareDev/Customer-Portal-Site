
Imports System.Data.SqlClient
Imports System.IO
Imports OfficeOpenXml

Public Class EmailAlertSubscribers
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim Status As String = String.Empty
        If Request.QueryString("status") Is Nothing Then Status = "True" Else Status = Request.QueryString("status")
        If Not IsPostBack OrElse Page.Request.Params("__EVENTTARGET") IsNot Nothing Then
            BindData(OrderDataSource)
        End If

    End Sub

    Protected Sub BindData(ByVal theDatasource As SqlDataSource)
        theDatasource.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings("CustomerPortal").ConnectionString
        theDatasource.DataBind()
    End Sub

    Protected Sub btnExportToExcel_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim gv As GridView = New GridView()

        gv.DataSource = OrderDataSource
        gv.DataBind()
        ExportToExcel("Email-Alert-Subscribers.xlsx", gv)
        gv = Nothing
        gv.Dispose()
    End Sub

    Private Sub ExportToExcel(ByVal strFileName As String, ByVal gv As GridView)
        ''This export method uses the EPPlus open source library (see references)
        Dim users = GetActiveEmailAlertSubscriptions()
        Dim excel As ExcelPackage = New ExcelPackage()
        Dim workSheet = excel.Workbook.Worksheets.Add("Users")
        Dim totalCols = users.Columns.Count
        Dim totalRows = users.Rows.Count
        For col = 1 To totalCols
            workSheet.Cells(1, col).Value = users.Columns(col - 1).ColumnName
        Next

        For row = 1 To totalRows
            For col = 0 To totalCols - 1
                workSheet.Cells(row + 1, col + 1).Value = users.Rows(row - 1)(col)
            Next
        Next

        Using memoryStream = New MemoryStream()
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            Response.AddHeader("content-disposition", "attachment;  filename=" & strFileName)
            excel.SaveAs(memoryStream)
            memoryStream.WriteTo(Response.OutputStream)
            Response.Flush()
            Response.[End]()
        End Using
    End Sub

    Public Function GetActiveEmailAlertSubscriptions() As DataTable
        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUser As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spMaint_GetActiveEmailAlertSubscriptions"
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtUser)
            Return dtUser

        Catch ex As Exception
            SharedFunctions.LogError("Reports - GetActiveEmailAlertSubscriptions", ex.Message)
        Finally
            adapter.Dispose()
            cmd.Dispose()
            dtUser.Dispose()
        End Try

    End Function

    'Private Sub ExportToExcel(ByVal strFileName As String, ByVal gv As GridView)
    '    Response.ClearContent()
    '    Response.AddHeader("content-disposition", "attachment; filename=" & strFileName)
    '    Response.ContentType = "application/ms-excel"
    '    Response.ContentEncoding = System.Text.Encoding.GetEncoding(1252)
    '    Dim sw As System.IO.StringWriter = New System.IO.StringWriter()
    '    Dim htw As HtmlTextWriter = New HtmlTextWriter(sw)
    '    gv.RenderControl(htw)
    '    Response.Write(sw.ToString())
    '    Response.[End]()
    'End Sub


End Class