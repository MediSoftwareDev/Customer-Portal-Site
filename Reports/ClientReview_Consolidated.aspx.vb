
Imports System.IO
Imports System.Data.SqlClient
Imports System.Data

Public Class ClientReview_Consolidated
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

    Protected Sub btnRunReport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRunReport.Click

        Dim CompanyID As String 'Build list below
        Dim P1BeginDate As String = tbP1BeginDate.Text.ToString()
        Dim P1EndDate As String = tbP1EndDate.Text.ToString()
        Dim P2BeginDate As String = tbP2BeginDate.Text.ToString()
        Dim P2EndDate As String = tbP2EndDate.Text.ToString()
        Dim ReportServer As String = SharedFunctions.GetReportServer()
        Dim ReportURL As String, ReportName As String, Parameters As String
        Dim ESSplit As Int16
        Dim ExcludeNoRuns As Int16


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

            ESSplit = rdbtnESSplit.SelectedItem.Value

            If chkExcludeNoRuns.Checked Then
                ExcludeNoRuns = 1
            Else
                ExcludeNoRuns = 0
            End If

            ReportName = "ClientReview_Consolidated"

            If P2BeginDate = String.Empty Then
                ReportURL = "%2f" & ReportName & "&rs:Command=Render&CompanyKey=" & CompanyID & "&Period1BeginDate=" & P1BeginDate & "&Period1EndDate=" & P1EndDate & "&ESSplit=" & ESSplit & "&ExcludeNoRuns=" & ExcludeNoRuns & "&ReportToRun=" & ddlReportToRun.SelectedValue.ToString() & "&rs:Format=Excel"
            Else
                ReportURL = "%2f" & ReportName & "&rs:Command=Render&CompanyKey=" & CompanyID & "&Period1BeginDate=" & P1BeginDate & "&Period1EndDate=" & P1EndDate & "&Period2BeginDate=" & P2BeginDate & "&Period2EndDate=" & P2EndDate & "&ESSplit=" & ESSplit & "&ExcludeNoRuns=" & ExcludeNoRuns & "&ReportToRun=" & ddlReportToRun.SelectedValue.ToString() & "&rs:Format=Excel"
            End If

            SharedFunctions.BuildReportURL(ReportName, ReportURL, "Excel")

            Parameters = "P1BeginDate:" & P1BeginDate & "  P1EndDate:" & P1EndDate & "  P2BeginDate:" & P2BeginDate & "  P2EndDate:" & P2EndDate
            SharedFunctions.LogReportExecution(ReportName, Parameters, "Excel", 0)


            'Response.Write("ReportURL=" & ReportURL)

        Catch ex As Exception
            LogPageError("btnRunReport", ex.Message)
        End Try

    End Sub



    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("ClientReview_Consolidated.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class