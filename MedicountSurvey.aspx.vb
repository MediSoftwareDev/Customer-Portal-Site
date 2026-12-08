Imports System.Data
Imports System.Data.SqlClient
Public Class MedicountSurvey
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Or Session("SecRole") = "Manager" Or Session("SecRole") = "Auditor" Or Session("SecRole") = "User" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

    End Sub

    Protected Sub btnLater_Click(sender As Object, e As EventArgs) Handles btnLater.Click

        Session.Abandon()
        Response.Redirect("~/Login.aspx")

    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Dim Sql As String = ""
        Dim cmd As New SqlCommand()
        Dim dtList As New DataTable

        'Sql = "Insert into tblSurvey(UserID,Q1,Q2) Values (" & Session("UserID") & "," & rdbtnQ1.SelectedValue & "," & rdbtnQ2.SelectedValue & ")"
        Try

            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "sp_InsertSurvey"

            cmd.Parameters.AddWithValue("@UserID", Session("UserID").ToString())
            cmd.Parameters.AddWithValue("@Q1", rdbtnQ1.SelectedValue.ToString())
            cmd.Parameters.AddWithValue("@Q2", rdbtnQ2.SelectedValue.ToString())
            cmd.Parameters.AddWithValue("@Comments", tbComments.Text.ToString())

            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()
            cmd.Connection.Close()
            cmd.Dispose()
            Session.Abandon()

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alert", " alert('Thanks for Submitting the Survey'); window.location='" + Request.ApplicationPath + "Login.aspx';", True)

            'Response.Redirect("~/Login.aspx")

            If (rdbtnQ1.SelectedValue.ToString() = "1" Or rdbtnQ1.SelectedValue.ToString() = "2" Or rdbtnQ2.SelectedValue.ToString() = "1" Or
                rdbtnQ2.SelectedValue.ToString() = "2" Or tbComments.Text.ToString().Trim() <> "") Then

                Dim AcctExecName As String = ""
                Dim AcctExecEmailID As String = ""
                AcctExecName = Session("AcctExecName").ToString()
                AcctExecEmailID = Session("AcctExecEmailID").ToString()

                If AcctExecName <> "" And AcctExecEmailID <> "" Then
                    Try
                        ' String to form HTML content
                        Dim strMsg As String = Nothing
                        strMsg = ""
                        strMsg = strMsg & "<html><body>"
                        strMsg = strMsg & "<div >"
                        strMsg = strMsg & "<table border='0' cellpadding='0' cellspacing='0' bgcolor='white'>"
                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<td><img width='324px' height='105px'src ='cid:medicountlogo' alt='Medicount Logo'></td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr><td><br /></td></tr>"

                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<td><h4><span>Hello " & AcctExecName & ",</span></h4></td>"
                        strMsg = strMsg & "</tr>"

                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<td>We have received a low rating/Comments in the customer portal survey. Please see the below response from our client.</td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr><td><br /></td></tr>"

                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<td><b>User Name : </b>" & Session("LoginName").ToString() & "</td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<td><b>Company : </b>" & Session("CompanyNumber").ToString() + " - " + Session("CompanyName").ToString() & "</td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<tr><td><br /></td></tr>"

                        strMsg = strMsg & "<td>" & lblQ1.Text.ToString() & "</td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<td><b>Rating : " & rdbtnQ1.SelectedItem.Text.ToString() & "</b></td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<tr><td><br /></td></tr>"

                        strMsg = strMsg & "<td>" & lblQ2.Text.ToString() & "</td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<td><b>Rating : " & rdbtnQ2.SelectedItem.Text.ToString() & "</b></td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr><td><br /></td></tr>"

                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<td><b>Comments : </b>" & tbComments.Text.ToString().Trim() & "</td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr><td><br /></td></tr>"
                        strMsg = strMsg & "</table></td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr><td><br /></td></tr>"

                        strMsg = strMsg & "</table>"

                        strMsg = strMsg & "<br />"
                        strMsg = strMsg & "</div></body></html>"

                        strMsg = strMsg & ""

                        SharedFunctions.SendSurveyEMail(AcctExecEmailID, "Medicount - Customer Portal Survey", strMsg)

                    Catch ex As Exception
                        LogPageError("Send Email", ex.Message)
                    End Try


                End If

            End If

        Catch ex As Exception
            LogPageError("Insert Survey", ex.Message)
        Finally

        End Try

    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("Survey.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class