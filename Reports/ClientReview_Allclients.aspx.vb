Public Class ClientReview_Allclients
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        lbError.Text = ""
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

    End Sub

    Protected Sub btnRunReport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRunReport.Click

        Dim P1BeginDate As String = tbP1BeginDate.Text.ToString()
        Dim P1EndDate As String = tbP1EndDate.Text.ToString()
        Dim P2BeginDate As String = tbP2BeginDate.Text.ToString()
        Dim P2EndDate As String = tbP2EndDate.Text.ToString()
        Dim ReportServer As String = SharedFunctions.GetReportServer()
        Dim ReportURL As String, ReportName As String, Parameters As String
        Dim ESSplit As Int16

        Try

            If ddlVersion.SelectedValue = "DOE" Then
                ReportName = "ClientReview_AllClients_ByDOE"
            Else 'ddlVersion.SelectedValue = "DOS"
                ReportName = "ClientReview_AllClients_ByDOS"
            End If
            ESSplit = rdbtnESSplit.SelectedItem.Value


            If P2BeginDate = String.Empty Then
                ReportURL = "%2f" & ReportName & "&rs:Command=Render&Period1BeginDate=" & P1BeginDate & "&Period1EndDate=" & P1EndDate & "&ESSplit=" & ESSplit & "&rs:Format=PDF"
            Else
                ReportURL = "%2f" & ReportName & "&rs:Command=Render&Period1BeginDate=" & P1BeginDate & "&Period1EndDate=" & P1EndDate & "&Period2BeginDate=" & P2BeginDate & "&Period2EndDate=" & P2EndDate & "&ESSplit=" & ESSplit & "&rs:Format=PDF"
            End If

            SharedFunctions.BuildReportURL(ReportName, ReportURL, "PDF")

            Parameters = "P1BeginDate:" & P1BeginDate & "  P1EndDate:" & P1EndDate & "  P2BeginDate:" & P2BeginDate & "  P2EndDate:" & P2EndDate
            SharedFunctions.LogReportExecution(ReportName, Parameters, "PDF", 0)

        Catch ex As Exception
            LogPageError("btnRunReport", ex.Message)
        End Try

    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("ClientReview_Allclients.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class