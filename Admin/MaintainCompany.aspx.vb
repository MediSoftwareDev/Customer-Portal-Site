
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class MaintainCompany
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Then
            ' Allow Page Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = False Then
            lbError.Text = ""
            lbSuccess.Text = ""
            ViewState("SortDirection") = "CompanyName ASC"
            LoadCompanyList()
        End If

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As System.EventArgs) Handles btnSearch.Click
        LoadCompanyList()
    End Sub

    Protected Sub btnClearFilter_Click(sender As Object, e As System.EventArgs) Handles btnClearFilter.Click
        txtSearch.Text = ""
        ddlBillType.SelectedIndex = 0
        ddlBillDeduction.SelectedIndex = 0
        LoadCompanyList()
    End Sub

    Protected Sub LoadCompanyList()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtgvCompanyList As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spMaint_GetCompany"
            cmd.Parameters.AddWithValue("@CompanyName", txtSearch.Text.ToString())
            cmd.Parameters.AddWithValue("@VendorID", ddlVendorGroup.SelectedValue.ToString())
            cmd.Parameters.AddWithValue("@BillingType", ddlBillType.SelectedValue.ToString())
            cmd.Parameters.AddWithValue("@BillingDeduction", ddlBillDeduction.SelectedValue.ToString())
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtgvCompanyList)
                
            If dtgvCompanyList.Rows.Count > 0 Then
                Dim dataView As New DataView(dtgvCompanyList)
                If IsNothing(ViewState("SortDirection")) = False Then
                    dataView.Sort = ViewState("SortDirection").ToString()
                End If

                gvCompany.DataSource = dataView
                gvCompany.DataBind()

            End If

        Catch ex As Exception
            LogPageError("LoadCompanyGrid", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Protected Sub gvCompany_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvCompany.PageIndexChanging
        gvCompany.PageIndex = e.NewPageIndex
        LoadCompanyList()
    End Sub

    Protected Sub gvCompany_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvCompany.Sorting

        Dim direction As String

        If ViewState("SortDirection").ToString.Contains("ASC") Then
            direction = "DESC"
        Else
            direction = "ASC"
        End If

        ViewState("SortDirection") = e.SortExpression & " " & direction

        LoadCompanyList()

    End Sub


    Protected Sub gvCompany_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        'Set the edit index.
        gvCompany.EditIndex = e.NewEditIndex
        LoadCompanyList()
    End Sub

    Protected Sub gvCompany_RowCancelEdit(ByVal sender As Object, ByVal e As EventArgs)
        'Set the edit index.
        gvCompany.EditIndex = -1
        LoadCompanyList()
    End Sub

    Protected Sub gvCompany_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)

        Dim cmd As New SqlCommand()
        Dim Active As Int16
        Dim ESSplit As Int16
        Dim Row As GridViewRow
        Dim cbActive As CheckBox
        Dim cbESSplit As CheckBox
        Dim CompanyID As String

        Dim ddlVendorGroup As DropDownList, ddlBillingType As DropDownList, ddlBillingDeduction As DropDownList

        Dim DisplayCompanyName As String
        Dim SnapshotCustomerName As String
        Dim SnapshotVendorName As String
        Dim VendorID As String
        Dim SnapshotBillingType As String
        Dim SnapshotBillingDeduction As String
        Dim CollectionRate As Int16

        Row = gvCompany.Rows(e.RowIndex)
        ddlVendorGroup = Row.Cells(4).Controls(1)
        ddlBillingType = Row.Cells(8).Controls(1)
        ddlBillingDeduction = Row.Cells(9).Controls(1)

        Try
            CompanyID = e.NewValues("ID").ToString
            '<asp:CheckBoxField DataField="Active" HeaderText="Active" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" SortExpression="Active" />
            cbActive = Row.Cells(10).FindControl("chkActiveEdit") 'Row.Cells(6).Controls(0)  'TryCast(Row.Cells(6).Controls(0), CheckBox) 
            cbESSplit = Row.Cells(11).FindControl("chkESSplitEdit")
            DisplayCompanyName = e.NewValues("DisplayCompanyName").ToString.Replace("'", "''")
            SnapshotCustomerName = e.NewValues("SnapshotCustomerName").ToString.Replace("'", "''")
            SnapshotVendorName = e.NewValues("SnapshotVendorName").ToString.Replace("'", "''")
            CollectionRate = Convert.ToInt16(e.NewValues("CollectionRate").ToString())
            VendorID = ddlVendorGroup.SelectedValue.ToString
            SnapshotBillingType = ddlBillingType.SelectedValue.ToString
            SnapshotBillingDeduction = ddlBillingDeduction.SelectedValue.ToString

            If cbActive.Checked = True Then
                Active = 1
            Else
                Active = 0
            End If

            If cbESSplit.Checked = True Then
                ESSplit = 1
            Else
                ESSplit = 0
            End If

            'Build SQL query
            Dim SB As New StringBuilder
            SB.Append("Update tblCompany SET Active=" & Active)
            SB.Append(", ESSplit = " & ESSplit)
            SB.Append(", DisplayCompanyName = Case When IsNull(DisplayCompanyName,'') = '' Then '" & DisplayCompanyName & "' else DisplayCompanyName end")
            SB.Append(", SnapshotCustomerName = '" & SnapshotCustomerName & "'")
            SB.Append(", SnapshotVendorName = '" & SnapshotVendorName & "'")
            SB.Append(", VendorID = '" & SnapshotBillingType & "'")
            SB.Append(", SnapshotBillingType = '" & VendorID & "'")
            SB.Append(", SnapshotBillingDeduction = '" & SnapshotBillingDeduction & "'")
            SB.Append(", CollectionRate = " & CollectionRate)
            SB.Append(" Where ID=" & CompanyID & ";")

            cmd.CommandType = CommandType.Text
            cmd.CommandText = SB.ToString
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()

            gvCompany.EditIndex = -1
            LoadCompanyList()

        Catch ex As Exception
            LogPageError("Row Updating", ex.Message)
        Finally
            cmd.Connection.Close()
            cmd.Dispose()
        End Try
    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("MaintainCompany.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class