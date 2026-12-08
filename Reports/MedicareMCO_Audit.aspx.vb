
Imports System.IO
Imports System.Data.SqlClient
Imports System.Data

Public Class MedicareMCO_Audit
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Or Session("SecRole") = "Auditor" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Not IsPostBack Then

            lbError.Text = ""

        End If
    End Sub

    Protected Sub btnRunReport_Click(sender As Object, e As EventArgs) Handles btnRunReport.Click

        Dim CompanyID As String 'Build list below
        Dim BeginDate As DateTime
        Dim EndDate As DateTime
        Dim ReportServer As String = SharedFunctions.GetReportServer()
        Dim ReportURL As String, Parameters As String

        Try
            'Populate CompanyID
            CompanyID = Session("CurrentCompanyID").ToString

            BeginDate = Convert.ToDateTime(tbBeginDate.Text)
            EndDate = Convert.ToDateTime(tbEndDate.Text).AddDays(1).AddSeconds(-1)

            If ddlFormat.SelectedItem.Text = "PDF" Then
                ReportURL = "%2f" & "MedicareAndMedicareMCO" & "&rs:Command=Render&CompanyKey=" & CompanyID & "&PayerGroupCode=MCARE,MCHMO&Software=All&StartDate=" & BeginDate.ToString("d") & "&EndDate=" & EndDate.ToString("d") & "&OnlyNonTX=" & chkNonTX.Checked & "&OnlyNonEM=" & chkNonEM.Checked & "&rs:Format=" & ddlFormat.SelectedItem.Text
            Else  'Excel
                ReportURL = "%2f" & "MedicareAndMedicareMCO_Excel" & "&rs:Command=Render&CompanyKey=" & CompanyID & "&PayerGroupCode=MCARE,MCHMO&Software=All&StartDate=" & BeginDate.ToString("d") & "&EndDate=" & EndDate.ToString("d") & "&OnlyNonTX=" & chkNonTX.Checked & "&OnlyNonEM=" & chkNonEM.Checked & "&rs:Format=" & ddlFormat.SelectedItem.Text
            End If

            SharedFunctions.BuildReportURL("MedicareAndMedicareMCO", ReportURL, ddlFormat.SelectedItem.Text)

            Parameters = "BeginDate:" & BeginDate.ToString("d") & "  EndDate:" & EndDate.ToString("d")
            SharedFunctions.LogReportExecution("MedicareAndMedicareMCO_Audit", Parameters, ddlFormat.SelectedItem.Text, 0)

        Catch ex As Exception
            LogPageError("btnRunReport", ex.Message)
        End Try

    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("MedicareMCO_Audit.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class