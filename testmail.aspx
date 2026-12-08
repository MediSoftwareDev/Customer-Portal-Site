
<%@ Import Namespace="Microsoft.VisualBasic" %>
<%@ Import Namespace="System.Net.Mail" %>
<%@ Import Namespace="System" %>
<%@ Import Namespace="System.Configuration" %>
<%@ Import Namespace="System.IO" %>
<%@ Import Namespace="System.Web" %>
<%@ Import Namespace="System.Net" %>
<%@ Import Namespace="System.Data" %>
<%@ Page Language="VB" %>

<script runat="server">
    Shared Sub SendEMail(ByVal ToAddress As String, ByVal ToSubject As String, ByVal ToBody As String, ByVal ParamArray Attachments() As System.Net.Mail.Attachment)

        Dim SMTPServer As SmtpClient = New SmtpClient()
        SMTPServer.Host = "smtp.medicount.com"
        SMTPServer.Port = "25"
        SMTPServer.Credentials = New System.Net.NetworkCredential("medicountdom\itnotifications", "d0nt@skm3")

        ''Dim SMTPServer As New SmtpClient
        Dim MailMsg As New MailMessage()

        MailMsg = New MailMessage
        MailMsg.From = New MailAddress("itnotifications@medicount.com")
        MailMsg.To.Add(ToAddress)
        MailMsg.Subject = ToSubject
        MailMsg.IsBodyHtml = True
        MailMsg.Body = ToBody

        For Each attach As System.Net.Mail.Attachment In Attachments
            If IsNothing(attach) = False Then
                MailMsg.Attachments.Add(attach)
            End If
        Next

        Try
            SMTPServer.Send(MailMsg)
        Catch ex As SmtpException
            HttpContext.Current.Response.Write(ex.Message & "-" & ex.InnerException.ToString)
        Finally
            HttpContext.Current.Response.Write("Email Sent.")
        End Try


    End Sub

</script>

<!DOCTYPE html>
<html lang="en" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta charset="utf-8" />
    <title></title>    
</head>
<body>
    <form id="form1" runat="server">   
        <% SendEMail("mtaylor@cgmarcom.com", "test", "test email")%>
    </form>
</body>
</html>
