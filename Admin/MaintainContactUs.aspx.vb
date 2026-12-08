
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class MaintainContactUs
    Inherits System.Web.UI.Page

    Dim dsEditList As New DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Then
            'Allow Page Access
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

        Sql = "Select ContactID, Name, Title, Phone, Email, ContactType from tblContactUs Order by ContactType, Name"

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
        gvContacts.DataSource = dsEditList
        gvContacts.DataBind()
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Save_GridView()
        GetEditList()

        'Create new row
        Dim dr As DataRow = dsEditList.Tables(0).NewRow()
        dr("ContactID") = 0
        dr("Name") = ""
        dr("Title") = ""
        dr("Phone") = ""
        dr("Email") = ""
        dr("ContactType") = "0"

        'Add row to dataset
        dsEditList.Tables(0).Rows.Add(dr)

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

        Dim ContactID As String, Name As String, Phone As String, Email As String, ContactType As String
        Dim Title As Object
        Dim ddl As DropDownList
        Dim txt As TextBox
        Dim Delete As CheckBox

        'Loop through row and save changes
        For Each row As GridViewRow In gvContacts.Rows

            ContactID = row.Cells(0).Text
            ddl = row.FindControl("ddlContactType")
            ContactType = ddl.SelectedValue
            txt = row.FindControl("tbName")
            Name = txt.Text.Trim
            txt = row.FindControl("tbTitle")
            Title = txt.Text.Trim
            txt = row.FindControl("tbPhone")
            Phone = txt.Text.Trim
            txt = row.FindControl("tbEmail")
            Email = txt.Text.Trim
            Delete = row.FindControl("cbDelete")

            Try
                'If Delete is checked then delete row from table
                If Delete.Checked = True Then
                    Sql = "DELETE FROM tblContactUS WHERE ContactID= " & ContactID

                    'If ContactID = 0 then insert new row in table
                ElseIf ContactID = "0" Then
                    Sql = "INSERT INTO tblContactUs(Name,Title,Phone,Email,ContactType) Values('" & Name & "','" & Title & "','" & Phone & "','" & Email & "','" & ContactType & "') "

                    'Update record
                Else
                    Sql = "UPDATE tblContactUs SET Name='" & Name & "', Title='" & Title & "', Phone='" & Phone & "', Email='" & Email & "', ContactType='" & ContactType & "' WHERE ContactID= " & ContactID
                End If

                'If Sql not blank then execute it.
                If Sql <> "" Then
                    cmd.CommandType = CommandType.Text
                    cmd.CommandText = Sql
                    cmd.Connection = SharedFunctions.GetDbConnection()
                    cmd.Connection.Open()
                    cmd.ExecuteNonQuery()
                    cmd.Connection.Close()
                End If
            Catch ex As Exception
                LogPageError("SaveGridView", ex.Message)
            End Try
        Next

    End Sub



    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("MaintainContactUs.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub


End Class