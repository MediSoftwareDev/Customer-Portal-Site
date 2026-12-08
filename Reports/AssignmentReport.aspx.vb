Imports System.Data.SqlClient
Public Class AssignmentReport
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Not IsPostBack Then
            lbError.Text = ""
            SharedFunctions.PopulateVendorGroupDropdown(ddlVendorGroup)
            PopulateClientDdl()
            PopulateAssignmentddl()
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

    Protected Sub PopulateAssignmentddl()

        Try
            Dim cmd As New SqlCommand()
            Dim dtSource As New DataTable()
            Dim daReasons As New SqlDataAdapter
            Dim cbSQLCommands As New SqlCommandBuilder

            ' Connect to database
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_AssignmentReport"
            cmd.Parameters.AddWithValue("@Mode", "GetAssignmentCode")
            cmd.Parameters.AddWithValue("@AssignmentCode", "")
            cmd.Parameters.AddWithValue("@TicketStatus", "0")
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            daReasons.SelectCommand = cmd
            daReasons.Fill(dtSource)

            ddlAssignment.DataSource = dtSource
            ddlAssignment.DataTextField = "AssignmentDesc"
            ddlAssignment.DataValueField = "AssignmentCode"
            ddlAssignment.DataBind()
            cmd.Connection.Close()

        Catch ex As Exception
            Throw ex
        Finally

        End Try
    End Sub

    Protected Sub btnRunReport_Click(sender As Object, e As EventArgs) Handles btnRunReport.Click

        Dim CompanyID As String 'Build list below
        Dim ReportServer As String = SharedFunctions.GetReportServer()
        Dim ReportName As String, ReportURL As String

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

            ReportName = "AssignmentReport"
            ReportURL = "%2f" & ReportName & "&rs:Command=Render&CompanyKey=" & CompanyID & "&Mode=GetAssignmentReport&AssignmentCode=" & ddlAssignment.SelectedValue.ToString & "&TicketStatus=" & ddlStatus.SelectedValue.ToString & "&rs:Format=Excel"
            SharedFunctions.BuildReportURL(ReportName, ReportURL, "Excel")

        Catch ex As Exception
            LogPageError("btnRunReport", ex.Message)
        End Try

    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("AssignmentReport.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class