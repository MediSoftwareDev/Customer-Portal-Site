
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class UserAccountManagement
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("CompanyID") = "282" Or Session("SecRole") = "Auditor" Then  'Disable for Medicount staff. Can not create accounts with this form
            WUC_MaintainCreateUser.Visible = False
        End If

    End Sub

    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("UserAccountMaintenance.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class