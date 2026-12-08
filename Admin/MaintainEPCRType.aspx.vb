
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class MaintainEPCRType
    Inherits System.Web.UI.Page

    Dim dtList As New DataTable

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Or Session("SecRole") = "User" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = False Then
            lbError.Text = ""
            lbSuccess.Text = ""
            GetFileTypeList()
            SetFileTypeList()
        End If

    End Sub

    Protected Sub GetFileTypeList()

        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Select EPCRTypeID, EPCRType, Category From tblEPCRType Order by EPCRType"
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtList)

        Catch ex As Exception
            LogPageError("GetFileTypeList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Protected Sub SetFileTypeList()
        gvEPCRType.DataSource = dtList
        gvEPCRType.DataBind()
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As System.EventArgs) Handles btnAdd.Click

        Save_GridView()
        GetFileTypeList()

        lbSuccess.Text = ""

        'Create new row
        Dim dr As DataRow = dtList.NewRow()
        dr("EPCRTypeID") = "0"
        dr("EPCRType") = ""
        dr("Category") = "Electronic"

        'Add row to dataset
        dtList.Rows.InsertAt(dr, 0)

        gvEPCRType.DataSource = dtList
        gvEPCRType.DataBind()

    End Sub

    Protected Sub btnSave_Click(sender As Object, e As System.EventArgs) Handles btnSave.Click

        lbError.Text = ""

        Save_GridView()
        GetFileTypeList()
        SetFileTypeList()
    End Sub

    Protected Sub Save_GridView()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim EPCRType As String, Category As String, EPCRTypeID As String
        Dim txt As TextBox
        Dim Delete As CheckBox

        'Loop through row and save changes
        For Each row As GridViewRow In gvEPCRType.Rows

            EPCRTypeID = row.Cells(0).Text
            txt = row.FindControl("tbEPCRType")
            EPCRType = txt.Text.Trim
            txt = row.FindControl("tbCategory")
            Category = txt.Text.Trim
            Delete = row.FindControl("cbDelete")


            'Create SQL Statements
            Try
                'Build SQL query
                Dim SB As New StringBuilder
                'If Delete is checked then delete row from table
                If Delete.Checked = True Then
                    SB.Append("DELETE FROM tblEPCRType WHERE EPCRTypeID= " & EPCRTypeID)
                ElseIf EPCRTypeID = "0" Then   'Insert record
                    SB.Append("Insert into tblEPCRTYpe(EPCRType, Category) ")
                    SB.Append(" Values('" & EPCRType & "', '" & Category & "')")
                Else 'Update record
                    SB.Append("Update tblEPCRType SET EPCRType = '" & EPCRType & "', Category='" & Category & "' Where EPCRTypeID=" & EPCRTypeID)
                End If

                cmd.CommandType = CommandType.Text
                cmd.CommandText = SB.ToString
                cmd.Connection = SharedFunctions.GetDbConnection()
                cmd.Connection.Open()
                cmd.ExecuteNonQuery()
                cmd.Connection.Close()
                lbSuccess.Text = "Save Complete"

            Catch ex As Exception
                LogPageError("Save_GridView", ex.Message)
            Finally
                adapter.Dispose()
            End Try
        Next

    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("MaintainEPCRType.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class