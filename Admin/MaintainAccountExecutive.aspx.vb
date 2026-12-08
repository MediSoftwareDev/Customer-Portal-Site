
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class MaintainAccountExecutive
    Inherits System.Web.UI.Page

    Dim dsFileType As New DataSet
    Dim dsEditList As New DataSet

    Private Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Then
            ' Allow Page Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = "false" Then
            GetEditList()
            SetGridviewList()
        End If
        lbSaveError.Text = ""

    End Sub

    Private Sub GetEditList()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Dim Search As String
        Search = ""
        If txtSearch.Text <> "" Then
            Search = txtSearch.Text.Trim()
        End If

        Sql = "select E.Company_ID, E.AcctExecName as OrigAcctExec, C.CompanyName, C.AccessCode as CompanyNumber, E.AcctExecName, " &
                "E.AcctExecPhoneNumber as OrigAcctExecPhoneNumber, AcctExecPhoneNumber,E.AcctExecEmailID as OrigAcctExecEmailID, AcctExecEmailID " &
                "from tblCompanyAccountExecutive E inner join tblCompany C on E.Company_ID = C.ID Where (C.CompanyName + E.AcctExecName + E.AcctExecEmailID) Like '%" + Search + "%' order by companyname"

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dsEditList)
        Catch ex As Exception
            LogPageError("GetEditList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Private Sub SetGridviewList()
        gvExecutive.DataSource = dsEditList
        gvExecutive.DataBind()
    End Sub

    Protected Sub gvExecutive_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvExecutive.PageIndexChanging
        gvExecutive.PageIndex = e.NewPageIndex
        GetEditList()
        SetGridviewList()
    End Sub

    Protected Sub lbExport_Click(sender As Object, e As EventArgs) Handles lbExport.Click

        Dim FileName As String

        Try
            FileName = "AccountExecutiveList_" & Now().ToString("yyyyMMdd") & ".csv"

            GetEditList()
            'Remove unneeded colums from dataset
            dsEditList.Tables(0).Columns.Remove(dsEditList.Tables(0).Columns("Company_ID"))
            dsEditList.Tables(0).Columns.Remove(dsEditList.Tables(0).Columns("OrigAcctExec"))
            dsEditList.Tables(0).Columns.Remove(dsEditList.Tables(0).Columns("OrigAcctExecPhoneNumber"))
            dsEditList.Tables(0).Columns.Remove(dsEditList.Tables(0).Columns("OrigAcctExecEmailIDr"))

            Response.Clear()
            Response.Buffer = True
            Response.AddHeader("content-disposition", "attachment;filename=" & FileName)
            Response.Charset = ""
            Response.ContentType = "application/text"

            Response.Output.Write(SharedFunctions.ExportToCSV(dsEditList.Tables(0)))
            Response.Flush()
            Response.SuppressContent = True
            Response.SuppressContent = True
            HttpContext.Current.ApplicationInstance.CompleteRequest()
        Catch ex As Exception
            LogPageError("ExportAccountManagers", ex.Message)
        End Try
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As System.EventArgs) Handles btnSearch.Click
        GetEditList()
        SetGridviewList()
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As System.EventArgs) Handles btnSave.Click

        lbSaveError.Text = ""

        Save_GridView()
        GetEditList()
        SetGridviewList()
    End Sub

    Protected Sub Save_GridView()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Dim CompanyID As String, OrigAcctExec As String, NewAcctExec As String, OrigAcctExecPhoneNo As String, NewAcctExecPhoneNo As String, OrigAcctExecEmailID As String, NewAcctExecEmailID As String
        Dim txtAcctExec As TextBox
        Dim txtAcctExecPhoneNo As TextBox
        Dim txtAcctExecEmailID As TextBox

        'Loop through row and save changes
        For Each row As GridViewRow In gvExecutive.Rows

            CompanyID = row.Cells(0).Text
            OrigAcctExec = row.Cells(1).Text
            OrigAcctExecPhoneNo = row.Cells(2).Text
            OrigAcctExecEmailID = row.Cells(3).Text
            txtAcctExec = row.FindControl("txtAcctExec")
            NewAcctExec = txtAcctExec.Text
            txtAcctExecPhoneNo = row.FindControl("txtAcctExecPhoneNo")
            NewAcctExecPhoneNo = txtAcctExecPhoneNo.Text
            txtAcctExecEmailID = row.FindControl("txtAcctExecEmailID")
            NewAcctExecEmailID = txtAcctExecEmailID.Text

            Try
                'Check if file type has changed then update record
                If (OrigAcctExec <> NewAcctExec Or OrigAcctExecPhoneNo <> NewAcctExecPhoneNo Or OrigAcctExecEmailID <> NewAcctExecEmailID) Then  'Acct Exec changed
                    Sql = "UPDATE tblCompanyAccountExecutive SET AcctExecName='" & NewAcctExec & "', AcctExecPhoneNumber = '" & NewAcctExecPhoneNo & "', AcctExecEmailID = '" & NewAcctExecEmailID & "' WHERE Company_ID=" & CompanyID
                End If

                'If Sql not blank then execute it.
                If Sql <> "" Then
                    cmd.CommandType = CommandType.Text
                    cmd.CommandText = Sql
                    cmd.Connection = SharedFunctions.GetDbConnection()
                    cmd.Connection.Open()
                    cmd.ExecuteNonQuery()
                    cmd.Connection.Close()
                    lbSaveSuccess.Text = "Save Complete"
                End If
            Catch ex As Exception
                LogPageError("SaveGridView", ex.Message)
            End Try
        Next

    End Sub



    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("MaintainAccountExecutive.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class