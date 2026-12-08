Imports System.Data.SqlClient
Imports iTextSharp.text.pdf.AcroFields
Public Class SelfPayReport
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
            PopulateHospitalGroupDdl()
            PopulateHospitalDdl()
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

    Protected Sub PopulateHospitalGroupDdl()

        Try
            Dim cmd As New SqlCommand()
            Dim dtSource As New DataTable()
            Dim daPayerCode As New SqlDataAdapter
            Dim cbSQLCommands As New SqlCommandBuilder
            Dim liCurrentRow As ListItem

            ' Connect to database
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_Report_Filter"
            cmd.Parameters.AddWithValue("@Mode", "HospitalGroupCode")
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            daPayerCode.SelectCommand = cmd
            daPayerCode.Fill(dtSource)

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
                    lstHospitalGroups.Items.Add(liCurrentRow)
                Next
            End With

            ' Select first item in list if there is one
            If lstHospitalGroups.Items.Count > 0 Then
                lstHospitalGroups.SelectedIndex = 0
            End If

            cmd.Connection.Close()

            'lstHospitalGroups
            lstHospitalGroups.Items.Insert(0, New ListItem(" -- Select All -- ", "All"))
            lstHospitalGroups.SelectedIndex = 0


        Catch ex As Exception
            Throw ex
        Finally

        End Try
    End Sub

    Protected Sub PopulateHospitalDdl()

        Try
            Dim cmd As New SqlCommand()
            Dim dtSource As New DataTable()
            Dim intIndex As Integer
            Dim liCurrentRow As ListItem
            Dim daHospitals As New SqlDataAdapter
            Dim cbSQLCommands As New SqlCommandBuilder

            ' Clear out any existing items
            lstHospitals.Items.Clear()

            ' Connect to database
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spRpt_Report_Filter"
            cmd.Parameters.AddWithValue("@Mode", "HospitalNameList_OpenAR")
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            daHospitals.SelectCommand = cmd
            daHospitals.Fill(dtSource)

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
                    lstHospitals.Items.Add(liCurrentRow)
                Next
            End With

            ' Select first item in list if there is one
            If lstHospitals.Items.Count > 0 Then
                lstHospitals.SelectedIndex = 0
            End If

            cmd.Connection.Close()

            'lstHospitalGroups
            lstHospitals.Items.Insert(0, New ListItem(" -- Select All -- ", "All"))
            lstHospitals.SelectedIndex = 0

        Catch ex As Exception
            Throw ex
        Finally

        End Try
    End Sub



    Protected Sub btnRunReport_Click(sender As Object, e As EventArgs) Handles btnRunReport.Click

        Dim CompanyID As String 'Build list below
        Dim BeginDate As DateTime
        Dim EndDate As DateTime
        Dim ReportServer As String = SharedFunctions.GetReportServer()
        Dim ReportName As String, ReportURL As String
        Dim ReportType As String

        Dim HospitalGroup As String
        Dim HospitalCode As String

        Try
            'Populate CompanyID
            CompanyID = String.Empty

            'if -- Select All -- is choosen then build list of all company ids
            If lstClients.Items(0).Selected Then

                CompanyID = lstClients.Items(0).Value

                'For Each item As ListItem In lstClients.Items
                '    If item.Value <> "0" Then  'Don't add company 0
                '        If CompanyID = String.Empty Then
                '            CompanyID = item.Value
                '        Else
                '            CompanyID = CompanyID & "," & item.Value
                '        End If
                '    End If
                'Next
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

            'Populate Hospital Group
            HospitalGroup = String.Empty

            'if -- Select All -- is choosen then build list of all company ids
            If lstHospitalGroups.Items(0).Selected Then

                HospitalGroup = lstHospitalGroups.Items(0).Value

                'For Each item As ListItem In lstHospitalGroups.Items
                '    If item.Value <> "All" Then  'Don't add Hospital Group All
                '        If HospitalGroup = String.Empty Then
                '            HospitalGroup = item.Value
                '        Else
                '            HospitalGroup = HospitalGroup & "," & item.Value
                '        End If
                '    End If
                'Next
            Else  'if not select all

                For Each item As ListItem In lstHospitalGroups.Items
                    If item.Selected Then
                        If HospitalGroup = String.Empty Then
                            HospitalGroup = item.Value
                        Else
                            HospitalGroup = HospitalGroup & "," & item.Value
                        End If

                    End If
                Next
            End If

            HospitalGroup = HospitalGroup.Replace("'", "''")

            'Populate HospitalCode
            HospitalCode = String.Empty

            'if -- Select All -- is choosen then build list of all 
            If lstHospitals.Items(0).Selected Then

                HospitalCode = lstHospitals.Items(0).Value

                'For Each item As ListItem In lstHospitals.Items
                '    If item.Value <> "All" Then  'Don't add Code all 0
                '        If HospitalCode = String.Empty Then
                '            HospitalCode = item.Value
                '        Else
                '            HospitalCode = HospitalCode & "," & item.Value
                '        End If
                '    End If
                'Next
            Else  'if not select all
                For Each item As ListItem In lstHospitals.Items
                    If item.Selected Then
                        If HospitalCode = String.Empty Then
                            HospitalCode = item.Value
                        Else
                            HospitalCode = HospitalCode & "," & item.Value
                        End If
                    End If
                Next
            End If

            ReportType = ddlReportType.SelectedValue.ToString()

            If (ReportType = "SPSummaryByClient") Then
                ReportName = "SelfPay_Summary_byClient"

            ElseIf (ReportType = "SPSummaryByHospital") Then
                ReportName = "SelfPay_Summary_byHospital"

            Else
                ReportName = "SelfPay_Detail_Report"
            End If


            BeginDate = Convert.ToDateTime(tbBeginDate.Text)
            EndDate = Convert.ToDateTime(tbEndDate.Text).AddDays(1).AddSeconds(-1)

            'HospitalGroup = ""
            'HospitalCode = ""

            ReportURL = "%2f" & ReportName & "&rs:Command=Render&CompanyKey=" & CompanyID & "&StartDate=" & BeginDate.ToString("d") & "&EndDate=" & EndDate.ToString("d") & "&HospitalGroup=" & HospitalGroup.ToString() & "&HospitalCode=" & HospitalCode.ToString() & "&ReportToRun=" & ddlReportToRun.SelectedValue.ToString() & "&rs:Format=Excel"
            SharedFunctions.BuildReportURL(ReportName, ReportURL, "Excel")

        Catch ex As Exception
            LogPageError("btnRunReport", ex.Message)
        End Try

    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("SelfPayReport.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class