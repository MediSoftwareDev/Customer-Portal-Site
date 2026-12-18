Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Net.Mail
Imports System.Xml

Public Class SharedFunctions

    'Send email messages
    Shared Sub SendEMail(ByVal ToAddress As String, ByVal ToSubject As String, ByVal ToBody As String, ByVal ParamArray Attachments() As System.Net.Mail.Attachment)

        Dim SMTPServer As New SmtpClient
        SMTPServer.Timeout = 300000
        Dim MailMsg As New MailMessage()

        Dim DevEmail As String = System.Configuration.ConfigurationManager.AppSettings("developer.email")
        Dim DevBCCEmail As String = System.Configuration.ConfigurationManager.AppSettings("developer.BCCemail")
        Dim AppMode As String = System.Configuration.ConfigurationManager.AppSettings("AppMode")

        MailMsg = New MailMessage

        Dim ToAddressAry As String()
        ToAddressAry = Split(ToAddress, ",")
        For Each strTo As String In ToAddressAry
            MailMsg.To.Add(New MailAddress(strTo))
        Next

        If AppMode <> "Prod" Then
            ToSubject = "Sandbox - " & ToSubject
        End If

        MailMsg.Subject = ToSubject
        MailMsg.IsBodyHtml = True
        MailMsg.Body = ToBody

        ''copy developer on password resets
        Dim isTemporaryPasswordEmail As Boolean = InStr(1, ToBody, "Your temporary Medicount password is", CompareMethod.Text) > 0
        If Not (String.Equals(AppMode, "Prod", StringComparison.OrdinalIgnoreCase) AndAlso isTemporaryPasswordEmail) Then

            If DevEmail <> "" And InStr(ToBody, "password is") > 0 Then
                MailMsg.Bcc.Add(DevEmail)
            ElseIf DevBCCEmail <> "" Then
                Dim BCCAddress As String()
                BCCAddress = Split(DevBCCEmail, ",")
                For Each strBCC As String In BCCAddress
                    MailMsg.Bcc.Add(New MailAddress(strBCC))
                Next
            End If
        End If

        For Each attach As System.Net.Mail.Attachment In Attachments
            If IsNothing(attach) = False Then
                MailMsg.Attachments.Add(attach)
            End If
        Next

        Try
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12
            SMTPServer.Send(MailMsg)
        Catch ex As SmtpException
            LogError("SharedFunctions - SendEmail function", "To: " & ToAddress & "  Subject: " & ToSubject & "  Error: " & ex.ToString())
            Throw New Exception("Error sending email: " & ex.Message, ex)
        End Try

    End Sub



    Shared Sub SendSurveyEMail(ByVal ToAddress As String, ByVal ToSubject As String, ByVal ToBody As String, ByVal ParamArray Attachments() As System.Net.Mail.Attachment)

        Dim SMTPServer As New SmtpClient
        SMTPServer.Timeout = 300000
        Dim MailMsg As New MailMessage()

        Dim DevEmail As String = System.Configuration.ConfigurationManager.AppSettings("developer.email")
        Dim DevCCEmail As String = System.Configuration.ConfigurationManager.AppSettings("developer.Survey.CCemail")
        Dim AppMode As String = System.Configuration.ConfigurationManager.AppSettings("AppMode")

        MailMsg = New MailMessage

        Dim ToAddressAry As String()
        ToAddressAry = Split(ToAddress, ",")
        For Each strTo As String In ToAddressAry
            MailMsg.To.Add(New MailAddress(strTo))
        Next

        If AppMode <> "Prod" Then
            ToSubject = "Sandbox - " & ToSubject
        End If

        MailMsg.Subject = ToSubject
        MailMsg.IsBodyHtml = True
        MailMsg.Body = ToBody

        If DevCCEmail <> "" Then
            Dim CCAddress As String()
            CCAddress = Split(DevCCEmail, ",")
            For Each strCC As String In CCAddress
                MailMsg.CC.Add(New MailAddress(strCC))
            Next
        End If

        For Each attach As System.Net.Mail.Attachment In Attachments
            If IsNothing(attach) = False Then
                MailMsg.Attachments.Add(attach)
            End If
        Next

        Dim imgSourcePath As String
        imgSourcePath = HttpContext.Current.Server.MapPath("\images\Medicount_Logo_only.jpg")

        Dim Image1
        Image1 = New Net.Mail.LinkedResource(imgSourcePath, "image/jpeg")
        Image1.ContentId = "medicountlogo"
        Dim View = Net.Mail.AlternateView.CreateAlternateViewFromString(ToBody, Nothing, "text/html")
        View.LinkedResources.Add(Image1)
        MailMsg.AlternateViews.Add(View)

        Try
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12
            SMTPServer.Send(MailMsg)
        Catch ex As SmtpException
            LogError("SharedFunctions - SendEmail function", "To: " & ToAddress & "  Subject: " & ToSubject & "  Error: " & ex.ToString())
            Throw New Exception("Error sending email: " & ex.Message, ex)
        End Try

    End Sub


    'Send email messages for OTP Verfication
    Shared Sub SendEMailOTPVerify(ByVal ToAddress As String, ByVal ToSubject As String, ByVal ToBody As String)

        Dim SMTPServer As New SmtpClient
        SMTPServer.Timeout = 300000
        Dim MailMsg As New MailMessage()

        Dim DevEmail As String = System.Configuration.ConfigurationManager.AppSettings("developer.email")
        Dim DevBCCEmail As String = System.Configuration.ConfigurationManager.AppSettings("developer.BCCemail")
        Dim AppMode As String = System.Configuration.ConfigurationManager.AppSettings("AppMode")

        MailMsg = New MailMessage

        Dim ToAddressAry As String()
        ToAddressAry = Split(ToAddress, ",")
        For Each strTo As String In ToAddressAry
            MailMsg.To.Add(New MailAddress(strTo))
        Next

        If AppMode <> "Prod" Then
            ToSubject = "Sandbox - " & ToSubject
        End If

        MailMsg.Subject = ToSubject
        'MailMsg.Body = ToBody
        MailMsg.IsBodyHtml = True

        ''copy developer on password resets
        If DevEmail <> "" And InStr(ToBody, "password is") > 0 Then
            MailMsg.Bcc.Add(DevEmail)
        ElseIf DevBCCEmail <> "" Then
            Dim BCCAddress As String()
            BCCAddress = Split(DevBCCEmail, ",")
            For Each strBCC As String In BCCAddress
                MailMsg.Bcc.Add(New MailAddress(strBCC))
            Next
        End If

        Dim imgSourcePath As String
        imgSourcePath = HttpContext.Current.Server.MapPath("\images\Medicount_Logo_only.jpg")

        Dim Image1
        Image1 = New Net.Mail.LinkedResource(imgSourcePath, "image/jpeg")
        Image1.ContentId = "medicountlogo"
        Dim View = Net.Mail.AlternateView.CreateAlternateViewFromString(ToBody, Nothing, "text/html")
        View.LinkedResources.Add(Image1)
        MailMsg.AlternateViews.Add(View)

        Try
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12
            SMTPServer.Send(MailMsg)
        Catch ex As SmtpException
            LogError("SharedFunctions - SendEMailOTPVerify function", "To: " & ToAddress & "  Subject: " & ToSubject & "  Error: " & ex.ToString())
            Throw New Exception("Error sending email: " & ex.Message, ex)
        End Try

    End Sub

    'Send specialized email templates
    Shared Function MultiPartMimeCustomerAutoReply(ByVal FromEmail As String, ByVal FromName As String, ByVal ToEmail As String, ByVal Subject As String, ByVal FName As String, ByVal LName As String, ByVal EmailType As String) As String
        Dim strReturn As String = "FALSE"
        Try
            Dim mail As MailMessage = New MailMessage()
            Dim htmlStr As String = ""
            Dim plainStr As String = ""
            Dim xmlDoc As XmlDocument = New XmlDocument()
            xmlDoc.Load(HttpContext.Current.Server.MapPath("/xml/email-autoreplies.xml"))
            Dim strBody As String = ""
            Select Case EmailType
                Case "alert"
                    Dim nodeListContact As XmlNodeList = xmlDoc.SelectNodes("/Emails/Email[@id='alert']")
                    strBody = nodeListContact(0).ChildNodes(0).InnerText
                    htmlStr = strBody
                Case Else
                    Dim nodeList As XmlNodeList = xmlDoc.SelectNodes("/Emails/Email[@id='standard-autoresponse']")
                    strBody = nodeList(0).ChildNodes(0).InnerText
                    htmlStr = strBody
            End Select


            plainStr = StripTags(htmlStr)

            Dim plainView As AlternateView = AlternateView.CreateAlternateViewFromString(plainStr, Nothing, "text/plain")
            mail.AlternateViews.Add(plainView)
            Dim htmlView As AlternateView = AlternateView.CreateAlternateViewFromString(htmlStr, Nothing, "text/html")
            mail.AlternateViews.Add(htmlView)
            ''mail.From = New MailAddress(FromEmail, FromName) ''use web.config setting
            mail.[To].Add(New MailAddress(ToEmail, FName & " " + LName))
            mail.ReplyToList.Add(New MailAddress(ToEmail.ToLower()))  ''NOTE: replytolist is a newer method as of ASP.NET 4+.
            mail.Subject = Subject
            ''Dim smtp As SmtpClient = New SmtpClient("127.0.0.1", 25) ''use web.config setting
            ''smtp.UseDefaultCredentials = True ''use web.config setting
            Dim smtp As New SmtpClient
            smtp.Timeout = 300000
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12
            smtp.Send(mail)
            mail.Dispose()
            strReturn = "TRUE"
        Catch ex As Exception
            strReturn = ex.ToString()
            LogError("SharedFunctions - MultiPartMimeCustomerAutoReply function", "To: " & ToEmail & "  Subject: " & Subject & "  Error: " & ex.ToString())
            Throw New Exception("Error sending email: " & ex.Message, ex)
        End Try

        Return strReturn
    End Function

    'Strip HTML tags
    Shared Function StripTags(ByVal html As String) As String
        ' Remove HTML tags.
        Return Regex.Replace(html, "<.*?>", "")
    End Function

    'Get connection to database from web.config
    Shared Function GetDbConnection() As Data.SqlClient.SqlConnection
        Dim strConnection As String = System.Configuration.ConfigurationManager.ConnectionStrings("CustomerPortal").ConnectionString
        Dim AdoConn As Data.SqlClient.SqlConnection = New Data.SqlClient.SqlConnection(strConnection)
        Return AdoConn
    End Function

    'Get Reporting Services URL from web.config
    Shared Function GetReportServer() As String
        Dim RptServer As String = System.Configuration.ConfigurationManager.AppSettings("report.server.url").ToString
        Return RptServer
    End Function

    'Get Company Name
    Shared Function GetCompany() As String
        Dim CompanyName As String = System.Configuration.ConfigurationManager.AppSettings("CompanyName").ToString
        Return CompanyName
    End Function

    'Export grid data to Excel file
    Shared Function ExportToCSV(dt As DataTable) As String

        Dim sb As New StringBuilder()

        Try
            For k As Integer = 0 To dt.Columns.Count - 1
                'Do not include Total12 or Total24 columns
                If k <> 25 And k <> 26 And k <> 28 Then
                    'add separator 
                    sb.Append("""" + dt.Columns(k).ColumnName + """" + ",")
                End If
            Next

            'append new line 
            sb.Append(vbCr & vbLf)
            For i As Integer = 0 To dt.Rows.Count - 1
                For k As Integer = 0 To dt.Columns.Count - 1
                    'Do not include Total12 or Total24 columns
                    If k <> 25 And k <> 26 And k <> 28 Then
                        'add separator 
                        sb.Append("""" + dt.Rows(i)(k).ToString() + """" + ",")
                    End If
                Next

                'append new line 
                sb.Append(vbCr & vbLf)
            Next
        Catch ex As Exception
            LogError("Shared Functions - ExportToCSV", ex.Message)
        End Try

        Return sb.ToString()

    End Function

    'Export grid data to Excel file
    Shared Function ExportToCSVWOQ(dt As DataTable) As String

        Dim sb As New StringBuilder()

        Try
            For k As Integer = 0 To dt.Columns.Count - 1
                'Do not include Total12 or Total24 columns
                If k = dt.Columns.Count - 1 Then
                    sb.Append(dt.Columns(k).ColumnName)
                Else
                    sb.Append(dt.Columns(k).ColumnName + ",")
                End If
            Next

            'append new line 
            sb.Append(vbCr & vbLf)
            For i As Integer = 0 To dt.Rows.Count - 1
                For k As Integer = 0 To dt.Columns.Count - 1
                    'Do not include Total12 or Total24 columns
                    If k = dt.Columns.Count - 1 Then
                        sb.Append(dt.Rows(i)(k).ToString().Replace(",", ""))
                    Else
                        sb.Append(dt.Rows(i)(k).ToString().Replace(",", "") + ",")
                    End If
                Next

                'append new line 
                sb.Append(vbCr & vbLf)
            Next
        Catch ex As Exception
            LogError("Shared Functions - ExportToCSVWOQ", ex.Message)
        End Try

        Return sb.ToString()

    End Function

    Shared Function SendEmailAlert(ByVal Category As String, ByVal Title As String) As String
        'Return values
        '0=Failure, 1=Success, 2=No Email
        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtNewsArticle As New DataTable
        Dim articleTitle As String, articleSummary As String
        Dim dtUser As New DataTable
        Dim firstname As String, lastname As String
        Dim email As String
        Dim emailSent As String
        Dim intCounter As Integer = 0

        Try
            ''Get NewsFeed content
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "select Title, Summary from tblNewsFeed where Category = '" & Category & "' and Title='" & Title & "'"
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtNewsArticle)

            If dtNewsArticle.Rows.Count > 0 Then
                articleTitle = dtNewsArticle.Rows(0).Item("Title").ToString()
                articleSummary = dtNewsArticle.Rows(0).Item("Summary").ToString()

                If IsDBNull(articleTitle) = True Then
                    Return 0 'Failure
                End If

                adapter.Dispose()
                dtNewsArticle.Dispose()
                cmd.Connection.Close()
                cmd.Dispose()

                ''Send Email to alert subscribers
                cmd.CommandType = CommandType.Text
                cmd.CommandText = "select FirstName, LastName, Email from tblUsers where Active = 1 and IsLockedOut = 0 and EmailAlertSubscription = 1"
                cmd.Connection = SharedFunctions.GetDbConnection()
                adapter.SelectCommand = cmd
                adapter.Fill(dtUser)
                cmd.Connection.Close()
                cmd.Dispose()


                If dtUser.Rows.Count > 0 Then
                    For Each dtRow In dtUser.Rows
                        firstname = dtUser.Rows(intCounter).Item("FirstName").ToString()
                        lastname = dtUser.Rows(intCounter).Item("LastName").ToString()
                        email = dtUser.Rows(intCounter).Item("Email").ToString()

                        If IsDBNull(email) = True Then
                            Return 2 'No email address
                        Else
                            'Create email
                            Try
                                ''SendEMail(email, "New Medicount Alert: " & articleTitle, "A New Medicount Alert has been submitted. To read the full article and download attachments, visit the customer portal at: https://customerportal.medicount.com/")
                                emailSent = MultiPartMimeCustomerAutoReply("", "", email, "Notification - New Medicount Alert post: " & articleTitle, firstname, lastname, "alert")

                            Catch ex As Exception
                                LogError("Shared Functions - SendEmailAlert at line 210 - names loop", ex.Message)
                                ''Return 0
                            End Try
                        End If

                        intCounter = intCounter + 1

                    Next

                    ''Now update newsfeed sent stamp
                    cmd.CommandType = CommandType.Text
                    cmd.CommandText = "Update tblNewsFeed set EmailAlertSent = GetDate() where Category = '" & Category & "' and Title='" & Title & "'"
                    cmd.Connection = SharedFunctions.GetDbConnection()
                    cmd.Connection.Open()
                    cmd.ExecuteNonQuery()
                    cmd.Connection.Close()

                    Return 1 'Success

                Else
                    Return 0 'Failure
                End If
            End If

            Return 0

        Catch ex As Exception
            LogError("Shared Functions - SendEmailAlert", ex.Message)
            Return 0
        Finally
            adapter.Dispose()
            dtUser.Dispose()
            cmd.Dispose()
        End Try

    End Function

    Shared Function Unsubscribe(ByVal Email As String) As Boolean
        'Return values
        '0=Failure, 1=Success, 2=No Email
        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUser As New DataTable

        Try

            ''Now update newsfeed sent stamp
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Update tblUsers set EmailAlertSubscription = 0 where email = '" & Email & "'"
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()
            cmd.Connection.Close()

            Return 1 'Success

        Catch ex As Exception
            LogError("Shared Functions - Unsubscribe", ex.Message)
            Return 0
        Finally
            adapter.Dispose()
            dtUser.Dispose()
            cmd.Dispose()
        End Try


    End Function


    'Validate user login credentials
    Shared Function AuthenticateUser(username As String, password As String, Browser As String) As Int16

        'Return values
        '0=Invalid login, 1=Authorized, 2=Locked account, 3=No account found, 4=Password older than 120 days
        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUser As New DataTable
        Dim passwordLastUpdated As DateTime
        Dim passwordChangeSpan As Integer
        Dim decDBPassword As String = ""


        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spAuth_GetUser"
            cmd.Parameters.Add("@username", SqlDbType.VarChar).Value = username
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtUser)

            If dtUser.Rows.Count > 0 Then
                'Validate if user account locked
                If Convert.ToByte(dtUser.Rows(0).Item("IsLockedOut")) = 1 Or Convert.ToByte(dtUser.Rows(0).Item("Active")) = 0 Then
                    Return 2 'Account locked
                End If

                'Validate user password
                ''Temporarily look for both encrypted and unencrypted passwords until all are encrypted.
                If dtUser.Rows(0).Item("Password").ToString().Length > 100 Then

                    'decDBPassword = CGCipher.Encrypt("Temp@123", SharedFunctions.GetCompany())
                    decDBPassword = CGCipher.Decrypt(dtUser.Rows(0).Item("Password").ToString(), SharedFunctions.GetCompany())
                End If

                If password = decDBPassword Or password = dtUser.Rows(0).Item("Password").ToString() Then

                    'Check to see if password is older than 120 days.
                    passwordLastUpdated = Convert.ToDateTime(dtUser.Rows(0).Item("PasswordLastUpdated").ToString())
                    passwordChangeSpan = (DateTime.Now - passwordLastUpdated).TotalDays

                    If passwordChangeSpan > 90 Then
                        Return 4 'Password has expired
                    End If


                    'Setup user session and security
                    HttpContext.Current.Session("UserName") = username
                    HttpContext.Current.Session("UserID") = dtUser.Rows(0).Item("UserID").ToString()
                    HttpContext.Current.Session("LoginName") = dtUser.Rows(0).Item("LoginName").ToString()
                    HttpContext.Current.Session("CompanyID") = dtUser.Rows(0).Item("CompanyID").ToString()
                    HttpContext.Current.Session("CurrentCompanyID") = dtUser.Rows(0).Item("CurrentCompanyID").ToString()
                    HttpContext.Current.Session("CompanyNumber") = dtUser.Rows(0).Item("CompanyNumber").ToString()
                    HttpContext.Current.Session("CurrentCompanyNumber") = dtUser.Rows(0).Item("CurrentCompanyNumber").ToString()
                    HttpContext.Current.Session("CompanyName") = dtUser.Rows(0).Item("CompanyName").ToString()
                    HttpContext.Current.Session("CurrentCompanyName") = dtUser.Rows(0).Item("CurrentCompanyName").ToString()
                    HttpContext.Current.Session("Email") = dtUser.Rows(0).Item("Email").ToString()
                    HttpContext.Current.Session("SecRole") = dtUser.Rows(0).Item("UserType").ToString()
                    HttpContext.Current.Session("Browser") = Browser
                    HttpContext.Current.Session("IsSurvey") = dtUser.Rows(0).Item("IsSurvey").ToString()
                    HttpContext.Current.Session("IsESSplit") = dtUser.Rows(0).Item("ESSplit").ToString()

                    HttpContext.Current.Session("AcctExecName") = dtUser.Rows(0).Item("AcctExecName").ToString()
                    HttpContext.Current.Session("AcctExecEmailID") = dtUser.Rows(0).Item("AcctExecEmailID").ToString()
                    HttpContext.Current.Session("AcctExecPhoneNo") = dtUser.Rows(0).Item("AcctExecPhoneNo").ToString()

                    'Record date of last login date
                    UpdateLastLoginDate(Browser)

                    If dtUser.Rows(0).Item("TFA") = 0 Then ' TWO Factor Authentication Flag
                        Return 5 'Authorized
                    Else
                        Return 1 'Authorized
                    End If

                Else
                    Return 0 'Invalid login
                End If
            Else
                Return 3 'No account found
            End If
        Catch ex As Exception
            LogError("Shared Functions - AuthenticateUser", ex.Message)
            Return 3
        Finally
            adapter.Dispose()
            cmd.Dispose()
            dtUser.Dispose()
        End Try

    End Function

    'Validate user exists
    Shared Function ValidateUserName(username As String) As Boolean

        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUser As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spAuth_GetUser"
            cmd.Parameters.Add("@username", SqlDbType.VarChar).Value = username
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtUser)

            'Check that user record retrieved
            If dtUser.Rows.Count >= 1 Then
                Return True
            Else
                Return False
            End If

        Catch ex As Exception
            LogError("Shared Functions - ValidateUserName", ex.Message)
            Return False
        Finally
            adapter.Dispose()
            cmd.Dispose()
            dtUser.Dispose()
        End Try
    End Function

    'Validate email address
    Shared Function ValidateEmailAddress(Email As String) As Boolean

        '0 fail '1 pass
        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUser As New DataTable
        Dim dbEmail As String

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Select Email from tblUsers where Email = '" & Email & "'"
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtUser)

            If dtUser.Rows.Count > 0 Then

                dbEmail = dtUser.Rows(0).Item("Email").ToString()

                If Email = dbEmail Then
                    Return False
                Else
                    Return True
                End If
            End If
        Catch ex As Exception
            LogError("Shared Functions - ValidateEmailAddress", ex.Message)
            Return False
        Finally
            adapter.Dispose()
            cmd.Dispose()
            dtUser.Dispose()
        End Try

    End Function


    'Update selected company to database User table
    Shared Sub UpdateCurrentCompany()

        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUser As New DataTable

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Update tblUsers Set ProfileCompanyID=" & HttpContext.Current.Session("CurrentCompanyID") & "Where UserName='" & HttpContext.Current.Session("UserName") & "' "
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()
            cmd.Connection.Close()
            cmd.Dispose()

            'Update Current Session information
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spAuth_GetUser"
            cmd.Parameters.Add("@username", SqlDbType.VarChar).Value = HttpContext.Current.Session("UserName")
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtUser)

            If dtUser.Rows.Count > 0 Then
                HttpContext.Current.Session("CurrentCompanyNumber") = dtUser.Rows(0).Item("CurrentCompanyNumber").ToString()
                HttpContext.Current.Session("CurrentCompanyName") = dtUser.Rows(0).Item("CurrentCompanyName").ToString()
                HttpContext.Current.Session("IsESSplit") = dtUser.Rows(0).Item("ESSplit").ToString()

                HttpContext.Current.Session("AcctExecName") = dtUser.Rows(0).Item("AcctExecName").ToString()
                HttpContext.Current.Session("AcctExecEmailID") = dtUser.Rows(0).Item("AcctExecEmailID").ToString()
                HttpContext.Current.Session("AcctExecPhoneNo") = dtUser.Rows(0).Item("AcctExecPhoneNo").ToString()
            End If
        Catch ex As Exception
            LogError("Shared Functions - UpdateCurrentCompany", ex.Message)
        Finally
            adapter.Dispose()
            dtUser.Dispose()
        End Try

    End Sub

    'Update last login date in Users table
    Shared Sub UpdateLastLoginDate(Browser As String)

        Dim cmd As New SqlCommand()

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Update tblUsers Set LastLoginDate= getDate(), LastLoginBrowserVersion='" & Browser & "' Where username='" & HttpContext.Current.Session("UserName") & "' "
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            LogError("Shared Functions - UpdateLastLoginDate", ex.Message)
        Finally
            cmd.Connection.Close()
        End Try

    End Sub

    'Log system error to database
    Shared Sub LogError(Location As String, ErrorMessage As String)

        Dim cmd As New SqlCommand()
        Dim CompanyID As Integer
        Dim UserName As String, Browser As String

        'Quote causing problems with dynamic sql
        ErrorMessage = Replace(ErrorMessage, "'", "''")

        If IsNothing(HttpContext.Current.Session("CurrentCompanyID")) Then
            CompanyID = 0
        Else
            CompanyID = HttpContext.Current.Session("CurrentCompanyID").ToString()
        End If

        If IsNothing(HttpContext.Current.Session("UserName")) Then
            UserName = "Unkown"
        Else
            UserName = HttpContext.Current.Session("UserName").ToString()
        End If

        If IsNothing(HttpContext.Current.Session("Browser")) Then
            Browser = "Unkown"
        Else
            Browser = HttpContext.Current.Session("Browser").ToString()
        End If

        cmd.CommandType = CommandType.Text
        cmd.CommandText = "Insert into tblErrorLog (CompanyID, UserName, Location, ErrorMsg, Browser) Values(" & CompanyID & ",'" & UserName & "','" & Location & "','" & ErrorMessage & "','" & Browser & "')"
        cmd.Connection = SharedFunctions.GetDbConnection()
        cmd.Connection.Open()
        cmd.ExecuteNonQuery()
        cmd.Connection.Close()
        cmd.Dispose()


        Dim DevEmail As String = System.Configuration.ConfigurationManager.AppSettings("developer.email")
        Dim LANEmail As String = System.Configuration.ConfigurationManager.AppSettings("networkadmin.email")
        Dim SMTPServer As New SmtpClient
        Dim MailMsg As New MailMessage()

        MailMsg = New MailMessage
        MailMsg.To.Add(DevEmail)
        MailMsg.To.Add(LANEmail)

        MailMsg.Subject = "Medicount Site Error Alert"
        MailMsg.IsBodyHtml = True
        MailMsg.Body = "<br />ERROR: " & ErrorMessage & "<br .>Company ID: " & CompanyID & "<br />UserName: " & UserName & "<br />Location: " & Location & "<br />Browser: " & Browser

    End Sub

    Shared Sub LogDownload(ByVal OriginalFileName As String, ByVal FileName As String, ByVal FileLocation As String, ByVal DownloadPage As String)
        Dim cmd As New SqlCommand()
        Dim CompanyID As Integer
        Dim UserName As String, Browser As String

        Try

            If IsNothing(HttpContext.Current.Session("CurrentCompanyID")) Then
                CompanyID = 0
            Else
                CompanyID = HttpContext.Current.Session("CurrentCompanyID").ToString()
            End If

            If IsNothing(HttpContext.Current.Session("UserName")) Then
                UserName = "Unkown"
            Else
                UserName = HttpContext.Current.Session("UserName").ToString()
            End If

            If IsNothing(HttpContext.Current.Session("Browser")) Then
                Browser = "Unkown"
            Else
                Browser = HttpContext.Current.Session("Browser").ToString()
            End If

            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Insert into tblFileDownloadLog (CompanyID, UserName, [FileName], DisplayName, FileLocation, DownloadPage, Browser) Values(" & CompanyID & ",'" & UserName & "','" & OriginalFileName & "', '" & FileName & "','" & FileLocation & "','" & DownloadPage & "','" & Browser & "')"
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()

        Catch ex As Exception
            LogError("Shared Functions - LogDownload", ex.Message)
        Finally
            cmd.Connection.Close()
            cmd.Dispose()
        End Try
    End Sub

    Private Shared Function MailMsg() As MailMessage
        Throw New NotImplementedException()
    End Function

    Shared Function SendOTPCode(UserName As String, strMode As String) As String

        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUser As New DataTable
        Dim otp As String, email As String
        Dim strResult As String

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spAuth_OTPCodeValidation"
            cmd.Parameters.Add("@Mode", SqlDbType.VarChar).Value = strMode
            cmd.Parameters.Add("@UserName", SqlDbType.VarChar).Value = UserName
            cmd.Parameters.Add("@OTPCode", SqlDbType.VarChar).Value = ""
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtUser)

            If dtUser.Rows.Count > 0 Then
                'Create email senting user password
                otp = dtUser.Rows(0).Item("OTPCode").ToString()
                email = dtUser.Rows(0).Item("Email").ToString()
                strResult = dtUser.Rows(0).Item("ConfirmText").ToString()

                If IsDBNull(email) = True Then
                    Return "Email ID not found for this User. Please contact Medicount Inc."
                Else
                    'Create email
                    Try
                        ' String to form HTML content
                        Dim strMsg As String = Nothing
                        strMsg = ""
                        strMsg = strMsg & "<html><body>"
                        strMsg = strMsg & "<div width='310px' align='center'>"
                        strMsg = strMsg & "<table width='310px' align='center' border='0' cellpadding='0' cellspacing='0' bgcolor='white'>"
                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<td><img width='324px' height='105px'src ='cid:medicountlogo' alt='Medicount Logo'></td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr><td><br /></td></tr>"

                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<td><h4><span>Hello " & UserName & ",</span></h4></td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr><td><br /></td></tr>"

                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<td>Your six digit authentication is below. If not used within 5 minutes it will expire.</td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr><td><br /></td></tr>"

                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<td><table style='border-radius: 10px; padding: 16px 16px 16px 16px; border: 1px solid #95D60A;' > "
                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<td>Authenication Code : <b>" & otp & "</b></td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "</table></td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr><td><br /></td></tr>"

                        strMsg = strMsg & "<tr>"
                        strMsg = strMsg & "<td>This message is in response to a recent sign-in attempt. If that wasn't you, please reset your password right away. DO NOT SHARE THIS CODE WITH ANYONE. "
                        strMsg = strMsg & "</td>"
                        strMsg = strMsg & "</tr>"
                        strMsg = strMsg & "<tr><td><br /></td></tr>"
                        strMsg = strMsg & "</table>"

                        strMsg = strMsg & "<br />"
                        strMsg = strMsg & "</div></body></html>"

                        strMsg = strMsg & ""

                        SendEMailOTPVerify(email, "Medicount OTP Credentials", strMsg)

                    Catch ex As Exception
                        Return "Error in Sending Email.Please contact Medicount Inc."
                    End Try

                    Return strResult
                End If
            Else
                Return "No User found."
            End If
        Catch ex As Exception
            LogError("Shared Functions - SendOTPCode", ex.Message)
            Return ""
        Finally
            adapter.Dispose()
            dtUser.Dispose()
            cmd.Dispose()
        End Try

    End Function

    Shared Function VerifyOTP(strOTP As String, strMode As String) As String
        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUser As New DataTable

        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "spAuth_OTPCodeValidation"
            cmd.Parameters.Add("@Mode", SqlDbType.VarChar).Value = strMode
            cmd.Parameters.Add("@OTPCode", SqlDbType.VarChar).Value = strOTP
            cmd.Parameters.Add("@UserName", SqlDbType.VarChar).Value = HttpContext.Current.Session("UserName")
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtUser)

            'Check that user record retrieved
            If dtUser.Rows.Count >= 1 Then
                Dim Result As String
                Result = dtUser.Rows(0)("Result").ToString()
                Return Result
            End If
            Return ""
        Catch ex As Exception
            LogError("Shared Functions - VerifyOTP", ex.Message)
            Return ""
        Finally
            adapter.Dispose()
            cmd.Dispose()
            dtUser.Dispose()
        End Try

    End Function

    'Send temporary password
    Shared Function SendTemporaryPassword(UserName As String) As Int16

        'Return values
        '0=Failure, 1=Success, 2=No Email, 3= In Active
        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUser As New DataTable
        Dim password As String, email As String

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Select email,IsLockedOut from tblUsers where username = '" & UserName & "'"
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtUser)

            If dtUser.Rows.Count > 0 Then
                'Create email senting user password
                password = GenerateTemporaryPassword(UserName)
                email = dtUser.Rows(0).Item("Email").ToString()

                If IsDBNull(email) = True Then
                    Return 2 'No email address
                ElseIf IsDBNull(password) = True Then
                    Return 0 'Failure
                Else
                    'Create email
                    Try
                        SendEMail(email, "Medicount Credentials", "Your temporary Medicount password is : " & password & " <br /><br />For your security, we recommend you reset this temporary password immediately after logging in.  To change your temporary password, log in and select ""My Account.""")
                    Catch ex As Exception
                        Return 0
                    End Try
                    If dtUser.Rows(0).Item("IsLockedOut").ToString() = "1" Then
                        Return 3 'User is un-Locked
                    Else
                        Return 1 'Success
                    End If

                End If
            Else
                Return 0 'Failure
            End If
        Catch ex As Exception
            LogError("Shared Functions - RecoverPassword", ex.Message)
            Return 0
        Finally
            adapter.Dispose()
            dtUser.Dispose()
            cmd.Dispose()
        End Try

    End Function

    'Reset password
    Shared Function ResetPassword(Username As String, NewPassword As String, UserEmail As String) As Boolean

        Dim blnReturn = False
        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUser As New DataTable
        Dim password As String

        ''password = NewPassword
        password = CGCipher.Encrypt(NewPassword, SharedFunctions.GetCompany())

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Update tblUsers set password = '" & password & "', PasswordLastUpdated=GetDate(), LastUpdatedDate=GetDate() where username = '" & Username & "' and email = '" & UserEmail & "'"
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()
            cmd.Connection.Close()

            Return True

        Catch ex As Exception
            LogError("Shared Functions - ResetPassword", ex.Message)
            Return False
        Finally
            adapter.Dispose()
            dtUser.Dispose()
            cmd.Dispose()
        End Try

    End Function

    Shared Function ResetSelfServicePassword(Username As String, NewPassword As String) As Boolean
        Dim encryptedPassword As String = CGCipher.Encrypt(NewPassword, SharedFunctions.GetCompany())

        Try
            Using connection As SqlConnection = SharedFunctions.GetDbConnection()
                Using cmd As New SqlCommand("UPDATE tblUsers SET [Password] = @Password, PasswordLastUpdated = GETDATE(), LastUpdatedDate = GETDATE() WHERE UserName = @UserName", connection)
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = encryptedPassword
                    cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 50).Value = Username
                    connection.Open()
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            LogError("Shared Functions - ResetSelfServicePassword", ex.ToString())
            Return False
        End Try
    End Function

    Shared Function ResetUserPassword(Identifier As String, NewPassword As String) As Boolean
        If String.IsNullOrWhiteSpace(Identifier) Then
            Return False
        End If

        Try
            Dim encryptedPassword As String = CGCipher.Encrypt(NewPassword, SharedFunctions.GetCompany())
            Using connection As SqlConnection = SharedFunctions.GetDbConnection()
                connection.Open()

                Using transaction As SqlTransaction = connection.BeginTransaction(IsolationLevel.Serializable)
                    Dim userId As Integer
                    Using lookup As New SqlCommand("SELECT UserID FROM tblUsers WITH (UPDLOCK, HOLDLOCK) WHERE UserName = @Identifier OR Email = @Identifier", connection, transaction)
                        lookup.Parameters.Add("@Identifier", SqlDbType.NVarChar, 200).Value = Identifier.Trim()

                        Using reader As SqlDataReader = lookup.ExecuteReader()
                            If Not reader.Read() Then
                                Return False
                            End If

                            userId = Convert.ToInt32(reader("UserID"))
                            If reader.Read() Then
                                Return False
                            End If
                        End Using
                    End Using

                    Using update As New SqlCommand("UPDATE tblUsers SET [Password] = @Password, PasswordLastUpdated = GETDATE(), LastUpdatedDate = GETDATE() WHERE UserID = @UserID", connection, transaction)
                        update.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = encryptedPassword
                        update.Parameters.Add("@UserID", SqlDbType.Int).Value = userId

                        If update.ExecuteNonQuery() <> 1 Then
                            Return False
                        End If
                    End Using

                    transaction.Commit()
                    Return True
                End Using
            End Using
        Catch ex As Exception
            LogError("Shared Functions - ResetUserPassword", ex.ToString())
            Return False
        End Try
    End Function

    'Check current password against user typed password
    Shared Function ConfirmCurrentPassword(Username As String, CurrentPassword As String, UserEmail As String) As Boolean

        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUser As New DataTable
        Dim password As String
        Dim decDBPassword As String
        Dim blnReturn As Boolean = False

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Select password, email from tblUsers where username = '" & Username & "' and email = '" & UserEmail & "'"
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtUser)

            If dtUser.Rows.Count > 0 Then

                'Until all passwords are encrypted, check for both encrypted and unencrypted passwords.
                password = dtUser.Rows(0).Item("Password").ToString()
                If password.Length > 100 Then
                    decDBPassword = CGCipher.Decrypt(password, GetCompany())
                    If decDBPassword = CurrentPassword Then
                        blnReturn = True
                    End If
                Else
                    If password = CurrentPassword Then
                        blnReturn = True
                    End If

                End If
            End If

            Return blnReturn

        Catch ex As Exception
            LogError("Shared Functions - ConfirmCurrentPassword", ex.Message)
            Return False
        Finally
            adapter.Dispose()
            dtUser.Dispose()
            cmd.Dispose()
        End Try

    End Function


    Public Shared Function GenerateTemporaryPassword(Username As String) As String

        Const pool As String = "abcdefghijklmnpqrstuvwxyzABCDEFGHIJKLMNPQRSTUVWXYZ123456789$@!"
        Dim stringLength As Integer = 10
        Dim rnd As Random = New Random()
        Dim builder = New StringBuilder()
        Dim tempPass As String

        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUser As New DataTable

        Dim rndSpecialCharacter As String = GenerateRandomSpecialCharacter()
        Dim rndNumber As String = GenerateRandomNumber(1, 3).ToString()
        Dim rndLetter As String = GenerateRandomLetter(2)

        Try
            For i = 0 To stringLength - 1
                Dim c = pool(rnd.[Next](0, pool.Length))
                builder.Append(c)
            Next

            tempPass = builder.Append(rndNumber & rndLetter & rndSpecialCharacter).ToString()
            tempPass = CGCipher.Encrypt(tempPass, SharedFunctions.GetCompany())

            ''Update user password
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Update tblUsers set password = '" & tempPass & "', PasswordLastUpdated=GetDate(), LastUpdatedDate=GetDate(), IsLockedOut = 0 where username = '" & Username & "'"
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()
            cmd.Connection.Close()
            cmd.Dispose()
        Catch ex As Exception
            LogError("Shared Functions - GenerateTemporaryPassword", ex.Message)
            Return 0

        Finally
            adapter.Dispose()
            dtUser.Dispose()
            cmd.Dispose()
        End Try

        Return builder.ToString()
    End Function

    Public Shared Function GenerateRandomSpecialCharacter() As String
        Const pool As String = "$^&#@!"
        Dim StringLength As Integer = 1
        Dim rnd As Random = New Random()
        Dim builder = New StringBuilder()
        For i = 0 To StringLength - 1
            Dim c = pool(rnd.[Next](0, pool.Length))
            builder.Append(c)
        Next
        Return builder.ToString()
    End Function

    Public Shared Function GenerateRandomNumber(StartInt As Integer, EndInt As Integer) As Integer

        Dim rnd As Random = New Random()

        Dim intReturn As Integer = rnd.[Next](StartInt, EndInt)

        Return intReturn

    End Function

    Public Shared Function GenerateRandomLetter(StringLength As Integer) As String
        Const pool As String = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
        Dim rnd As Random = New Random()
        Dim builder = New StringBuilder()
        For i = 0 To StringLength - 1
            Dim c = pool(rnd.[Next](0, pool.Length))
            If i = (StringLength - 1) Then
                builder.Append(c.ToString.ToUpper())  ''force at least one letter to be uppercase
            Else
                builder.Append(c)
            End If

        Next

        Return builder.ToString()
    End Function


    'Change string to only alphanumeric characters
    Shared Function OnlyAlphaNumericChars(ByVal OrigString As String) As String

        Dim lLen As Long
        Dim sAns As String
        Dim lCtr As Long
        Dim sChar As String

        Try
            sAns = ""
            OrigString = Trim(OrigString)
            lLen = Len(OrigString)
            For lCtr = 1 To lLen
                sChar = Mid(OrigString, lCtr, 1)
                If SharedFunctions.IsAlphaNumeric(Mid(OrigString, lCtr, 1)) Then
                    sAns = sAns & sChar
                Else
                    sAns = sAns & ""
                End If
            Next

            sAns = Trim(sAns)

            Do While InStr(1, sAns, "  ") > 0
                sAns = Replace(sAns, "  ", " ")
            Loop

            OnlyAlphaNumericChars = Replace(sAns, "/", "_")
            OnlyAlphaNumericChars = Replace(sAns, " ", "_")

            Return OnlyAlphaNumericChars
        Catch ex As Exception
            LogError("Shared Functions - OnlyAlphaNumericChars", ex.Message)
            Return String.Empty
        End Try

    End Function

    'Check if charater is alphanumeric
    Shared Function IsAlphaNumeric(ByVal sChr As String) As Boolean
        IsAlphaNumeric = sChr Like "[0-9A-Za-z ]"
    End Function

    'Get file extension from file name
    Shared Function GetExtension(ByVal FileName As String) As String
        Dim split As String() = FileName.Split("."c)
        Dim Extension As String = split(split.Length - 1)
        Return Extension
    End Function

    'Get Company Email Addresses for file upload notification emails
    Shared Function GetCompanyNotificationEmail(ByVal FileTypeID As Integer) As String

        Dim cmd As New SqlCommand()
        Dim NotificationEmail As String = Nothing
        Dim drResult As SqlDataReader

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "SELECT NotificationEmail FROM tblCompanyStaffNotification WHERE Company_ID = " & HttpContext.Current.Session("CurrentCompanyID") & " AND FileTypeID = " & FileTypeID.ToString()
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            drResult = cmd.ExecuteReader

            ' If not null( null means no records in table )
            If (drResult.HasRows) Then
                drResult.Read()
                NotificationEmail = drResult.Item("NotificationEmail")
            Else
                NotificationEmail = ""
            End If

        Catch ex As Exception
            LogError("SharedFunctions - GetCompanyNotificationEmail function", ex.Message)
            Return String.Empty
        Finally
            cmd.Connection.Close()
            cmd.Dispose()
        End Try

        Return NotificationEmail

    End Function

    'Get Medicount Email Addresses for file upload notification emails
    Shared Function GetMedicountNotificationEmail(ByVal FileTypeID As Integer) As String

        Dim cmd As New SqlCommand()
        Dim NotificationEmail As String = Nothing
        Dim drResult As SqlDataReader

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "SELECT NotificationEmail FROM tblUploadFileTypes WHERE FileTypeID = " & FileTypeID
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            drResult = cmd.ExecuteReader

            ' If not null( null means no records in table )
            If (drResult.HasRows) Then
                drResult.Read()
                NotificationEmail = drResult.Item("NotificationEmail")
            Else
                NotificationEmail = ""
            End If

        Catch ex As Exception
            LogError("SharedFunctions - GetMedicountNotificationEmail - FileType: " & CStr(FileTypeID), ex.Message)
            Return String.Empty
        End Try

        drResult.Dispose()
        cmd.Connection.Close()
        cmd.Dispose()

        Return NotificationEmail

    End Function


    'Get Medicount Email Attachment for file upload notification emails
    Shared Function GetMedicountNotificationEmailAttachment(ByVal FileTypeID As Integer) As String

        Dim cmd As New SqlCommand()
        Dim NotificationEmailAttachment As String = Nothing
        Dim drResult As SqlDataReader

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "SELECT IsEmailWithAttachment FROM tblUploadFileTypes WHERE FileTypeID = " & FileTypeID
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            drResult = cmd.ExecuteReader

            ' If not null( null means no records in table )
            If (drResult.HasRows) Then
                drResult.Read()
                NotificationEmailAttachment = drResult.Item("IsEmailWithAttachment")
            Else
                NotificationEmailAttachment = ""
            End If

        Catch ex As Exception
            LogError("SharedFunctions - GetMedicountNotificationEmailAttachment - FileType: " & CStr(FileTypeID), ex.Message)
            Return String.Empty
        End Try

        drResult.Dispose()
        cmd.Connection.Close()
        cmd.Dispose()

        Return NotificationEmailAttachment

    End Function
    'Build Reporting Services report URL
    Shared Sub BuildReportURL(ByVal ReportName As String, ByVal ReportURL As String, ByVal ReportFormat As String)

        Dim ReportServer As String = SharedFunctions.GetReportServer()
        Dim ReportServerPath As String = System.Configuration.ConfigurationManager.AppSettings("report.server.path").ToString

        Try
            'Build Complete report URL
            ReportURL = ReportServer & ReportServerPath & ReportURL

            'Run report and export formatted
            If ReportFormat = "PDF" Then
                SharedFunctions.ExportReportPDF(ReportName, ReportURL)
            ElseIf ReportFormat = "WORD" Then
                SharedFunctions.ExportReportWord(ReportName, ReportURL)
            Else 'Excel
                SharedFunctions.ExportReportExcel(ReportName, ReportURL)
            End If
        Catch ex As Exception
            LogError("SharedFunctions - BuildReportURL - URL:" & ReportURL, ex.Message)
        End Try

    End Sub


    'Run Reporting Services report and export to user as PDF
    Shared Sub ExportReportlocalPDF(ReportName As String, ReportURL As String)

        Try
            Dim HttpReq As System.Net.HttpWebRequest = System.Net.HttpWebRequest.Create(ReportURL)
            HttpReq.UseDefaultCredentials = True

            ''Added 3/8/18 to help alleviate 401 errors
            HttpReq.PreAuthenticate = True

            'HttpReq.Credentials = CredentialCache.DefaultCredentials

            Dim strReportUser As String = ConfigurationManager.AppSettings("report.server.username")
            Dim strReportUserPW As String = ConfigurationManager.AppSettings("report.server.password")
            Dim strReportUserDomain As String = ConfigurationManager.AppSettings("report.server.domain")

            HttpReq.Credentials = New System.Net.NetworkCredential(strReportUser, strReportUserPW, strReportUserDomain)

            'My.User.InitializeWithWindowsUser()

            HttpReq.Timeout = 9999999
            HttpReq.KeepAlive = True

            Dim localpath As String
            Dim filename As String
            filename = ReportName & "_" & Now().ToString("yyyyMMddHHmmss") & ".PDF"

            Dim strUserName As String
            strUserName = HttpContext.Current.Session("UserName")
            localpath = HttpContext.Current.Server.MapPath("/DownloadFiles/" & strUserName & "/")

            If (Directory.Exists(localpath) = False) Then
                Directory.CreateDirectory(localpath)
            End If

            For Each deleteFile In Directory.GetFiles(localpath, "*.*", SearchOption.TopDirectoryOnly)
                File.Delete(deleteFile)
            Next

            localpath = localpath & filename

            Dim httpResp As System.Net.HttpWebResponse = CType(HttpReq.GetResponse(), System.Net.HttpWebResponse)
            Dim ResponseStream As System.IO.Stream = httpResp.GetResponseStream
            Dim FileStream As New System.IO.FileStream(localpath, System.IO.FileMode.Create, System.IO.FileAccess.Write)
            Dim Buffer(1024) As Byte
            Dim vCount As Integer = 1

            Do While vCount > 0
                vCount = ResponseStream.Read(Buffer, 0, 1024)
                FileStream.Write(Buffer, 0, vCount)
            Loop

            FileStream.Flush()
            FileStream.Close()

            httpResp.Close()
            HttpReq = Nothing
            httpResp = Nothing

            Dim fInfo As System.IO.FileInfo = New System.IO.FileInfo(localpath)

            HttpContext.Current.Response.Clear()
            HttpContext.Current.Response.ContentType = "application/octet-stream"
            HttpContext.Current.Response.AddHeader("content-length", fInfo.Length.ToString())
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=" & fInfo.Name.Replace(",", ""))
            HttpContext.Current.Response.WriteFile(fInfo.FullName)
            HttpContext.Current.Response.Flush()                        'Sends all currently buffered output to the client.
            HttpContext.Current.Response.SuppressContent = True         'Gets or sets a value indicating whether to send HTTP content to the client.
            HttpContext.Current.ApplicationInstance.CompleteRequest()   'Causes ASP.NET to bypass all

        Catch ex As Exception
            LogError("SharedFunctions - ExportReportPDF - URL:" & ReportURL, ex.Message)
        End Try

    End Sub


    'Run Reporting Services report and export to user as PDF
    Shared Sub ExportReportPDF(ReportName As String, ReportURL As String)

        Try
            Dim HttpReq As System.Net.HttpWebRequest = System.Net.HttpWebRequest.Create(ReportURL)
            HttpReq.UseDefaultCredentials = True

            ''Added 3/8/18 to help alleviate 401 errors
            HttpReq.PreAuthenticate = True


            'HttpReq.Credentials = CredentialCache.DefaultCredentials


            Dim strReportUser As String = ConfigurationManager.AppSettings("report.server.username")
            Dim strReportUserPW As String = ConfigurationManager.AppSettings("report.server.password")
            Dim strReportUserDomain As String = ConfigurationManager.AppSettings("report.server.domain")

            HttpReq.Credentials = New System.Net.NetworkCredential(strReportUser, strReportUserPW, strReportUserDomain)


            'My.User.InitializeWithWindowsUser()


            HttpReq.Timeout = 9999999
            HttpReq.KeepAlive = True

            Dim httpResp As System.Net.HttpWebResponse = HttpReq.GetResponse()
            Dim s As System.IO.Stream = httpResp.GetResponseStream

            Dim ms As New MemoryStream()
            Dim buffer As Byte() = New Byte(9999) {}
            Dim bytesRead As Integer = 0

            Do
                bytesRead = s.Read(buffer, 0, buffer.Length)
                ms.Write(buffer, 0, bytesRead)
            Loop While bytesRead > 0
            ms.Position = 0

            httpResp.Close()
            HttpReq = Nothing
            httpResp = Nothing

            If ms Is Nothing Then
                HttpContext.Current.Response.Write("No records are available for report")
            Else

                HttpContext.Current.Response.Clear()
                HttpContext.Current.Response.ClearHeaders()
                HttpContext.Current.Response.Buffer = True
                HttpContext.Current.Response.ContentType = "application/octet-stream"
                'HttpContext.Current.Response.AddHeader("content-length", fInfo.Length.ToString())
                HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename= " & ReportName & "_" & Now().ToString("yyyyMMdd") & ".PDF")
                HttpContext.Current.Response.BinaryWrite(ms.ToArray())
                HttpContext.Current.Response.Flush()                        'Sends all currently buffered output to the client.
                HttpContext.Current.Response.SuppressContent = True         'Gets or sets a value indicating whether to send HTTP content to the client.
                HttpContext.Current.ApplicationInstance.CompleteRequest()   'Causes ASP.NET to bypass all

                'HttpContext.Current.Response.Buffer = True
                'HttpContext.Current.Response.ClearHeaders()
                'HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.UTF8
                'HttpContext.Current.Response.ContentType = "application/pdf"
                'HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename= " & ReportName & "_" & Now().ToString("yyyyMMdd") & ".PDF")
                'HttpContext.Current.Response.BinaryWrite(ms.ToArray())
                'HttpContext.Current.Response.OutputStream.Flush()
                'HttpContext.Current.Response.OutputStream.Close()
                ms.Dispose()

            End If
        Catch ex As Exception
            LogError("SharedFunctions - ExportReportPDF - URL:" & ReportURL, ex.Message)
        End Try

    End Sub

    'Run Reporting Services report and export to user as Excel file
    Shared Sub ExportReportExcel(ReportName As String, ReportURL As String)

        Try
            Dim HttpReq As System.Net.HttpWebRequest = System.Net.HttpWebRequest.Create(ReportURL)
            HttpReq.UseDefaultCredentials = True

            ''Added 3/8/18 to help alleviate 401 errors
            HttpReq.PreAuthenticate = True
            'HttpReq.Credentials = CredentialCache.DefaultCredentials


            Dim strReportUser As String = ConfigurationManager.AppSettings("report.server.username")
            Dim strReportUserPW As String = ConfigurationManager.AppSettings("report.server.password")
            Dim strReportUserDomain As String = ConfigurationManager.AppSettings("report.server.domain")

            HttpReq.Credentials = New System.Net.NetworkCredential(strReportUser, strReportUserPW, strReportUserDomain)


            'My.User.InitializeWithWindowsUser()

            HttpReq.Timeout = 9999999
            HttpReq.KeepAlive = True

            Dim httpResp As System.Net.HttpWebResponse = HttpReq.GetResponse()
            Dim s As System.IO.Stream = httpResp.GetResponseStream

            Dim ms As New MemoryStream()
            Dim buffer As Byte() = New Byte(9999) {}
            Dim bytesRead As Integer = 0
            Do
                bytesRead = s.Read(buffer, 0, buffer.Length)
                ms.Write(buffer, 0, bytesRead)
            Loop While bytesRead > 0
            ms.Position = 0

            httpResp.Close()
            HttpReq = Nothing
            httpResp = Nothing

            If ms Is Nothing Then
                HttpContext.Current.Response.Write("No records are available for report")
            Else
                HttpContext.Current.Response.Buffer = True
                HttpContext.Current.Response.ContentType = "application/vnd.ms-excel"
                HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename= " & ReportName & "_" & Now().ToString("yyyyMMdd") & ".XLS")
                HttpContext.Current.Response.OutputStream.Write(ms.ToArray(), 0, ms.ToArray().Length)
                HttpContext.Current.Response.OutputStream.Flush()
                HttpContext.Current.Response.OutputStream.Close()
                ms.Dispose()
            End If

        Catch ex As Exception
            LogError("SharedFunctions - ExportReportExcel - URL:" & ReportURL, ex.Message)
        End Try
    End Sub
    'Run Reporting Services report and export to user as Word
    Shared Sub ExportReportWord(ReportName As String, ReportURL As String)


        Try
            Dim HttpReq As System.Net.HttpWebRequest = System.Net.HttpWebRequest.Create(ReportURL)
            HttpReq.UseDefaultCredentials = True

            ''Added 3/8/18 to help alleviate 401 errors
            HttpReq.PreAuthenticate = True


            'HttpReq.Credentials = CredentialCache.DefaultCredentials


            Dim strReportUser As String = ConfigurationManager.AppSettings("report.server.username")
            Dim strReportUserPW As String = ConfigurationManager.AppSettings("report.server.password")
            Dim strReportUserDomain As String = ConfigurationManager.AppSettings("report.server.domain")

            HttpReq.Credentials = New System.Net.NetworkCredential(strReportUser, strReportUserPW, strReportUserDomain)


            'My.User.InitializeWithWindowsUser()


            HttpReq.Timeout = 9999999
            HttpReq.KeepAlive = True

            Dim httpResp As System.Net.HttpWebResponse = HttpReq.GetResponse()
            Dim s As System.IO.Stream = httpResp.GetResponseStream

            Dim ms As New MemoryStream()
            Dim buffer As Byte() = New Byte(9999) {}
            Dim bytesRead As Integer = 0

            Do
                bytesRead = s.Read(buffer, 0, buffer.Length)
                ms.Write(buffer, 0, bytesRead)
            Loop While bytesRead > 0
            ms.Position = 0

            httpResp.Close()
            HttpReq = Nothing
            httpResp = Nothing

            If ms Is Nothing Then
                HttpContext.Current.Response.Write("No records are available for report")
            Else
                HttpContext.Current.Response.Buffer = True
                HttpContext.Current.Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
                HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename= " & ReportName & "_" & Now().ToString("yyyyMMdd") & ".docx")
                HttpContext.Current.Response.OutputStream.Write(ms.ToArray(), 0, ms.ToArray().Length)
                HttpContext.Current.Response.OutputStream.Flush()
                HttpContext.Current.Response.OutputStream.Close()
                ms.Dispose()
            End If
        Catch ex As Exception
            LogError("SharedFunctions - ExportReportPDF - URL:" & ReportURL, ex.Message)
        End Try

    End Sub
    'Log Report Execution to database
    Shared Sub LogReportExecution(ReportName As String, Parameters As String, Format As String, MVA As Int16)

        Dim cmd As New SqlCommand()
        Dim CompanyID As Integer
        Dim UserName As String

        'Clean out old records
        cmd.CommandType = CommandType.Text
        cmd.CommandText = "Delete From tblReportExecutionLog Where RunDate <= DateAdd(D,-120,GetDate())"
        cmd.Connection = SharedFunctions.GetDbConnection()
        cmd.Connection.Open()
        cmd.ExecuteNonQuery()
        cmd.Connection.Close()

        'Log report execution to database table
        If IsNothing(HttpContext.Current.Session("CurrentCompanyID")) Then
            CompanyID = 0
        Else
            CompanyID = HttpContext.Current.Session("CurrentCompanyID").ToString()
        End If

        If IsNothing(HttpContext.Current.Session("UserName")) Then
            UserName = "Unkown"
        Else
            UserName = HttpContext.Current.Session("UserName").ToString()
        End If

        cmd.CommandType = CommandType.Text
        cmd.CommandText = "Insert into tblReportExecutionLog (CompanyID, UserName, ReportName, [Parameters], [Format], MVA) Values(" & CompanyID & ",'" & UserName & "','" & ReportName & "','" & Parameters & "','" & Format & "'," & MVA & ")"
        cmd.Connection = SharedFunctions.GetDbConnection()
        cmd.Connection.Open()
        cmd.ExecuteNonQuery()
        cmd.Connection.Close()
        cmd.Dispose()

    End Sub

    Shared Sub PopulateVendorGroupDropdown(ByRef ddlVendor As DropDownList)

        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtList As New DataTable

        Try

            'Get list of file types
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Select 0 as VendorID, 'All' as VendorName Union Select VendorID,VendorName from tbl_VendorConfig order by VendorID"

            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtList)

            ddlVendor.DataSource = dtList
            ddlVendor.DataTextField = "VendorName"
            ddlVendor.DataValueField = "VendorID"
            ddlVendor.DataBind()

        Catch ex As Exception
            Throw ex
        Finally
            adapter.Dispose()
            dtList.Dispose()
        End Try
    End Sub

End Class
