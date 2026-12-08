Imports System.IO
Imports System.Data.SqlClient
Imports System.Data
Imports OfficeOpenXml

Public Class AgingReports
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
            PopulatePayerGroup()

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

    Protected Sub PopulatePayerGroup()

        Dim cmd As New SqlCommand()
        Dim dtSource As New DataTable()
        Dim daPayerGroup As New SqlDataAdapter
        Dim cbSQLCommands As New SqlCommandBuilder

        Try

            ' Connect to database
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Select Description as PayerGroup from ESO_Medicount.dbo.bill_c_PayerReportGroup Union Select 'All' Description Union Select 'NEW IMPORT' Description order by 1"
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            daPayerGroup.SelectCommand = cmd
            daPayerGroup.Fill(dtSource)

            ddlPayerGroup.DataSource = dtSource
            ddlPayerGroup.DataValueField = "PayerGroup"
            ddlPayerGroup.DataTextField = "PayerGroup"
            ddlPayerGroup.DataBind()

            ' Select first item in list if there is one
            If ddlPayerGroup.Items.Count > 0 Then
                ddlPayerGroup.SelectedIndex = 0
            End If

            cmd.Connection.Close()

        Catch ex As Exception
            LogPageError("LoadPayerGroup", ex.Message)
        Finally
            daPayerGroup.Dispose()
        End Try
    End Sub

    Protected Sub btnRunReport_Click(sender As Object, e As EventArgs) Handles btnRunReport.Click
        Try
            Dim CompanyID As String 'Build list below
            Dim DOSBeginDate As DateTime
            Dim DOSEndDate As DateTime
            Dim CutoffDate As DateTime
            Dim ReportServer As String = SharedFunctions.GetReportServer()
            Dim ReportName As String, ReportURL As String, Parameters As String
            Dim ESSplit As Int16

            Try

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
                Else  'if individual company selected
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

                ReportName = ""
                If ddlReportRun.SelectedItem.Value.ToString() = "AgingDetailByCall" Then
                    ReportName = "AgingReport_ByCall"
                ElseIf ddlReportRun.SelectedItem.Value.ToString() = "AgingSummaryByPayor" Then
                    ReportName = "AgingSummary_ByPayor"
                ElseIf ddlReportRun.SelectedItem.Value.ToString() = "AgingSummaryByPayerGroup" Then
                    ReportName = "AgingSummary_ByPayerGroup"
                ElseIf ddlReportRun.SelectedItem.Value.ToString() = "AgingSummaryByCompany" Then
                    ReportName = "AgingSummary_ByCompany"
                End If

                CutoffDate = If(tbCuttOffDate.Text.ToString() = String.Empty, DateTime.Now.ToShortDateString(), tbCuttOffDate.Text.ToString())

                DOSBeginDate = If(tbBeginDate.Text.ToString() = String.Empty, "01/01/1900", tbBeginDate.Text.ToString())
                DOSEndDate = Convert.ToDateTime(If(tbEndDate.Text.ToString() = String.Empty, DateTime.Now.ToShortDateString(), tbEndDate.Text.ToString())).AddDays(1).AddSeconds(-1)

                If ddlFormat.SelectedItem.Text = "PDF" Then
                    ReportURL = "%2f" & ReportName & "&rs:Command=Render&CompanyKey=" & CompanyID & "&Software=All&ReportToRun=" & ddlReportRun.SelectedValue.ToString & "&PayerGroup=" & ddlPayerGroup.SelectedValue.ToString & "&CutOffDate=" & CutoffDate.ToString("d") & "&DOSBeginDate=" & DOSBeginDate.ToString("d") & "&DOSEndDate=" & DOSEndDate & "&ESSplit=" & ESSplit & "&rs:Format=" & ddlFormat.SelectedItem.Text
                Else  'Excel
                    ReportURL = "%2f" & ReportName & "&rs:Command=Render&CompanyKey=" & CompanyID & "&Software=All&ReportToRun=" & ddlReportRun.SelectedValue.ToString & "&PayerGroup=" & ddlPayerGroup.SelectedValue.ToString & "&CutOffDate=" & CutoffDate.ToString("d") & "&DOSBeginDate=" & DOSBeginDate.ToString("d") & "&DOSEndDate=" & DOSEndDate & "&ESSplit=" & ESSplit & "&rs:Format=" & ddlFormat.SelectedItem.Text
                End If

                SharedFunctions.BuildReportURL(ReportName, ReportURL, ddlFormat.SelectedItem.Text)

                Parameters = "DOSBeginDate:" & DOSBeginDate.ToString("d") & "  DOSEndDate:" & DOSEndDate.ToString("d")
                SharedFunctions.LogReportExecution(ReportName, Parameters, ddlFormat.SelectedItem.Text, 0)

            Catch ex As Exception
                LogPageError("btnRunReport", ex.Message)
            End Try

        Catch ex As Exception
            LogPageError("btnRunReport", ex.Message)
        End Try

    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        If (ErrorMessage <> "Thread was being aborted.") Then
            SharedFunctions.LogError("AgingReports.aspx - " & Location, ErrorMessage)
        End If

        Try
            Response.Redirect("~/Error.aspx")
        Catch ex As Exception ''ThreadAbortException

        End Try


    End Sub
End Class