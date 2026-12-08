Public Class SiteAdministration
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        pnlSiteConfigAdmin.Visible = False
        pnlSiteConfigManager.Visible = False
        pnlReportConfig.Visible = False

        'If Page.IsPostBack = False Then
        If Session("SecRole") = "Admin" Then
            pnlUserAccount.Visible = True
            pnlUserAccountMgr.Visible = True
            pnlSiteConfigAdmin.Visible = True
            pnlAdminReports.Visible = True
            pnlAuditReports.Visible = True
            pnlLogReports.Visible = True
            pnlMgmtReports.Visible = True
            pnlReportConfig.Visible = True
        End If

        If Session("SecRole") = "Manager" Then
            pnlUserAccount.Visible = False
            pnlUserAccountMgr.Visible = True
            pnlSiteConfigManager.Visible = True
            pnlAdminReports.Visible = True
            pnlAuditReports.Visible = True
            pnlLogReports.Visible = True
            pnlMgmtReports.Visible = True
            pnlReportConfig.Visible = True
        End If
        'End If

    End Sub

End Class