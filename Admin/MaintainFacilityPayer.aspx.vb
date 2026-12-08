
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class MaintainFacilityPayer
    Inherits System.Web.UI.Page
    Dim dtFacilityPayerType As New DataTable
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

    Private Sub GetFacilityPayerTypeList()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Try
            Sql = "select 'Select' as FacilityPayerCode, 'Select FacilityPayerType' as FacilityPayerType UNION ALL " &
                    "select 'Correctional' as FacilityPayerCode, 'Correctional' as FacilityPayerType UNION ALL " &
                     "select 'Non-Correctional' as FacilityPayerCode, 'Non-Correctional' as FacilityPayerType "


            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtFacilityPayerType)

        Catch ex As Exception
            LogPageError("GetFacilityPayerTypeList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub


    Protected Sub btnSearch_Click(sender As Object, e As System.EventArgs) Handles btnSearch.Click
        GetEditList()
    End Sub

    Private Sub GetEditList()

        GetFacilityPayerTypeList()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Try
            Sql = " Select * from (" &
                    "Select P.PayerCode collate database_default as PayerCode, P.Name collate database_default as PayerName, " &
                    "bcprg.Description collate database_default As PayerGroupName, 'Select FacilityPayerType' as FacilityPayerType, 'Select' as OrgFacilityPayerType, 1 as Sort " &
                    "From ESO_Medicount.dbo.bill_c_Payer P  " &
                    "Inner Join ESO_Medicount.dbo.bill_c_PayerReportGroup bcprg on P.PayerGroupCode = bcprg.PayerReportGroupCode " &
                    "Where PayerCode collate database_default Not In ( Select PayerCode from tblFacilityPayer) " &
                    "and P.PayerReportGroupCode = 'FCLTY' " &
                    "Union All " &
                    "Select PayerCode, PayerName, PayerGroupName, PayerType as FacilityPayerType, PayerType as  OrgFacilityPayerType, " &
                    "Case When PayerGroupName != 'Facility' Then 0 else 2 end as Sort " &
                    "From tblFacilityPayer ) as A" &
                     " Where (PayerName like '%" & txtSearch.Text.ToString() & "%' or PayerCode like '%" & txtSearch.Text.ToString() & "%') " &
                    "order by Sort,PayerName"

            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtEditList)

            gvFacilityPayer.DataSource = dtEditList
            gvFacilityPayer.DataBind()

        Catch ex As Exception
            LogPageError("GetEditList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Private Sub gvFacilityPayer_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs) Handles gvFacilityPayer.RowDataBound

        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                Dim ddl As DropDownList = e.Row.FindControl("ddlFacilityPayerType")
                ddl.DataSource = dtFacilityPayerType
                ddl.DataTextField = "FacilityPayerType"
                ddl.DataValueField = "FacilityPayerCode"
                ddl.DataBind()


                Dim dr As DataRowView = e.Row.DataItem
                ddl.SelectedValue = dr("FacilityPayerType").ToString()
                If ddl.SelectedItem.Text = "Select FacilityPayerType" Then
                    ddl.BackColor = Drawing.Color.YellowGreen
                End If

            End If
        Catch ex As Exception
            LogPageError("gvFacilityPayer_RowDataBound", ex.Message)
        End Try

    End Sub

    Protected Sub btnSave_Click(sender As Object, e As System.EventArgs) Handles btnSave.Click

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Dim PayerCode As String, PayerName As String, PayerGroupName As String, OrgFacilityPayerType As String, NewValue As String, UserID As String

        Dim ddlFacilityPayerType As DropDownList

        Try
            'Loop through row and save changes for Category
            For Each row As GridViewRow In gvFacilityPayer.Rows

                Sql = ""
                PayerCode = row.Cells(0).Text
                PayerName = row.Cells(1).Text
                PayerGroupName = row.Cells(2).Text
                OrgFacilityPayerType = row.Cells(3).Text
                ddlFacilityPayerType = row.FindControl("ddlFacilityPayerType")
                NewValue = ddlFacilityPayerType.SelectedValue
                UserID = Session("UserID").ToString()

                If OrgFacilityPayerType = "Select" And NewValue <> "Select" Then
                    Sql = "INSERT INTO tblFacilityPayer(PayerCode, PayerName, PayerGroupName, PayerType, CreatedBy) VALUES('" & PayerCode & "','" & PayerName & "','" & PayerGroupName & "','" & NewValue & "','" & UserID & "')"
                ElseIf OrgFacilityPayerType <> "Select" And NewValue = "Select" Then
                    Sql = "Delete from tblFacilityPayer WHERE PayerCode= '" & PayerCode & "'"
                ElseIf NewValue <> OrgFacilityPayerType Then
                    Sql = "UPDATE tblFacilityPayer Set PayerType ='" & NewValue & "', PayerName = '" & PayerName & "', PayerGroupName = '" & PayerGroupName & "' WHERE PayerCode= '" & PayerCode & "'"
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
                    row.Cells(4).Text = NewValue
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