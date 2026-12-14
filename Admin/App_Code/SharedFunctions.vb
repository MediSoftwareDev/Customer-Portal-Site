
Imports Microsoft.VisualBasic
Imports System.Net.Mail
Imports System
Imports System.Configuration
Imports System.IO
Imports System.Web
Imports System.Net
Imports System.Data.SqlClient
Imports System.Data


Public Class SharedFunctions

    'Send email messages
    Shared Sub SendEMail(ByVal ToAddress As String, ByVal ToSubject As String, ByVal ToBody As String, ByVal ParamArray Attachments() As System.Net.Mail.Attachment)

        Dim SMTPServer As New SmtpClient
        SMTPServer.Timeout = 300000
        Dim MailMsg As New MailMessage()

        MailMsg = New MailMessage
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
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12
            SMTPServer.Send(MailMsg)
        Catch ex As SmtpException
            LogError("SharedFunctions - SendEmail function", "To: " & ToAddress & "  Subject: " & ToSubject & "  Error: " & ex.Message & "-" & ex.InnerException.ToString)
            Throw New Exception("Error sending email: " & ex.Message & "-" & ex.InnerException.ToString)
        End Try

    End Sub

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

    'Validate user login credentials
    Shared Function AuthenticateUser(username As String, password As String, Browser As String) As Int16

        'Return values
        '0=Invalid login, 1=Authorized, 2=Locked account, 3=No account found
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

            If dtUser.Rows.Count > 0 Then
                'Validate if user account locked
                If Convert.ToByte(dtUser.Rows(0).Item("IsLockedOut")) = 1 Or Convert.ToByte(dtUser.Rows(0).Item("Active")) = 0 Then
                    Return 2 'Account locked
                End If

                'Validate user password
                If password = dtUser.Rows(0).Item("Password").ToString() Then

                    'Setup user session and security
                    HttpContext.Current.Session("UserName") = username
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

                    'Record date of last login
                    UpdateLastLoginDate(Browser)

                    Return 1 'Authorized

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

    End Sub

    'Recover forgotten passwords
    Shared Function RecoverPassword(UserName As String) As Int16

        'Return values
        '0=Failure, 1=Success, 2=No Email
        Dim cmd As New SqlCommand()
        Dim adapter As New SqlDataAdapter
        Dim dtUser As New DataTable
        Dim password As String, email As String

        Try
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Select password, email from tblUsers where username = '" & UserName & "'"
            cmd.Connection = SharedFunctions.GetDbConnection()
            adapter.SelectCommand = cmd
            adapter.Fill(dtUser)

            If dtUser.Rows.Count > 0 Then
                'Create email senting user password
                password = dtUser.Rows(0).Item("Password").ToString()
                email = dtUser.Rows(0).Item("Email").ToString()

                If IsDBNull(email) = True Then
                    Return 2 'No email address
                ElseIf IsDBNull(password) = True Then
                    Return 0 'Failure
                Else
                    'Create email
                    Try
                        SendEMail(email, "Medicount Credentials", "Your Medicount password is: " & password)
                    Catch ex As Exception
                        Return 0
                    End Try

                    Return 1 'Success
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
            Else 'Excel
                SharedFunctions.ExportReportExcel(ReportName, ReportURL)
            End If
        Catch ex As Exception
            LogError("SharedFunctions - BuildReportURL - URL:" & ReportURL, ex.Message)
        End Try

    End Sub

    'Run Reporting Services report and export to user as PDF
    Shared Sub ExportReportPDF(ReportName As String, ReportURL As String)

        Try
            Dim HttpReq As System.Net.HttpWebRequest = System.Net.HttpWebRequest.Create(ReportURL)
            HttpReq.UseDefaultCredentials = True
            My.User.InitializeWithWindowsUser()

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
                HttpContext.Current.Response.ContentType = "application/pdf"
                HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename= " & ReportName & "_" & Now().ToString("yyyyMMdd") & ".PDF")
                HttpContext.Current.Response.OutputStream.Write(ms.ToArray(), 0, ms.ToArray().Length)
                HttpContext.Current.Response.OutputStream.Flush()
                HttpContext.Current.Response.OutputStream.Close()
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
            My.User.InitializeWithWindowsUser()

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

End Class
