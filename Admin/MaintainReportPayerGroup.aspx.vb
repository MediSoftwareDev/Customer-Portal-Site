
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class MaintainReportPayerGroup
    Inherits System.Web.UI.Page
    Dim dtCategory As New DataTable
    Dim dtEditList As New DataTable

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = "false" Then

            GetEditList()
        End If

    End Sub

    Private Sub GetPayerCategoryGroupList()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Try
            Sql = "select 'Select' as PayerReportGroupCode, 'Select ReportCategoryGroup' as ReportCategoryGroup " &
                    "UNION ALL " &
                    "Select PayerReportGroupCode,bcprg.Description as ReportCategoryGroup " &
                    "from ESO_Medicount.dbo.bill_c_PayerReportGroup bcprg "

            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtCategory)

        Catch ex As Exception
            LogPageError("GetPayerCategoryGroupList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub


    Protected Sub btnSearch_Click(sender As Object, e As System.EventArgs) Handles btnSearch.Click
        GetEditList()
    End Sub

    Private Sub GetEditList()

        GetPayerCategoryGroupList()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Try
            Sql = " Select * from ( Select cp.PKey as Payer_PKey, cp.Description as PayerName, 'Select' as PayerReportGroupCode, 'Select' as OrigPayerReportGroupCode, cp.ID as PayerCode, 0 as Sort " &
                    "From Amazon_Cloud.dbo.Code_Payors cp Where cp.PKey Not In ( Select Payer_PKey from Rpt_Payer_Category_Group_TriTech) " &
                    "UNION ALL " &
                    "Select rpcg.Payer_PKey, cp.Description As PayerName,rpcg.PayerReportGroupCode, rpcg.PayerReportGroupCode as OrigPayerReportGroupCode, cp.ID as PayerCode, 1 as Sort " &
                    "From Amazon_Cloud.dbo.Code_Payors cp " &
                    "inner Join Rpt_Payer_Category_Group_TriTech rpcg On cp.Pkey = rpcg.Payer_PKey Where rpcg.IsDeleted = 0 " &
                    ") as A Where (PayerName like '%" & txtSearch.Text.ToString() & "%' or PayerCode like '%" & txtSearch.Text.ToString() & "%') " &
                    "order by Sort,PayerName "

            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtEditList)

            gvCategoryReportGroup.DataSource = dtEditList
            gvCategoryReportGroup.DataBind()

        Catch ex As Exception
            LogPageError("GetEditList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Private Sub gvCategoryReportGroup_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs) Handles gvCategoryReportGroup.RowDataBound

        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                Dim ddl As DropDownList = e.Row.FindControl("ddlPayerReportGroupCode")
                ddl.DataSource = dtCategory
                ddl.DataTextField = "ReportCategoryGroup"
                ddl.DataValueField = "PayerReportGroupCode"
                ddl.DataBind()


                Dim dr As DataRowView = e.Row.DataItem
                ddl.SelectedValue = dr("PayerReportGroupCode").ToString()
                If ddl.SelectedItem.Text = "Select ReportCategoryGroup" Then
                    ddl.BackColor = Drawing.Color.YellowGreen
                End If

            End If
        Catch ex As Exception
            LogPageError("gvCategoryReportGroup_RowDataBound", ex.Message)
        End Try

    End Sub

    Protected Sub btnSave_Click(sender As Object, e As System.EventArgs) Handles btnSave.Click

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Dim PayerPKey As String, OrigPayerReportGroupCode As String, NewValue As String
        Dim ddlReportcategroy As DropDownList

        Try
            'Loop through row and save changes for Category
            For Each row As GridViewRow In gvCategoryReportGroup.Rows

                Sql = ""
                PayerPKey = row.Cells(0).Text
                OrigPayerReportGroupCode = row.Cells(2).Text
                ddlReportcategroy = row.FindControl("ddlPayerReportGroupCode")
                NewValue = ddlReportcategroy.SelectedValue

                If OrigPayerReportGroupCode = "Select" And NewValue <> "Select" Then
                    Sql = "INSERT INTO Rpt_Payer_Category_Group_TriTech(Payer_PKey, PayerReportGroupCode) VALUES(" & PayerPKey & ",'" & NewValue & "')"
                ElseIf OrigPayerReportGroupCode <> "Select" And NewValue = "Select" Then
                    Sql = "Delete from Rpt_Payer_Category_Group_TriTech WHERE Payer_PKey= " & PayerPKey
                ElseIf NewValue <> OrigPayerReportGroupCode Then
                    Sql = "UPDATE Rpt_Payer_Category_Group_TriTech Set PayerReportGroupCode ='" & NewValue & "' WHERE Payer_PKey=" & PayerPKey
                End If

                If Sql <> "" Then
                    'Execute command
                    cmd.CommandType = CommandType.Text
                    cmd.CommandText = Sql
                    cmd.Connection = SharedFunctions.GetDbConnection()
                    cmd.Connection.Open()
                    cmd.ExecuteNonQuery()
                    cmd.Connection.Close()

                    'Set OrigValue to NewValue
                    row.Cells(3).Text = NewValue
                End If

            Next
        Catch ex As Exception
            LogPageError("btnSave_Click", ex.Message)
        End Try

        GetEditList()

    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("MaintaingReportPayerGroup.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class