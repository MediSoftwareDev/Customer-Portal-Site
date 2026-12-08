
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Script.Services
Imports System.Web.Services


Public Class ContactUs
    Inherits System.Web.UI.Page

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

            'tbName.Text = Session("LoginName").ToString
            'tbEmail.Text = Session("Email").ToString
            tbAEName.Text = Session("AcctExecName").ToString
        End If

        GetCompanyList()
        LoadContacts()

    End Sub

    <WebMethod(EnableSession:=True)>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json)>
    Public Shared Function GetCompanyList() As List(Of Object)
        Dim result As New List(Of Object)
        Using conn As New SqlConnection()
            Using cmd As New SqlCommand("spRpt_GetCompanyList_ContactForm", conn)
                cmd.Connection = SharedFunctions.GetDbConnection()
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.Add("@SecRole", SqlDbType.VarChar).Value = HttpContext.Current.Session("SecRole").ToString()
                cmd.Parameters.Add("@CompanyID", SqlDbType.VarChar).Value = HttpContext.Current.Session("CurrentCompanyID").ToString()
                cmd.Connection.Open()
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        result.Add(New With {Key .CompanyCode = reader("CompanyCode").ToString(), Key .CompanyName = reader("CompanyName").ToString()})
                    End While
                End Using
                cmd.Connection.Close()
            End Using
        End Using
        Return result
    End Function

    Protected Sub LoadContacts()

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim dtList As New DataTable

        Sql = "Select Name + Case When Title = '' then '' else ' (' + Title + ')' end As Name, Phone, Email, ContactType From tblContactUs order by Name asc"

        Try

            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtList)

            Dim dvList As New DataView(dtList)
            dvList.RowFilter = "ContactType = 'Account'"
            gvAccount.DataSource = dvList
            gvAccount.DataBind()

            dvList.RowFilter = "ContactType = 'Operations'"
            gvOperations.DataSource = dvList
            gvOperations.DataBind()

        Catch ex As Exception
            LogPageError("LoadContacts", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Try
            'Send email with question to Medicount
            Dim SB As New StringBuilder
            SB.Append("A question has been submitted by:<br>")
            SB.Append("<br>UserName: " & Session("UserName"))
            SB.Append("<br>Name: " & tbName.Text.Trim)
            SB.Append("<br>Email Address: " & tbEmail.Text.Trim)
            SB.Append("<br>Company: " & Session("CurrentCompanyName"))
            SB.Append("<br>Date: " & Now().ToShortDateString)
            SB.Append("<br>Message: " & tbComments.Text.Trim)
            SB.Append("<br><br>")

            Dim AEEmail As String
            AEEmail = Session("AcctExecEmailID").ToString

            SharedFunctions.SendEMail(System.Configuration.ConfigurationManager.AppSettings("contactus.question.email") & "," & AEEmail, "Customer Portal Contact Us Question", SB.ToString)
        Catch ex As Exception
            LogPageError("btnSubmit", ex.Message)
        End Try

        lbSuccess.Text = "Your question has been sent to Medicount."
        tbName.Text = ""
        tbEmail.Text = ""
        tbComments.Text = ""

    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("ContactUs.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class